# Plano Técnico — Motor de Cálculo de Reembolso

**Versão:** 2.2 · **Baseado na spec:** 2.2

> Este arquivo define o COMO. Regra de negócio nova não entra aqui: vai para a `spec.md`.

---

## 1. Stack

| Escolha              | O quê                                                                                                      | Por quê                                                                        | O que descartei e por quê                                                                                 |
| -------------------- | ---------------------------------------------------------------------------------------------------------- | ------------------------------------------------------------------------------ | --------------------------------------------------------------------------------------------------------- |
| Linguagem            | C# sobre .NET 10                                                                                           | Tipo `decimal` nativo, tipagem forte e SDK já instalado                        | Python, Node e Go: não são a escolha do autor; Node e Go ainda não têm decimal nativo                     |
| Testes               | xUnit                                                                                                      | Padrão do ecossistema; `[Theory]` cobre fronteiras com vários valores          | MSTest e NUnit: sem vantagem para este caso                                                               |
| Parsing/validação    | `System.Text.Json` (`JsonDocument`) com validação escrita à mão, para a solicitação, a política e o câmbio | Permite citar o campo exato no erro (RN-012) e lê número direto como `decimal` | Desserialização automática (mensagens genéricas); biblioteca de validação (dependência a mais)            |
| Aritmética monetária | `decimal`, `Math.Round(v, 2, MidpointRounding.AwayFromZero)`                                               | Exato em base 10                                                               | `double` (erro de ponto flutuante em dinheiro); centavos inteiros (conversão sem ganho havendo `decimal`) |
| Linha de comando     | Leitura manual dos argumentos                                                                              | É um único comando com dois parâmetros                                         | `System.CommandLine`: dependência desproporcional                                                         |

O código de produção não usa pacote externo; só o projeto de testes.

### Comandos

| Ação                   | Comando                                                                                                                                                                                       |
| ---------------------- | --------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------- |
| Compilar               | `dotnet build`                                                                                                                                                                                |
| Rodar                  | `dotnet run --project src/Reembolso.Cli -- calcular --input exemplos/despesas-exemplo.json --politica exemplos/politica-padrao.json --cambio Envelope-02/cambio.json --output resultado.json` |
| Testar                 | `dotnet test`                                                                                                                                                                                 |
| Testar uma regra       | `dotnet test --filter "FullyQualifiedName~RN010"`                                                                                                                                             |
| Formatar (verificação) | `dotnet format --verify-no-changes`                                                                                                                                                           |

## 2. Arquitetura

```
despesas.json ─┐
politica.json ─┼→ Leitores/Validadores → Motor → Escritor → resultado.json
cambio.json  ──┘        (Cli)            (Core)    (Cli)
                                  ↑
                    Politica + TabelaCambio (dados, entram por parâmetro)
```

```
Reembolso.sln
src/
  Reembolso.Core/        # regra de negócio pura
  Reembolso.Cli/         # argumentos, arquivos, JSON
tests/
  Reembolso.Tests/
```

