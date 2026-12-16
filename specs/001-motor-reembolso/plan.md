# Plano Técnico — Motor de Cálculo de Reembolso

**Versão:** 1.0 · **Baseado na spec:** 1.1

> Este arquivo define o COMO. Regra de negócio nova não entra aqui: vai para a `spec.md`.

---

## 1. Stack

| Escolha | O quê | Por quê | O que descartei e por quê |
|---|---|---|---|
| Linguagem | C# sobre .NET 10 | Tipo `decimal` nativo, tipagem forte e SDK já instalado | Python, Node e Go: não são a escolha do autor; Node e Go ainda não têm decimal nativo |
| Testes | xUnit | Padrão do ecossistema; `[Theory]` cobre fronteiras com vários valores | MSTest e NUnit: sem vantagem para este caso |
| Parsing/validação | `System.Text.Json` (`JsonDocument`) com validação escrita à mão | Permite citar o campo exato no erro (RN-012) e lê número direto como `decimal` | Desserialização automática (mensagens genéricas); biblioteca de validação (dependência a mais) |
| Aritmética monetária | `decimal`, `Math.Round(v, 2, MidpointRounding.AwayFromZero)` | Exato em base 10 | `double` (erro de ponto flutuante em dinheiro); centavos inteiros (conversão sem ganho havendo `decimal`) |
| Linha de comando | Leitura manual dos argumentos | É um único comando com dois parâmetros | `System.CommandLine`: dependência desproporcional |

O código de produção não usa pacote externo; só o projeto de testes.

### Comandos

| Ação | Comando |
|---|---|
| Compilar | `dotnet build` |
| Rodar | `dotnet run --project src/Reembolso.Cli -- calcular --input exemplos/despesas-exemplo.json --output resultado.json` |
| Testar | `dotnet test` |
| Testar uma regra | `dotnet test --filter "FullyQualifiedName~RN010"` |
| Formatar (verificação) | `dotnet format --verify-no-changes` |

## 2. Arquitetura

```
arquivo JSON → Leitor/Validador → Motor → Escritor → arquivo JSON
                  (Cli)           (Core)    (Cli)
                                    ↑
                                 Política
```

```
Reembolso.sln
src/
  Reembolso.Core/        # regra de negócio pura
  Reembolso.Cli/         # argumentos, arquivos, JSON
tests/
  Reembolso.Tests/
```

| Peça | Faz | Regras |
|---|---|---|
| `LeitorSolicitacao` (Cli) | Lê o JSON, valida e monta a `Solicitacao` | RN-012 |
| `Normalizador` (Core) | Arredonda valores e padroniza categorias | RN-001, RN-002 |
| `CalendarioViagem` (Core) | Extrai diárias e apura os dias de viagem, ignorando cópias | RN-008, RN-009 |
| `ResolvedorDuplicatas` (Core) | Indica, para cada cópia, qual despesa foi mantida | RN-006 |
| Regras eliminatórias (Core) | Valor, período, categoria, duplicata, nota | RN-003 a RN-007 |
| `AplicadorLimites` (Core) | Consome o limite diário e o de hospedagem | RN-010, RN-011 |
| `Motor` (Core) | Orquestra a ordem da seção 8 da spec e soma os totais | — |
| `EscritorResultado` (Cli) | Serializa o resultado | spec 4.2 |

**Fronteiras:** `Reembolso.Core` não referencia JSON, arquivo, console, relógio nem cultura do
sistema. A dependência é só `Cli → Core`, garantida pela referência entre projetos. Uma mudança
de política deve tocar apenas o `Core`; uma mudança de formato, apenas o `Cli`.

## 3. Modelo de dados

Todos os tipos são `record` imutáveis.

| Tipo | Campos principais |
|---|---|
| `Solicitacao` | `Colaborador`, `Periodo`, `IReadOnlyList<Despesa>` |
| `Periodo` | `Competencia`, `Inicio`, `Fim` (`DateOnly`) |
| `Despesa` | `Id`, `Data`, `Categoria` (texto declarado), `Descricao`, `Fornecedor`, `Valor`, `TemNotaFiscal` |
| `DespesaNormalizada` | a `Despesa`, `CategoriaPadronizada`, `ValorArredondado`, posição na entrada |
| `ResultadoItem` | `Id`, `Data`, `Categoria`, `ValorSolicitado`, `ValorReembolsavel`, `Status`, `Motivo`, `Justificativa`, `EmViagem`, `LimiteAplicado` (`decimal?`) |
| `Resultado` | `Colaborador`, `Periodo`, `Resumo`, `IReadOnlyList<ResultadoItem>` |

- `Status` e `Motivo` são `enum`; o texto da saída é definido no `EscritorResultado`.
- A categoria padronizada continua sendo texto, porque a saída precisa mostrar também as que
  estão fora da política (ex.: `coworking`).