| Peça                          | Faz                                                                                                     | Regras                          |
| ----------------------------- | ------------------------------------------------------------------------------------------------------- | ------------------------------- |
| `LeitorSolicitacao` (Cli)     | Lê o JSON, valida e monta a `Solicitacao` (inclui `moeda`)                                              | RN-012                          |
| `LeitorPolitica` (Cli)        | Lê e valida o arquivo de política; monta a `Politica`                                                   | RN-012, RN-013                  |
| `LeitorCambio` (Cli)          | Lê e valida o arquivo de câmbio; monta a `TabelaCambio`                                                 | RN-012, RN-014                  |
| `ResolvedorPolitica` (Core)   | Monta a `PoliticaAplicada`: por categoria, a entrada do centro de custo ou a do `padrao`                | RN-013                          |
| `ConversorMoeda` (Core)       | Converte para BRL com a taxa do dia ou a última anterior; marca o que não tem taxa                      | RN-014, RN-001                  |
| `Normalizador` (Core)         | Arredonda valores e padroniza categorias; gera também a chave padronizada do fornecedor                 | RN-001, RN-002                  |
| `CalendarioViagem` (Core)     | Extrai diárias (padrão da seção 4.1; `null` se inválida) e apura os dias de viagem, ignorando cópias    | RN-008, RN-009                  |
| `ResolvedorDuplicatas` (Core) | Indica, para cada cópia, qual despesa foi mantida (na hospedagem, olhando as diárias) e se herda a nota | RN-006                          |
| Regras eliminatórias (Core)   | Moeda sem taxa, valor, período, vigência, categoria, duplicata, nota, diárias                           | RN-003 a RN-008, RN-014, RN-015 |
| `AplicadorLimites` (Core)     | Consome o limite diário e o de hospedagem                                                               | RN-010, RN-011                  |
| `ModelosJustificativa` (Core) | Um método por modelo da spec 4.3; formata dinheiro e datas                                              | spec 4.3                        |
| `Motor` (Core)                | Orquestra a ordem da seção 8 da spec e soma os totais                                                   | —                               |
| `EscritorResultado` (Cli)     | Serializa o resultado, inclusive o bloco `politica` e os campos de moeda                                | spec 4.2                        |

**Fronteiras:** `Reembolso.Core` não referencia JSON, arquivo, console, relógio nem cultura do
sistema. A dependência é só `Cli → Core`, garantida pela referência entre projetos. Uma mudança
de política ou de câmbio toca só os arquivos de dados, sem recompilar; uma mudança de regra, apenas o `Core`; uma mudança de formato, apenas o `Cli`.

## 3. Modelo de dados

Todos os tipos são `record` imutáveis.

| Tipo                 | Campos principais                                                                                                                                                                                            |
| -------------------- | ------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------ |
| `Solicitacao`        | `Colaborador`, `Periodo`, `IReadOnlyList<Despesa>`                                                                                                                                                           |
| `Periodo`            | `Competencia`, `Inicio`, `Fim` (`DateOnly`)                                                                                                                                                                  |
| `Despesa`            | `Id`, `Data`, `Categoria` (texto declarado), `Descricao`, `Fornecedor`, `Valor` (na moeda), `Moeda` (`BRL` se ausente ou nula), `TemNotaFiscal`                                                              |
| `DespesaNormalizada` | a `Despesa`, `CategoriaPadronizada`, `ValorOriginal` (arredondado), `ValorArredondado` (**em BRL**, `null` sem taxa), `Taxa`, `DataTaxa`, posição                                                            |
| `ResultadoItem`      | `Id`, `Data`, `Categoria`, `Moeda`, `ValorOriginal`, `Taxa`, `DataTaxa`, `ValorSolicitado` (`decimal?`), `ValorReembolsavel`, `Status`, `Motivo`, `Justificativa`, `EmViagem`, `LimiteAplicado` (`decimal?`) |
| `Resultado`          | `Colaborador`, `Periodo`, `PoliticaAplicada`, `Resumo`, `IReadOnlyList<ResultadoItem>`                                                                                                                       |

- `Status` e `Motivo` são `enum`; o texto da saída é definido no `EscritorResultado`.
- A categoria padronizada continua sendo texto, porque a saída precisa mostrar também as que
  estão fora da política (ex.: `coworking`).
- A `Justificativa` é montada no `Core`, por quem decidiu, pois é quem tem os números.

## 4. Como a política e o câmbio são representados

A política é **dado lido de arquivo** (spec 4.1.1), não código. Dois objetos entram no `Motor` por parâmetro:

| Tipo              | Conteúdo                                                                                                                                                |
| ----------------- | ------------------------------------------------------------------------------------------------------------------------------------------------------- |
| `Politica`        | `Versao`, `Vigencia` (`DateOnly`), `PisoNotaFiscal`, `AcrescimoViagemPercentual`, `Padrao` e `CentrosCusto` (categoria padronizada → `LimiteCategoria`) |
| `LimiteCategoria` | `Limite` (`decimal`) e `Periodicidade` (`enum`: `Dia`, `Diaria`)                                                                                        |
| `TabelaCambio`    | data → moeda → taxa; `Taxa(moeda, data)` devolve a taxa e a data da cotação usada, ou `null`                                                            |

`ResolvedorPolitica.Resolver(politica, centroCusto)` devolve a `PoliticaAplicada` (RN-013): por categoria, o
`LimiteCategoria` e a origem (`CentroCusto` ou `Padrao`), mais o centro de custo informado e a origem geral.
A chave do centro de custo é o texto padronizado da RN-002. Toda regra e o `AplicadorLimites` consultam só a
`PoliticaAplicada`; ninguém lê a `Politica` bruta.

**Categorias.** Passam a ser texto padronizado (as chaves do arquivo); o `enum CategoriaPolitica` deixa de
existir, porque `representacao` e qualquer categoria futura vêm do arquivo. `CategoriasPolitica` guarda
só o nome que a spec trata de modo especial: `hospedagem` (periodicidade `Diaria`, diárias da RN-008). Quem é
ampliado em viagem não é lista de nomes: é a periodicidade `Dia` (AMB-027, D-009). O rótulo das justificativas fica no
`ModelosJustificativa` (spec 4.3).

**Números.** Nenhuma regra usa valor literal: limites, piso da nota e acréscimo vêm da `PoliticaAplicada`.
Não há política embutida nem valor padrão (D-012, DT-016). Para os testes, `exemplos/politica-padrao.json` (só
`padrao`) e `Envelope-02/politica-v4.json` (com `centros_custo`) são os arquivos de referência.

**Ampliação em viagem.** `limite × (1 + AcrescimoViagemPercentual / 100)` para toda categoria de
periodicidade `Dia`, em dia de viagem; a `Diaria` (hospedagem) nunca. Os valores da v4 (50) dão 1,5, como antes.

### 4.1 Padrões de texto

Dois pontos da spec dependem de reconhecer texto livre. Os padrões moram em um único lugar
(`Normalizador` e `CalendarioViagem`) e nada mais no código repete essas expressões.

**Texto padronizado** (categoria, RN-002; chave do fornecedor, RN-006). Em duas etapas:

1. Decompor os acentos (`NormalizationForm.FormD`), descartar as marcas combinantes
   (`UnicodeCategory.NonSpacingMark`) e converter para minúsculas (`ToLowerInvariant`).
2. Trocar cada sequência de não letra e não dígito por um `_` e aparar os `_` das pontas:

```
substituir   [^\p{L}\p{N}]+   por   _      depois   Trim('_')
```

Texto sem nenhuma letra ou dígito resulta em `""`. O resultado só é usado para comparar e para
a `categoria` da saída; o fornecedor da saída não é alterado.

**Quantidade de diárias** (RN-008). Aplicada ao texto da descrição depois da etapa 1 acima
(sem acentos, minúsculas), com **todas** as ocorrências (`Regex.Matches`):

```
(?:(?<![\p{L}\p{N}])(?<sinal>-))?(?<![\p{L}\p{N}])(?<![0-9][.,])(?<numero>[0-9]+)\s*(?:diarias?|noites?|pernoites?|diariamente)(?![\p{L}\p{N}])
```