- A `Justificativa` é montada no `Core`, por quem decidiu, pois é quem tem os números.

## 4. Como a política é representada

Um único objeto `Politica`, entregue ao `Motor` por parâmetro:

| Propriedade | Valor v3 |
|---|---|
| Limite diário por categoria | alimentação 60; transporte urbano 80 |
| Limite por diária de hospedagem | 250 |
| Piso de nota fiscal (estritamente acima) | 100 |
| Fator de viagem | 1,5 |
| Categorias ampliadas em viagem | alimentação, transporte urbano |

`Politica.V3` é a única fonte desses números no código. Nenhuma regra usa valor literal.

## 5. Decisões técnicas

### DT-001 — Dois projetos, sem arquitetura em camadas completa

**Contexto:** o domínio é pequeno, mas vai receber uma mudança de requisito no dia 2.
**Decisão:** `Core` puro e `Cli` fino.
**Alternativa descartada:** Clean Architecture com camadas de aplicação e infraestrutura, CQRS e
mediador — não há banco, API nem casos de uso múltiplos. Projeto único — a fronteira ficaria só
na disciplina.
**Consequência:** testar regra não exige arquivo; uma integração nova pediria outro projeto.

### DT-002 — Política como dado em código

**Contexto:** os limites são o que mais provavelmente muda.
**Decisão:** objeto `Politica` tipado e injetado.
**Alternativa descartada:** arquivo de configuração externo — nenhum requisito pede, e criaria um
segundo lugar para a política divergir da spec.
**Consequência:** mudar um número é uma linha; mudar sem recompilar não é possível.

### DT-003 — Regras em sequência explícita

**Contexto:** a ordem das regras muda o resultado (spec, seção 8).
**Decisão:** lista ordenada de regras eliminatórias; a primeira que se aplica encerra o item.
Duplicatas e, em seguida, dias de viagem são calculados antes, pois dependem da lista inteira. O limite roda
por último, percorrendo os sobreviventes na ordem da entrada.
**Alternativa descartada:** motor de regras genérico ou descoberta por reflexão — esconde a ordem.
**Consequência:** a ordem é lida num só lugar; regra nova entra na posição escolhida.

### DT-004 — Saída determinística

**Contexto:** a spec exige o mesmo resultado para a mesma entrada.
**Decisão:** nada de data/hora atual; textos com formato numérico `pt-BR` definido no código, sem
depender da cultura da máquina; itens sempre na ordem da entrada; saída em UTF-8 com os acentos
legíveis.
**Alternativa descartada:** usar a cultura corrente — mudaria o texto de uma máquina para outra.
**Consequência:** testes podem comparar o texto exato.

### DT-005 — Erros e códigos de saída

**Contexto:** RN-012 proíbe resultado para entrada inválida.
**Decisão:** validar tudo antes de calcular; mensagem em `stderr`; código `0` sucesso, `1`
entrada inválida ou ilegível, `2` uso incorreto. O resultado é gravado em arquivo temporário e
renomeado.
**Alternativa descartada:** gravar um JSON de erro no `--output` — a spec diz que não se grava.
**Consequência:** nunca sobra resultado pela metade; um `--output` anterior não é tocado.

## 6. Estratégia de testes

- **Nível:** maioria unitária sobre o `Core` (uma classe por regra); poucos testes de leitura e
  validação; um teste de ponta a ponta executando a CLI.
- **Cada `RN-NNN` tem teste?** Toda RN tem pelo menos um teste com o caso do campo **Aceite**,
  registrado na tabela de cobertura do `tasks.md`.
- **Casos de borda (seção 7 da spec):** um teste para cada linha da tabela.
- **Critério geral:** `despesas-exemplo.json` é comparado, item a item e nos totais, com a tabela
  da seção 9 da spec (total reembolsável R$ 815,43). Os valores esperados vêm da spec, nunca de
  uma execução do próprio sistema.
- **Nomenclatura:** `RN007_SemNota_100e01_Recusa`, `RN010_ItemRecusado_NaoConsomeLimite`. O
  prefixo liga o teste à regra; as `AMB` chegam ao teste pela "Regra afetada".

## 7. Riscos

| Risco | Probabilidade | O que faço se acontecer |
|---|---|---|
| Mudança do dia 2 não cabe no modelo (ex.: campo novo ou regra entre despesas) | Média | Spec e `DECISIONS.md` primeiro; ajustar o tipo ou incluir um pré-cálculo como o de viagem |
| Descrição de diárias fora do padrão previsto | Média | Vale 1 diária (RN-008); se o padrão mudar, muda na spec antes |
| Ambiente de correção sem .NET 10 | Baixa | README declara o pré-requisito e a versão |
| Decisão "a revisar" da spec ser alterada | Média | Cada uma está isolada numa regra; ajustar teste e regra correspondente |