| Trecho                                           | Faz o quê                                                                                                                                         |
| ------------------------------------------------ | ------------------------------------------------------------------------------------------------------------------------------------------------- |
| `(?:(?<![\p{L}\p{N}])(?<sinal>-))?`              | Sinal de menos opcional, só se não estiver colado em letra ou dígito (`Hotel -2 diarias` é negativo; `Hotel-2 diarias` e `Hotel - 2 diarias` não) |
| `(?<![\p{L}\p{N}])`                              | O número não está colado em letra ou dígito (`Apto2 diarias` não é ocorrência)                                                                    |
| `(?<![0-9][.,])`                                 | O número não é a parte decimal de outro (`1,5 diarias` não é ocorrência)                                                                          |
| `(?<numero>[0-9]+)`                              | O número inteiro, só algarismos ASCII                                                                                                             |
| `\s*`                                            | Espaços opcionais entre o número e a palavra                                                                                                      |
| `(?:diarias?\|noites?\|pernoites?\|diariamente)` | `diária`, `noite` e `pernoite`, singular ou plural, e `diariamente`                                                                               |
| `(?![\p{L}\p{N}])`                               | A palavra termina ali (`2 diariasx` não é ocorrência)                                                                                             |

Algoritmo, em `ExtrairDiarias` (única fonte da quantidade; nenhuma outra peça relê a descrição):

1. Sem nenhuma ocorrência: `1`.
2. Cada ocorrência vira um valor: com o grupo `sinal` casado, negativo, mesmo que o número estoure;
   sem ele, o número lido, e `int.MaxValue` se não couber em `int`.
3. Descartam-se os valores menores que 1 e maiores que os dias do período.
4. Sobrou algum: o maior deles. Não sobrou nenhum: `null`, que quer dizer **quantidade inválida**.

## 5. Decisões técnicas

### DT-001 — Dois projetos, sem arquitetura em camadas completa

**Contexto:** o domínio é pequeno, mas vai receber uma mudança de requisito no dia 2.
**Decisão:** `Core` puro e `Cli` fino.
**Alternativa descartada:** Clean Architecture com camadas de aplicação e infraestrutura, CQRS e
mediador — não há banco, API nem casos de uso múltiplos. Projeto único — a fronteira ficaria só
na disciplina.
**Consequência:** testar regra não exige arquivo; uma integração nova pediria outro projeto.

### DT-002 — Política como dado em código (revogada pela DT-010)

**Contexto:** a política original tinha limites únicos e nenhum requisito pedia política externa.
**Decisão original:** objeto `Politica` tipado e injetado, com os valores fixos no código.
**Revogada em 2026-12-21:** o envelope do Dia 2 exige ler a política de fora (D-006). Ver DT-010.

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

### DT-006 — Padrões de texto por expressão regular

**Contexto:** a spec 1.2 (AMB-020, AMB-022) aceita variações de escrita de categoria, fornecedor e
diárias (separadores, espaços opcionais, "pernoite", palavra inteira, sinal de menos).
**Decisão:** uma expressão regular para cada padrão, na seção 4.1, com a normalização de acentos
feita antes, para que as expressões lidem só com ASCII e classes Unicode.
**Alternativa descartada:** análise caractere a caractere à mão — mais código para as mesmas
regras e mais difícil de comparar com o texto da spec. Quebrar a descrição por espaços — não
reconhece `2diarias`.
**Consequência:** mudar uma palavra aceita (ex.: incluir "estadia") é uma linha; o risco é a
expressão ficar ilegível, por isso a tabela da seção 4.1 explica cada trecho.

### DT-007 — Modelos de justificativa no código, um método por modelo

**Contexto:** a spec 1.2 (seção 4.3) fixa o texto exato da `justificativa` por `motivo`; os testes
comparam o texto inteiro.
**Decisão:** `ModelosJustificativa` com um método por modelo, recebendo os valores já calculados
pela regra e devolvendo o texto. A formatação de dinheiro (`R$ 1.250,00`, `-R$ 45,00`) e de datas
(`dd/mm/aaaa`) fica nesta classe, com cultura fixa `pt-BR` (DT-004).
**Alternativa descartada:** textos em arquivo de recursos ou de configuração — um segundo lugar
onde o texto pode divergir da spec, sem ganho, já que ninguém troca o idioma. Montar a frase dentro
de cada regra — o texto fica espalhado e não se confere contra a spec de uma vez.
**Consequência:** uma regra nunca escreve frase; ela entrega números a um método.

### DT-008 — Diárias inválidas como regra eliminatória, depois da nota

**Contexto:** a spec 1.5 (RN-008, AMB-023) manda recusar só a hospedagem cuja descrição traz
ocorrências e nenhuma vale, entre a regra da nota e o limite (seção 8).
**Decisão:** `RegraDiariasValidas : IRegraEliminatoria`, na posição 6 da lista do `Motor`, que só
olha hospedagem e usa `ExtrairDiarias(...) is null`. O `Motivo` ganha `DiariasInvalidas`
(`DIARIAS_INVALIDAS` na saída) e o `ModelosJustificativa` ganha um método para o modelo da spec 4.3.
`ApurarDiasDeViagem` não conta hospedagem com `null`; `AplicarHospedagem` só recebe sobreviventes,
que têm quantidade válida.
**Alternativa descartada:** validar no leitor (RN-012) — rejeitaria a solicitação inteira, contra a
AMB-023. Devolver `0` como marca de inválido — um valor que parece quantidade e é fácil de
esquecer de checar; `int?` obriga a tratar.
**Consequência:** `ExtrairDiarias` muda de assinatura (`int` → `int?`), o que toca T-011, T-012,
T-014 e seus testes; o contrato da T-002 (`Motivo`, `ModelosJustificativa`) e o mapeamento da T-005
ganham um caso. Tudo isso fica na T-020.

### DT-009 — Escolha da mantida de hospedagem depende das diárias

**Contexto:** a spec 1.5 (RN-006, AMB-024) faz a mantida de uma hospedagem duplicada ser a primeira
cópia com diárias válidas, preferindo a que tem nota, e a mantida herda a nota de qualquer cópia.
**Decisão:** `ResolvedorDuplicatas.Resolver` recebe também o `Periodo` e chama `ExtrairDiarias` para
as hospedagens; devolve, além do mapa cópia → mantida, o conjunto de ids de mantidas que herdaram
nota. `RegraNotaFiscal` considera nota quando `TemNotaFiscal` ou o id está nesse conjunto. A
política de "qual mantida" fica toda no `ResolvedorDuplicatas`; as regras só leem o resultado.
**Alternativa descartada:** reescrever a despesa mantida com `TemNotaFiscal = true` antes das
regras — esconderia a mudança e a entrada deixaria de ser a que o usuário lançou.
**Consequência:** `ResolvedorDuplicatas` (T-010) passa a depender de `ExtrairDiarias` (T-011);
`Motor` e `ApurarDiasDeViagem` usam o mesmo resultado. Tudo isso fica na T-020.

### DT-010 — Política e câmbio em arquivo, obrigatórios, validados no `Cli`

**Contexto:** a spec 2.0 (RN-012, RN-013, AMB-031) manda ler a política e o câmbio de fora, sem valor
embutido, e falhar sem eles.
**Decisão:** `LeitorPolitica` e `LeitorCambio` (no `Cli`, como o `LeitorSolicitacao`) validam e montam
`Politica` e `TabelaCambio`; `ComandoCalcular` exige `--politica` e `--cambio` (uso incorreto, código 2, com
as mensagens `POLITICA_NAO_INFORMADA` e `CAMBIO_NAO_INFORMADO`). O `Core` só recebe objetos.
**Alternativa descartada:** uma política embutida como padrão quando falta a opção — uma segunda fonte da política,
o que a DT-002 já temia. Ler o arquivo dentro do `Core` — quebra a fronteira da seção 2.
**Consequência:** mudar limite, piso, acréscimo ou taxa é editar o arquivo; categoria nova com periodicidade
`dia` não pede código. O comando da interface fixa ganha duas opções.

### DT-011 — Conversão como etapa antes das regras, resolvida uma vez

**Contexto:** a spec 2.0 (RN-014, seção 8) converte para BRL antes de qualquer regra e usa o valor em BRL
em tudo, inclusive no piso da nota.
**Decisão:** `Normalizador` continua arredondando e padronizando; `ConversorMoeda` roda em seguida e
preenche `ValorArredondado` (BRL), `Taxa` e `DataTaxa` na `DespesaNormalizada`. Sem taxa, `ValorArredondado`
fica `null` e `RegraMoedaComTaxa` (a primeira da lista do `Motor`) elimina o item com `MOEDA_SEM_TAXA`. As
demais regras só veem despesas com valor em BRL.
**Alternativa descartada:** converter dentro de cada regra — a taxa seria buscada em vários lugares. Converter
no leitor — o `Cli` conheceria regra de negócio, e o `Core` não teria como testá-la sem arquivo.
**Consequência:** a única regra que lê `Moeda` e `TabelaCambio` é a conversão; `RegraDuplicata` compara moeda
e valor original, por isso `ValorOriginal` existe.

### DT-012 — Vigência como regra eliminatória

**Contexto:** a spec 2.0 (RN-015) recusa despesa anterior à vigência, logo depois do período.
**Decisão:** `RegraVigencia : IRegraEliminatoria` na posição 4 da lista do `Motor`, com
`Motivo.LancamentoForaDaPoliticaVigente`; a hospedagem recusada por ela não comprova viagem.
**Alternativa descartada:** validar no leitor — rejeitaria a solicitação inteira.
**Consequência:** `CalendarioViagem.ApurarDiasDeViagem` recebe a vigência para não contar essa hospedagem.

### DT-013 — Percentual e taxa com no máximo duas casas decimais

**Contexto:** a spec 2.2 (D-011, AMB-035, RN-012) limita a duas casas todo percentual e toda taxa, como os
valores monetários.
**Decisão:** `LeitorPolitica` (`acrescimo_em_viagem_percentual`) e `LeitorCambio` (cada taxa) leem o número como
`decimal` e rejeitam, citando o campo, o que tem mais de duas casas: `Math.Round(v, 2, MidpointRounding.AwayFromZero) != v`
(zeros à direita não contam, pois o `decimal` os ignora na comparação). O `Core` não revalida. O escritor emite
`taxa_cambio` com duas casas (escala 2, por exemplo `v + 0.00m`: `5.9` sai `5.90`). `Formato.Percentual` escreve
até duas casas, vírgula decimal e sem zeros à direita (`50`, `12,5`, `12,25`), em cultura fixa `pt-BR` (DT-004).
**Alternativa descartada:** arredondar a taxa ou o percentual na leitura — esconderia o valor real e a conta
usaria um número que o arquivo não tem. Aceitar qualquer precisão — o texto `{percentual}` e o `taxa_cambio`
teriam formato aberto.
**Consequência:** o `Core` continua sem validação de arquivo (DT-010); o arredondamento da conversão de moeda
segue a RN-001, sobre o produto exato.

### DT-014 — Ordem de leitura da CLI

**Contexto:** a spec 2.2 (D-011, AMB-037) fixa a ordem em que os erros de entrada aparecem.
**Decisão:** `ComandoCalcular` valida as opções (uso incorreto, código 2), depois lê política, câmbio e solicitação,
nessa ordem, e para no primeiro erro (código 1, mensagem em `stderr`).
**Alternativa descartada:** ler tudo e juntar os erros — a spec manda informar um só.
**Consequência:** teste com política e solicitação inválidas confere que só a mensagem da política aparece.

### DT-015 — Texto do limite em viagem com acréscimo zero

**Contexto:** a spec 2.2 (D-010, AMB-036) omite o trecho "ampliado em ..." quando o acréscimo é zero.
**Decisão:** `ModelosJustificativa` monta `{limite_txt}`: em viagem **e** com `AcrescimoViagemPercentual > 0`,
`{limite} (ampliado em {percentual}% por viagem)`; caso contrário, só `{limite}`. O cálculo do limite não muda
(`limite × (1 + 0 / 100)`).
**Alternativa descartada:** ramificar no `Motor` ou na regra — o texto é responsabilidade única do
`ModelosJustificativa` (DT-007).
**Consequência:** o `em_viagem` e o `limite_aplicado` seguem iguais; só muda o texto.

### DT-016 — Política é sempre arquivo; o exemplo é `politica-padrao.json`

**Contexto:** a spec 2.2 (D-012) acaba com o conceito de política embutida: o que era a "v3" é o `padrao` de um
arquivo.
**Decisão:** `--politica` segue obrigatório e sem valor padrão (DT-010). O arquivo de exemplo passa a
`exemplos/politica-padrao.json` (mesmo conteúdo, `versao` `v4`); testes, README e CLAUDE.md usam esse nome e não
tratam nenhuma política como "v3". Os fixtures de teste em código que montam uma `Politica` só com `padrao` podem
continuar, com nome que diga o que são (`PoliticasDeTeste.SoPadrao`, no lugar de `V3` e `V3Arquivo`).
**Alternativa descartada:** manter `politica-v3.json` — o nome sugere uma política própria com versão 3.
**Consequência:** nenhuma mudança de comportamento; só nomes e documentação (T-035).

## 6. Estratégia de testes

- **Nível:** maioria unitária sobre o `Core` (uma classe por regra); poucos testes de leitura e
  validação; um teste de ponta a ponta executando a CLI.
- **Cada `RN-NNN` tem teste?** Toda RN tem pelo menos um teste com o caso do campo **Aceite**,
  registrado na tabela de cobertura do `tasks.md`.
- **Casos de borda (seção 7 da spec):** um teste para cada linha da tabela.
- **Justificativas (seção 4.3 da spec):** um teste por modelo, com o texto exato copiado da spec;
  o teste do exemplo confere também `em_viagem` e `limite_aplicado` da tabela da seção 9.
- **Padrões de texto:** as tabelas de exemplos da RN-002 e da RN-008 viram `[Theory]`, uma linha
  por exemplo.
- **Critério geral:** `despesas-exemplo.json`, com `exemplos/politica-padrao.json`, é comparado, item a item e nos
  totais, com a tabela 9.1 da spec (total reembolsável R$ 815,43); as tabelas 9.2 a 9.4 comparam o exemplo e os
  dois arquivos do envelope com a política v4 (`Envelope-02/`). Os valores esperados vêm da spec, nunca de
  uma execução do próprio sistema.
- **Nomenclatura:** `RN007_SemNota_100e01_Recusa`, `RN010_ItemRecusado_NaoConsomeLimite`. O
  prefixo liga o teste à regra; as `AMB` chegam ao teste pela "Regra afetada".

## 7. Riscos

| Risco                                                                         | Probabilidade | O que faço se acontecer                                                                           |
| ----------------------------------------------------------------------------- | ------------- | ------------------------------------------------------------------------------------------------- |
| Mudança do dia 2 não cabe no modelo (ex.: campo novo ou regra entre despesas) | Média         | Spec e `DECISIONS.md` primeiro; ajustar o tipo ou incluir um pré-cálculo como o de viagem         |
| Arquivo de política ou de câmbio com formato diferente do da spec 4.1         | Média         | `LeitorPolitica` e `LeitorCambio` rejeitam citando o campo (RN-012); o formato muda na spec antes |
| Taxa desatualizada: a última cotação anterior pode ter muitos dias            | Baixa         | `data_taxa` na saída mostra a cotação usada; limite de dias fica como pergunta ao RH              |
| Descrição de diárias fora do padrão previsto                                  | Média         | Vale 1 diária (RN-008); se o padrão mudar, muda na spec antes                                     |
| Número solto lido como diárias (`dia 22 noite`); a maior ocorrência vence     | Baixa         | Aceito (decisão do autor, D-005); o teto são os dias do período                                   |
| Ambiente de correção sem .NET 10                                              | Baixa         | README declara o pré-requisito e a versão                                                         |
| Decisão "a revisar" da spec ser alterada                                      | Média         | Cada uma está isolada numa regra; ajustar teste e regra correspondente                            |
