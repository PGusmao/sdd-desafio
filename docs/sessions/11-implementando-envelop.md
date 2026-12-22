> /clear

> <ide_opened_file>The user opened the file
> c:\estudo\IA\sdd-desafio\docs\sessions\10-redefinindo-spec-envelop.md in the
> IDE. This may or may not be related to the current task.</ide_opened_file>

> execute todas as tasks que ainda estão aguardando execução, rode todas as
> tasks que forem possivel em paralelo

● Vou ler o estado das tasks primeiro.

Ran 3 shell commands (ctrl+o to expand)

● T-021 é sequencial e muda os contratos, então vai primeiro. Ela corre sozinha
no main, e as ondas paralelas só começam depois que ela estiver integrada.

● Agent(Executar T-021 contratos)
⎿  Backgrounded agent (↓ to manage · ctrl+o to expand)

● A T-021 está rodando em segundo plano. Aviso quando terminar, para eu lançar a
onda 8.

› Message from general-purpose
**T-021 pronta e commitada: `d18cec4`.**

Estado final: `dotnet build` com 0 avisos e 0 erros, `dotnet test` com 437
testes verdes, `dotnet format --verify-no-changes` limpo.
`Exemplo_ItensETotais_ConformeSecao9` não mudou e passa. Só rodei o conjunto
todo uma vez, com a task inteira.

Mutação feita e revertida: troquei "à vigência" por "a vigência" e " %" no
`{percentual}`. O `Justificativa_ModeloPorMotivo_TextoExatoDaSpec` falhou nos
casos afetados e voltou a passar depois da reversão.

**Atenção, `docs/RELATORIO.md`:** apareceu modificado no working tree (tirou
um `<!-- REVISAR -->`) e não foi por mim. Deixei fora do commit; segue como
`M` não commitado. Quem integra decide o que fazer com ele.

## Contratos novos (todos em `Reembolso.Core`, namespace `Reembolso.Core`,

salvo indicação)

- `enum Periodicidade { Dia, Diaria }`
- `record LimiteCategoria(decimal Limite, Periodicidade Periodicidade)`
- `record Politica(string Versao, DateOnly Vigencia, decimal PisoNotaFiscal,
decimal AcrescimoViagemPercentual, IReadOnlyDictionary<string,
LimiteCategoria> Padrao, IReadOnlyDictionary<string,
IReadOnlyDictionary<string, LimiteCategoria>> CentrosCusto)`
  - As chaves de categoria são padronizadas (RN-002).
  - A chave de `CentrosCusto` é o centro de custo padronizado.
- `enum OrigemPolitica { CentroCusto, Padrao }`
- `record LimiteDaCategoria(string Categoria, decimal Limite, Periodicidade
Periodicidade, OrigemPolitica Origem)`
- `record PoliticaAplicada(string Versao, DateOnly Vigencia, string
CentroCusto, OrigemPolitica Origem, decimal PisoNotaFiscal, decimal
AcrescimoViagemPercentual, IReadOnlyList<LimiteDaCategoria> Limites)`
  - Tem o método `LimiteDaCategoria? LimiteDe(string categoriaPadronizada)`.
  - `Limites` deve vir em ordem alfabética de categoria; é o
    `ResolvedorPolitica` (T-022) que garante isso.
- `record TabelaCambio(IReadOnlyDictionary<DateOnly,
IReadOnlyDictionary<string, decimal>> Taxas)`
  - É só dado. As moedas são códigos em maiúsculas; o `LeitorCambio` (T-023)
    deve normalizar.
  - A busca da taxa do dia ou da última anterior fica no `ConversorMoeda`
    (T-024).
- `CategoriasPolitica` virou `const string Hospedagem` mais `bool
EhHospedagem(string)`. Sumiu o `Reconhecer` e o `enum CategoriaPolitica`.
- `Despesa(Id, Data, Categoria, Descricao, Fornecedor, Valor, TemNotaFiscal,
string Moeda = "BRL")`
  - `Moeda` vai por último e com default, para não quebrar as construções
    posicionais existentes.
  - A T-029 deve passar a moeda já em maiúsculas.
- `DespesaNormalizada(Despesa, CategoriaPadronizada, decimal ValorOriginal,
decimal? ValorArredondado, decimal? Taxa, DateOnly? DataTaxa, int Posicao)`
  - `ValorArredondado` é o valor **em BRL**, nulo sem taxa.
  - `ValorEmBrl` é uma propriedade nova que lança exceção se o valor for nulo.
  - O `Normalizador` preenche `ValorOriginal`. Em BRL (sem diferenciar
    maiúsculas) preenche também `ValorArredondado`. Em outra moeda,
    `ValorArredondado`, `Taxa` e `DataTaxa` ficam nulos, para o `ConversorMoeda`
    completar com `with`.
- `ResultadoItem(Id, Data, Categoria, string Moeda, decimal ValorOriginal,
decimal? Taxa, DateOnly? DataTaxa, decimal? ValorSolicitado,
ValorReembolsavel, Status, Motivo, Justificativa, EmViagem, LimiteAplicado)`
- `Resultado(Colaborador, Periodo, PoliticaAplicada PoliticaAplicada, Resumo,
Itens)`
- `Motivo.MoedaSemTaxa` e `Motivo.LancamentoForaDaPoliticaVigente`.
  - O `EscritorResultado` já mapeia os dois para `MOEDA_SEM_TAXA` e
    `LANCAMENTO_FORA_DA_POLITICA_VIGENTE`.
  - O `EscritorResultado` ganhou um overload privado `Dinheiro(decimal?)` que
    escreve nulo quando não há valor.
- `ContextoAvaliacao.Politica` agora é `PoliticaAplicada`.
- `Motor(PoliticaAplicada)` e `AplicadorLimites(PoliticaAplicada)`. Isso é
  provisório até a T-028, que muda o `Motor` para receber `Politica` e
  `TabelaCambio`.

### `ModelosJustificativa` (categoria agora é `string` padronizada)

- `DentroDoLimiteDiario(categoria, limite, emViagem, percentual)`
- `LimiteExcedidoDiario(categoria, limite, emViagem, percentual, excedente)`
- `LimiteExcedidoDiarioComConsumo(categoria, limite, emViagem, percentual,
restante, idsAnteriores, excedente)`
- `LimiteEsgotado(categoria, limite, emViagem, percentual, ids)`
- Mantidos com a mesma assinatura: `DentroDoLimiteHospedagem` e
  `LimiteExcedidoHospedagem` (já traziam `{limite_diaria}`),
  `SemNotaFiscal(valor, piso)`, `CategoriaNaoReembolsavel`, `DiariasInvalidas`,
  `Duplicata`, `ForaDoPeriodo`, `ValorNaoPositivo`.
- Novos: `CategoriaComLimiteZero(categoria)`, `MoedaSemTaxa(moeda, data)` e
  `LancamentoForaDaPoliticaVigente(data, vigencia)`.
- O `{rotulo}` agora é por string: alimentação, transporte urbano e
  representação com acento; qualquer outra categoria com `_` trocado por espaço.
- Novo `Formato.Percentual(decimal)`.

### Para os testes das tarefas paralelas

(`tests/Reembolso.Tests/PoliticasDeTeste.cs`)

- `PoliticasDeTeste.V3` é uma `PoliticaAplicada` com 60, 80, 250, piso 100 e
  50%, para o centro `CC-ENG-PLATAFORMA`, tudo com origem `Padrao`.
- `PoliticasDeTeste.V3Arquivo` é a mesma política como `Politica`, só com
  `padrao` e sem centros de custo.
- `PoliticasDeTeste.Vigencia` é 2026-01-01.

## O que escolhi e o plano não definia

- **`ResultadoItem.Moeda`:** é a moeda em maiúsculas, via `ToUpperInvariant`
  no `Motor`.
- **CLI provisória:** como `Politica.V3` saiu e `--politica` só chega na
  T-030, criei `src/Reembolso.Cli/PoliticaProvisoria.cs` (interno, com os
  números do enunciado) para a CLI continuar compilando e testável. A T-030
  apaga esse arquivo.
- **`AplicadorLimites`, `RegraCategoriaDaPolitica`, `RegraNotaFiscal`,
  `RegraValorPositivo` e `RegraDiariasValidas`:** migrei de forma mecânica para
  ler `PoliticaAplicada`.
  - O `AplicadorLimites` ficou genérico por periodicidade: `Dia` é limite
    diário, ampliado por `1 + acréscimo/100` em viagem; `hospedagem` é por diária
    e nunca ampliada.
  - Limite zero ainda não é tratado (fica para a T-026). O texto
    `CategoriaComLimiteZero` já existe.
- **`ResolvedorDuplicatas`:** passou a comparar por `ValorOriginal`, o mesmo
  valor de antes em BRL. A T-027 acrescenta a moeda na chave.
- **`CalendarioViagem.ApurarDiasDeViagem`:** passa a usar `ValorArredondado is
not > 0`, o que não conta hospedagem sem valor em BRL (base para a T-025).
- **`Despesa.Moeda`:** ficou no fim com default, não na posição do plano, para
  não reescrever as construções posicionais dos testes.

## Desvios e pontos a confirmar

- **`{percentual}` fracionário:** a spec só mostra `50%`. Formatei até duas
  casas com vírgula (`12,5`) e deixei um teste para isso. Se a spec quiser outro
  formato, é uma linha em `Formato.Percentual`.
- **Aceite da task:** o texto de hospedagem com `{limite_diaria}` já estava
  correto antes, então os testes novos só confirmam o modelo com outro limite
  (R$ 400,00 × 3). Os modelos novos ou alterados cobertos são MOEDA_SEM_TAXA,
  LANCAMENTO_FORA_DA_POLITICA_VIGENTE, limite zero e o `{percentual}` de
  `limite_txt`.
- **Testes migrados mecanicamente:** `Politica.V3` virou
  `PoliticasDeTeste.V3`. Os testes do `Politica` e do `CategoriasPolitica` foram
  reescritos para o novo modelo (437 testes ao todo).
- **`tasks.md`:** não toquei.

## Para as tarefas paralelas

- **T-022:** cria o `ResolvedorPolitica` em arquivo próprio.
- **T-023:** cria os leitores em `Cli`.
- **T-024:** cria o `ConversorMoeda`.
- **T-027:** edita `ResolvedorDuplicatas` e `RegraDuplicata`.
- **T-029:** edita `LeitorSolicitacao` (passa `moeda`) e `EscritorResultado`
  (campos de moeda e bloco `politica`).
- Nenhuma delas precisa alterar os contratos acima.

Ran 1 shell command (ctrl+o to expand)

● Agent "Executar T-021 contratos" finished · 5m 24s

Ran 1 shell command (ctrl+o to expand)

● Onda 8: cinco agentes em paralelo, cada um em seu worktree.

● 5 background agents launched (↓ to manage)
├ T-022 resolve política
├ T-023 leitores política/câmbio
├ T-024 conversão de moeda
├ T-027 duplicata com moeda
└ T-029 leitura moeda e saída

● As tasks T-022, T-023, T-024, T-027 e T-029 estão rodando em paralelo, cada
uma no seu worktree. Quando todas terminarem, integro por cherry-pick na ordem
dos números, rodo dotnet test a cada uma e lanço as próximas ondas (T-025 e
T-026, depois T-028 e as demais).

› Message from general-purpose
T-022 está feita e commitada na branch worktree-agent-abba82989ad741846, hash
**3943279** (`feat(T-022): resolve a política aplicada por centro de custo ou
  padrão`, com o trailer pedido). Antes de começar, o `git merge --ff-only main`
funcionou.

**Assinatura pública criada**

- `public static class ResolvedorPolitica`, com `public static
PoliticaAplicada Resolver(Politica politica, string centroCusto)`.
- Arquivo: `src/Reembolso.Core/ResolvedorPolitica.cs`.
- O centro de custo é comparado padronizado (RN-002).
- `PoliticaAplicada.CentroCusto` guarda o nome como foi informado.
- Para cada categoria vale a entrada do centro; se ele não a traz, vale a do
  `padrao`.
- `Limites` sai em ordem alfabética (ordinal) de categoria.
- A origem geral é `CentroCusto` se o centro tem entrada na tabela, senão
  `Padrao`.

**Testes**

- Arquivo: `tests/Reembolso.Tests/ResolvedorPoliticaTests.cs`, com os 6 nomes
  de aceite `RN013_*` da task.
- Os dados são montados em código a partir de `Envelope-02/politica-v4.json`.
  Os valores esperados vêm da spec (RN-013 e 9.x), não da saída do sistema.
- Resultado da suíte: 443 testes passando, 0 falhas.
- `dotnet build` fechou com 0 avisos e 0 erros, e `dotnet format
--verify-no-changes` passou.
- Mutação: troquei a precedência para o `padrao` vencer o centro. 3 testes
  falharam (`CentroComEntrada`, `CategoriaDeNenhum` e `ComparaPadronizado`).
  Revertida e conferida com build, testes e format verdes.

**Desvios:** nenhum. Não faltou regra na spec. Não toquei em `tasks.md`, nos
contratos da T-021 nem em arquivos de outras tasks. Só aparece o aviso do git
de que o LF vira CRLF nos dois arquivos novos.

Ran 1 shell command (ctrl+o to expand)

● Agent "T-022 resolve política" finished · 1m 10s

› Message from general-purpose
T-027 está feita e commitada na branch worktree-agent-a56779a834ab37287, hash
**638e5d0** (`feat(T-027): duplicata considera a moeda além do valor
  original`, com o trailer pedido). Antes disso rodei `git merge --ff-only
  main`; o worktree ficou em 7961bd7, que já inclui a T-021.

**O que mudou**

- `src/Reembolso.Core/ResolvedorDuplicatas.cs`: a chave de agrupamento ganhou
  a moeda. Ela é comparada sem diferenciar maiúsculas, e moeda nula ou vazia
  vale "BRL". Ausente e BRL explícito ficam iguais. Atualizei também o XML doc.
- `RegraDuplicata` não precisou mudar, porque só consome o resultado do
  resolvedor.
- Não alterei nenhum contrato da T-021 nem o `tasks.md`.

**Testes**

- Arquivo novo: `tests/Reembolso.Tests/ResolvedorDuplicatasMoedaTests.cs`, com
  `RN006_MoedasDiferentes_NaoSaoDuplicatas` (10,00 EUR e 10,00 USD),
  `RN006_MesmaMoedaEValor_Duplicata` e
  `RN006_BrlAusenteEBrlExplicito_SaoIguais`.
- `dotnet build` fechou com 0 avisos e 0 erros.
- `dotnet test` passou: 440 aprovados, 0 falhas. Os testes de duplicata que já
  existiam continuam verdes.
- `dotnet format --verify-no-changes` passou.
- Mutação: troquei a normalização da moeda por uma constante, e um teste
  falhou (439/440). Depois reverti.

**Desvios:** nenhum. A spec cobriu tudo (RN-006 e AMB-030), e não faltou
regra.

Na primeira rodada da mutação, o `git checkout` que usei para reverter desfez
junto minha edição ainda não commitada. Reaplicei a edição, repeti a
verificação e só então commitei, então o commit está correto.

● Agent "T-027 duplicata com moeda" finished · 1m 16s

● T-022 está integrada, então já lanço a T-026. Ela só depende da T-022.

● Agent(T-026 limites pela política)
⎿  Backgrounded agent (↓ to manage · ctrl+o to expand)

› Message from general-purpose
T-024 concluída no commit c4edf31, na branch worktree-agent-ac41327808bc9122f.
Fiz `git merge --ff-only main` antes de começar. O commit tem só dois
arquivos novos e não toca em `tasks.md`.

**Verificação**

- `dotnet build`: 0 avisos e 0 erros.
- `dotnet test`: 445 testes aprovados e nenhum falhou.
- `dotnet format --verify-no-changes`: limpo.
- Mutação 1: usar também cotação posterior à data da despesa. Falharam 5
  testes, incluindo `RN014_TaxaDoProprioDia`,
  `RN014_DiaSemCotacao_UsaAUltimaAnterior` e
  `RN014_AntesDaPrimeiraCotacao_SemTaxa`.
- Mutação 2: trocar o arredondamento para `MidpointRounding.ToZero`.
  `RN001_Conversao_ArredondaUmaVez` falhou.
- Mutação 3: `ToEven` não foi pega, porque 0,055 arredonda para 0,06 nos dois
  modos. O `AwayFromZero` fica coberto só pelo teste com `ToZero`.
- Revertidas as três mutações; o código final é o original.

**Arquivos**

- `src/Reembolso.Core/ConversorMoeda.cs`
- `tests/Reembolso.Tests/ConversorMoedaTests.cs`

**Assinatura pública** (`Reembolso.Core`, classe estática):

- `DespesaNormalizada ConversorMoeda.Converter(DespesaNormalizada despesa,
TabelaCambio tabela)`
- `IReadOnlyList<DespesaNormalizada>
ConversorMoeda.Converter(IReadOnlyList<DespesaNormalizada> despesas,
TabelaCambio tabela)`, que mantém a ordem.

**Comportamento**

- BRL, ou moeda ausente ou vazia, volta inalterada, sem taxa e sem
  `data_taxa`.
- Em outra moeda, a taxa é a do próprio dia ou a da última cotação anterior
  daquela moeda. A comparação de moeda ignora maiúsculas e minúsculas.
- Sem cotação (moeda fora da tabela ou antes da primeira cotação),
  `ValorArredondado`, `Taxa` e `DataTaxa` ficam nulos. A recusa por
  `MOEDA_SEM_TAXA` é da T-025.
- A data usada é `Despesa.Data`, que na hospedagem é o check-in.

**Testes** (nomes de aceite da task, esperados copiados da spec):

- `RN014_TaxaDoProprioDia`: 22,00 EUR em 14/07 vira 130,46, com `data_taxa`
  14/07.
- `RN014_DiaSemCotacao_UsaAUltimaAnterior`: 30,00 EUR em 18/07 vira 178,80,
  com `data_taxa` 17/07.
- `RN014_MoedaForaDaTabela_SemTaxa`: GBP.
- `RN014_AntesDaPrimeiraCotacao_SemTaxa`: 10,00 USD em 10/07.
- `RN014_Brl_NaoConverte`.
- `RN014_MoedaMinuscula_Aceita`.
- `RN001_Conversao_ArredondaUmaVez`: 0,01 USD a 5,50 vira 0,06.
- `RN014_CotacaoPorMoeda`: dia com USD e sem EUR usa o EUR do dia anterior.
- A tabela foi montada em código a partir de `Envelope-02/cambio.json`.

**Desvios e decisões**

- Nenhum desvio. Não alterei nenhum contrato (`DespesaNormalizada`,
  `TabelaCambio`).
- Decisão de interpretação: para arredondar uma só vez, calculo
  `Despesa.Valor` bruto × taxa e arredondo o produto. Não uso o `ValorOriginal`
  já arredondado, para não arredondar duas vezes. A spec não distingue os dois
  casos. Os testes de aceite dão o mesmo resultado nas duas leituras.
- Fica para o integrador: ligar o `ConversorMoeda` logo depois do
  `Normalizador` no `Motor`. A `RegraMoedaComTaxa` da T-025 só precisa checar
  `ValorArredondado == null`.

● Agent "T-024 conversão de moeda" finished · 1m 20s

Ran 1 shell command (ctrl+o to expand)

● Agent(T-025 moeda sem taxa e vigência)
⎿  Backgrounded agent (↓ to manage · ctrl+o to expand)

› Message from general-purpose
T-023 concluída no commit **190be66**, na branch
worktree-agent-a0df14150ad106718. Fiz `git merge --ff-only main` antes de
começar.

Verificações: `dotnet build` com 0 avisos, `dotnet test` com 458 aprovados e 0
falhas, e `dotnet format --verify-no-changes` limpo.

**Mutação:** troquei `taxa <= 0` por `< 0` em `LeitorCambio` e `limite < 0`
por `< -5` em `LeitorPolitica`. Os testes
`RN012_Politica_LimiteNegativo_Rejeita` e
`RN012_Cambio_TaxaNaoPositiva_Rejeita(taxa: "0")` falharam, e as mutações
foram revertidas.

**Assinaturas públicas (namespace `Reembolso.Cli`):**

- `LeitorPolitica`: `static Politica LerArquivo(string caminho)` e `static
Politica Ler(string json)`.
- `LeitorCambio`: `static TabelaCambio LerArquivo(string caminho)` e `static
TabelaCambio Ler(string json)`.
- Erros viram `SolicitacaoInvalidaException`, com o campo na mensagem (ex.:
  `padrao.alimentacao.limite`, `taxas.2026-07-13.USD`). O código de saída 1 fica
  com a CLI.

**Arquivos criados:**

- `src/Reembolso.Cli/LeitorPolitica.cs` e `LeitorCambio.cs`.
- `src/Reembolso.Cli/LeitorJson.cs` (internal), helpers de JSON usados pelos
  dois leitores. Copiei esse padrão do `LeitorSolicitacao` em vez de alterá-lo.
- `exemplos/politica-v3.json`: versao "v3", vigencia 2026-01-01 (a mesma da
  `PoliticaProvisoria`), padrão 60/80/250, nota 100, acréscimo 50, sem
  `centros_custo`.
- `tests/Reembolso.Tests/LeitoresArquivosTests.cs`: contém todos os nomes de
  aceite da task. Os fixtures são achados subindo a partir de
  `AppContext.BaseDirectory` até `Reembolso.sln`, então os csproj não mudaram.

**Comportamento dos leitores:**

- As chaves de categoria e de centro de custo passam por
  `Normalizador.PadronizarTexto` (`CC-ENG-PLATAFORMA` vira `cc_eng_plataforma`).
- As moedas viram maiúsculas.
- Chave repetida depois de normalizar é rejeitada.
- Checagens de periodicidade e de `moeda_base` além do aceite:
  - Hospedagem exige `diaria` e as demais categorias exigem `dia`.
  - `moeda_base` precisa ser `BRL` nos dois arquivos.
- `centros_custo` é opcional (a spec 9.1 diz "sem centros_custo" para o v3).
- Os testes também cobrem piso e acréscimo negativos, data inválida, JSON
  malformado, arquivo inexistente, `padrao` ausente e a conversão de moeda
  minúscula.

**Desvios:** nenhum contrato do Core foi alterado, e não toquei em `tasks.md`,
`ComandoCalcular` nem `Program`. Também não encontrei lacuna na spec. A
decisão de `centros_custo` opcional é minha, a partir da spec 9.1.

● Agent "T-023 leitores política/câmbio" finished · 1m 45s

Ran 1 shell command (ctrl+o to expand)

● T-021 a T-024 e T-027 estão integradas (475 testes verdes). Ainda faltam
T-025, T-026 e T-029 em andamento. Espero as notificações.

› Message from general-purpose
T-029 está pronta no commit 9976cb6. `dotnet build` fechou com 0 avisos,
`dotnet test` com 454 de 454 passando e `dotnet format --verify-no-changes`
sem pendências.

**O que mudou**

- **`LeitorSolicitacao`**:
  - `moeda` ausente ou nula vira `BRL`.
  - Valor que não seja texto, vazio, de 1 ou 2 letras ou com dígito rejeita a
    solicitação, e a mensagem cita `despesas[i].moeda`.
  - O código passa para maiúsculas.
  - A moeda vai no último parâmetro de `Despesa`, que já existia no contrato
    T-021.
- **`EscritorResultado`**:
  - O bloco `politica` sai entre `periodo` e `resumo`, com `versao`,
    `vigencia`, `centro_custo`, `origem`, `nota_fiscal_acima_de`,
    `acrescimo_em_viagem_percentual` e `limites`.
  - Cada limite sai numa linha só, como no exemplo da spec 4.2.
  - Cada item ganha `moeda`, `valor_original`, `taxa_cambio` e `data_taxa`,
    nessa ordem, entre `categoria` e `valor_solicitado`. `taxa_cambio` e
    `data_taxa` saem `null` em BRL e em `MOEDA_SEM_TAXA`.
  - `valor_solicitado` sai `null` quando não há valor em BRL.
  - Os motivos novos já saíam corretos desde a T-021.
- Não toquei no contrato T-021, no `Motor` nem em `tasks.md`.

**Testes**

- `LeitorMoedaTests.cs` e `EscritorMoedaEPoliticaTests.cs` cobrem os seis
  nomes de aceite da task (o último, `Saida_Motivos_NovosComoNaSpec`, é um teste
  com dois casos, um por motivo novo).
- Também cobrem taxa e data nulas em BRL e a maiúscula do código.
- Os esperados saem da spec 4.2 e da RN-014: 22,00 EUR a 5,93, e 55,00 GBP sem
  taxa.
- **Mutação:** tirei o `ToUpperInvariant` e mudei o texto de `padrao` na
  origem. Cinco testes falharam, entre eles os de maiúscula e o do bloco
  `politica`. Reverti.

**Desvios**

- O campo do JSON é `taxa_cambio`, como na spec 4.2. Seu prompt dizia `taxa`,
  e segui a spec.
- Em `EscritorResultadoTests.cs`, troquei o `JsonDaSpec` pelo exemplo atual da
  spec 4.2 e acrescentei `politica` e os campos de moeda às asserções de ordem.
  O JSON antigo não podia mais passar com o contrato T-021. Fora isso, o
  arquivo ficou como estava.
- O `taxa_cambio` sai com 2 a 10 casas (formato `0.0#########`), porque a spec
  não limita as casas da taxa. Se quiser outro formato, é decisão de spec.
  Ran 1 shell command (ctrl+o to expand)

● Agent "T-029 leitura moeda e saída" finished · 2m 35s

Ran 1 shell command (ctrl+o to expand)

● T-029 está integrada (492 testes verdes). Faltam T-025 e T-026, que ainda
rodam. Quando terminarem, integro as duas e sigo para a T-028.

› Message from general-purpose
T-025 concluída no commit **1f8b8e6** (`feat(T-025): recusa moeda sem taxa e
  despesa anterior à vigência`), com o trailer Co-Authored-By. O ff-merge de
`main` trouxe e7c8359. `dotnet build` fechou com 0 avisos e `dotnet format
  --verify-no-changes` passou. `dotnet test` deu 461 testes aprovados e 0
falhas.

**Assinaturas públicas, todas em `Reembolso.Core`:**

- `Regras/RegraMoedaComTaxa` (RN-014): `sealed class`, construtor padrão,
  `IRegraEliminatoria`. Recusa com `Status.Recusado` e `Motivo.MoedaSemTaxa`
  quando `ValorArredondado == null`. O texto vem de
  `ModelosJustificativa.MoedaSemTaxa(moeda, data)`. Quem monta `ResultadoItem`
  (o Motor, na T-028) precisa deixar `ValorSolicitado` e `LimiteAplicado` nulos
  nessa recusa. A regra só devolve uma `Eliminacao`, que não carrega esses
  campos.
- `Regras/RegraVigenciaDaPolitica` (RN-015): `sealed class`, construtor
  padrão, `IRegraEliminatoria`. Recusa quando `Despesa.Data <
contexto.Politica.Vigencia`, com `Motivo.LancamentoForaDaPoliticaVigente`. Na
  data da vigência a despesa passa. O plano DT-012 chama a regra de
  `RegraVigencia`, mas usei o nome `RegraVigenciaDaPolitica` que você sugeriu.
- `CalendarioViagem.ApurarDiasDeViagem(despesas, duplicatasMantidas, periodo,
DateOnly? vigencia = null)`: o parâmetro novo é opcional. Com ele, hospedagem
  de data anterior à vigência não comprova viagem. O `Motor` continua chamando
  com 3 argumentos e compila sem alteração. **Na T-028 ele precisa passar
  `politica.Vigencia`.** Sem isso, a hospedagem fora da vigência ainda comprova
  viagem no motor.
- Hospedagem sem taxa já não comprovava viagem: o T-021 deixou
  `ValorArredondado is not > 0` no `ApurarDiasDeViagem`, que exclui o valor
  nulo. Só acrescentei o teste.

**Testes:** estão em `tests/Reembolso.Tests/RegraMoedaVigenciaTests.cs`, com
os quatro nomes de aceite da task:

- `RN014_RegraMoedaComTaxa_RecusaComOModelo` usa o texto exato da spec (GBP em
  14/07/2026).
- `RN015_AnteriorAVigencia_Recusa`.
- `RN015_NaDataDeVigencia_Processa`.
- `RN015_Hospedagem_ForaDaVigencia_NaoComprovaViagem`.
- `RN009_HospedagemSemTaxa_NaoComprovaViagem`.
- Também adicionei `RN014_RegraMoedaComTaxa_ComTaxaOuBrl_Passa`.

**Mutações:** troquei `<` por `<=` na vigência, neutralizei o corte de
vigência no calendário e inverti a checagem de nulo da moeda. Isso produziu 4
testes falhando. Depois reverti tudo, e a suíte voltou a 461 aprovados.

**Desvios:** nenhum. Não toquei no Motor, em `tasks.md`, nem nos arquivos da
T-026. A spec cobriu tudo, então não houve regra faltando.

Ran 1 shell command (ctrl+o to expand)

› Message from general-purpose
T-026 está pronta e commitada: `9b56729`, `feat(T-026): categoria com limite
  zero recusada e testes de nota e limites pela política aplicada`, com o
trailer pedido. O merge `--ff-only main` foi limpo e main continha 39319c9.

**O que mudou**

- **Código:** só `src/Reembolso.Core/Regras/RegraCategoriaDaPolitica.cs`.
  Categoria com limite 0,00 na política agora é recusada (`recusado`,
  `CATEGORIA_NAO_REEMBOLSAVEL`) com
  `ModelosJustificativa.CategoriaComLimiteZero`. Categoria ausente da política
  mantém o modelo antigo.
- **Já estava pronto (T-021/T-022):** `RegraNotaFiscal` já usa
  `Politica.PisoNotaFiscal` com o valor em BRL. `AplicadorLimites` já lê limite
  diário e da diária da política, amplia toda categoria de periodicidade `Dia`
  em viagem e nunca amplia a `Diaria`. Não há literais 60/80/250/50 no código.
  Por isso não alterei esses dois arquivos.
- **Testes:** arquivo novo
  `tests/Reembolso.Tests/PoliticaV4CategoriaNotaELimitesTests.cs`, com política
  montada em código a partir de `politica-v4.json` (CC-ENG-PLATAFORMA e
  CC-COMERCIAL). Cobre todos os nomes de aceite da task: RN005 ×3 (mais um
  extra, categoria nova no centro que a define), RN007 ×1 (mais um extra, piso
  lido da política), RN010 ×4 e RN011 ×1.
- **Dias de viagem:** `RN005_LimiteZero_HospedagemComprovaViagem` só chama
  `CalendarioViagem.ApurarDiasDeViagem`. Não toquei em conversão, vigência nem
  `CalendarioViagem` (parte da T-025).

**Verificação**

- `dotnet build`: 0 avisos e 0 erros.
- `dotnet test`: 454 testes, todos aprovados.
- `dotnet format --verify-no-changes`: limpo.
- Mutação 1: ignorar o limite zero faz 1 teste falhar.
- Mutação 2: ampliar a hospedagem e tratar categoria não-`Dia` como diária faz
  34 testes falharem. Essa foi grosseira, não isolou só a ampliação da
  hospedagem.
- As duas mutações foram revertidas e a árvore está limpa.

**Desvio (uma dúvida de spec, não é bug)**
Com `acrescimo_em_viagem_percentual` = 0, um dia de viagem gera a
justificativa "(ampliado em 0% por viagem)". É o que o modelo da spec 4.3
manda literalmente, e o limite não muda. Deixei o código assim e o teste
`RN010_AcrescimoZero_NaoAmplia` confere esse texto. Se preferirem omitir o
trecho quando o acréscimo é zero, a spec precisa dizer isso primeiro.

Não editei `tasks.md`; quem integra marca `[x]` e o hash.

● Agent "T-025 moeda sem taxa e vigência" finished · 1m 23s

● Agent "T-026 limites pela política" finished · 1m 44s

Ran 1 shell command (ctrl+o to expand)

● A onda 9 está integrada (510 testes). Agora a T-028, que é sequencial e
integra tudo no Motor.

● Agent(Executar T-028 Motor)
⎿  Backgrounded agent (↓ to manage · ctrl+o to expand)

● A T-028 está rodando. Aviso quando terminar, para seguir com a T-030.

> <ide_opened_file>The user opened the file
> c:\estudo\IA\sdd-desafio\docs\RELATORIO.md in the IDE. This may or may not be
> related to the current task.</ide_opened_file>

> continue com as próximas tasks

Ran 1 shell command (ctrl+o to expand)

● A T-028 ainda está sendo escrita no main e não foi commitada. A T-030 depende
dela, então não posso começar antes. Espero a notificação do agente.

› Message from general-purpose
T-028 está concluída no commit **64bcc08** (`feat(T-028): Motor recebe
  política e câmbio e aplica as regras na ordem da seção 8`), com o trailer
Co-Authored-By. `docs/RELATORIO.md` ficou fora do commit e `tasks.md` não foi
editado. `dotnet build` deu 0 avisos, `dotnet test` passou 515 de 515 e
`dotnet format --verify-no-changes` ficou limpo.

**Assinatura pública do Motor**

- Construtor: `Motor(Politica politica, TabelaCambio cambio)`. O
  `Motor(PoliticaAplicada)` provisório foi removido.
- Método: `Resultado Calcular(Solicitacao)`.
- O `Calcular` resolve a política do centro de custo com
  `ResolvedorPolitica.Resolver`, normaliza e converte com `ConversorMoeda`, e
  passa `aplicada.Vigencia` a `CalendarioViagem.ApurarDiasDeViagem`. Devolve a
  `PoliticaAplicada` no `Resultado`.
- A ordem das regras é: `MoedaComTaxa`, `ValorPositivo`, `Periodo`,
  `VigenciaDaPolitica`, `CategoriaDaPolitica`, `Duplicata`, `NotaFiscal`,
  `DiariasValidas`, e por último o limite no `AplicadorLimites`.
- Na recusa por moeda sem taxa, `valor_solicitado` e `limite_aplicado` saem
  nulos. Os campos de moeda do `ResultadoItem` vêm preenchidos.
- O `Resumo` soma só itens não ignorados e com valor em BRL.

**O que ficou provisório na CLI**

- `PoliticaProvisoria` agora expõe `V3` (um `Politica` sem centros de custo) e
  `CambioVazio`.
- `ComandoCalcular` usa `new Motor(PoliticaProvisoria.V3,
PoliticaProvisoria.CambioVazio)`.
- Com isso, qualquer despesa fora de BRL sai `MOEDA_SEM_TAXA` até a T-030, que
  apaga esse arquivo e passa a ler `--politica` e `--cambio`. Não implementei a
  T-030.

**Testes**

- Os de `MotorTests` e `CasosDeBordaTests` foram migrados mecanicamente para
  `new Motor(PoliticasDeTeste.V3Arquivo, PoliticasDeTeste.SemCambio)`. Adicionei
  `SemCambio` em `PoliticasDeTeste`.
- Em `tests/Reembolso.Tests/MotorOrdemETotaisTests.cs`:
  `Motor_Ordem_MoedaSemTaxaAntesDeTudo`, `Motor_Ordem_VigenciaDepoisDoPeriodo`,
  `Motor_Totais_ItemSemTaxaFicaFora` e `Motor_PoliticaAplicada_VaiNoResultado`.
- Um quinto teste, `Motor_Ordem_HospedagemAnteriorAVigenciaNaoComprovaViagem`,
  cobre a vigência passada ao calendário.
- Os esperados vêm da spec: 22 EUR × 5,93 = 130,46 (RN-014), solicitado 180,46
  e reembolsável 110 no cenário do teste de totais, e os motivos da seção 8.
- `Exemplo_ItensETotais_ConformeSecao9` continua verde.

**Mutações (todas pegas, depois revertidas)**

- Mover `RegraMoedaComTaxa` para o fim da lista: 2 testes falharam.
- Não passar a vigência ao `ApurarDiasDeViagem`: o teste de hospedagem
  anterior à vigência falhou.
- Trocar a ordem de `RegraPeriodo` e `RegraVigenciaDaPolitica`:
  `Motor_Ordem_VigenciaDepoisDoPeriodo` falhou.

**Desvios:** nenhum, e não faltou regra na spec. O `ResolvedorPolitica` guarda
no `CentroCusto` do resultado o nome como informado e compara o centro
padronizado.

Ran 1 shell command (ctrl+o to expand)

● Agent "Executar T-028 Motor" finished · 2m 1s

● Agora a T-030 (sequencial).

● Agent(Executar T-030 CLI)
⎿  Backgrounded agent (↓ to manage · ctrl+o to expand)

● A T-028 está integrada (515 testes) e marcada. A T-030 está rodando. Depois
dela lanço T-031 e T-032 em paralelo.

› Message from general-purpose
T-030 está feita no commit **af40e46** (`feat(T-030): comando calcular exige
  --politica e --cambio e lê ambos de arquivo`, com o trailer pedido). Só
entraram meus arquivos. `docs/RELATORIO.md` e `.claude/` continuam sujos e não
foram tocados.

**Verificação**

- `dotnet build`: 0 avisos, 0 erros.
- `dotnet test`: 521 aprovados, 0 falhas (eram 513 antes).
- `dotnet format --verify-no-changes`: limpo.
- Rodei a CLI de verdade com `exemplos/despesas-exemplo.json`,
  `exemplos/politica-v3.json` e `Envelope-02/cambio.json`: código 0 e
  `total_reembolsavel` 815.43.
- Sem `--politica`, a CLI sai com código 2, escreve `POLITICA_NAO_INFORMADA`
  no stderr e não cria o arquivo de saída.

**Mudanças**

- `ComandoCalcular` aceita `--politica` e `--cambio`, obrigatórios.
  - Sem `--politica`: código 2 e mensagem com `POLITICA_NAO_INFORMADA`.
  - Sem `--cambio`: código 2 e mensagem com `CAMBIO_NAO_INFORMADO`.
  - Política ou câmbio inválidos ou inexistentes: código 1 no stderr, sem
    gravar a saída. A saída antiga é preservada, pela gravação segura que já
    existia.
  - O comando usa `LeitorPolitica`, `LeitorCambio` e `new Motor(politica,
cambio)`.
- `PoliticaProvisoria.cs` foi apagado.
- Testes com os cinco nomes de aceite, mais
  `Cli_PoliticaInexistente_Codigo1_NaoGrava` e
  `Cli_PoliticaInvalidaComSaidaPreExistente_MantemConteudoAntigo`.
- Os testes antigos de `ComandoCalcular` e `ExemploPontaAPonta` passam os
  quatro argumentos. O caso de uso incorreto ganhou `--politica` repetido.

**Mutação**

- Fazer a CLI aceitar a ausência de `--politica` com um default derrubou
  `Cli_SemPolitica_Codigo2_PoliticaNaoInformada`.
- Trocar o câmbio lido por uma tabela vazia derrubou
  `Cli_CambioInvalido_Codigo1_NaoGrava`.
- As duas mutações foram revertidas e a suíte voltou a 521 verdes.

**Desvios**

- Nenhuma regra faltou na spec.
- A ordem de leitura é política, depois câmbio, depois solicitação, e o
  primeiro erro encontrado é o que aparece. A spec não fixa essa ordem.
- A mensagem de uso incorreto vem como `Erro de uso: CODIGO: falta a opção
'--x'.` seguida da linha `Uso:`, e o código fica dentro da frase.
- Os testes migrados usam `Envelope-02/cambio.json` como câmbio.
- `tasks.md` não foi editado, como pedido.
  ⎿  1 skill available

Ran 1 shell command (ctrl+o to expand)

● Agent "Executar T-030 CLI" finished · 1m 38s

● Última onda: T-031 e T-032 em paralelo, em worktrees.

● 2 background agents launched (↓ to manage)
├ T-031 testes de aceitação
└ T-032 README e CLAUDE.md

● T-001 a T-030 estão integradas e marcadas no tasks.md, e a suíte está com 521
testes verdes. T-031 e T-032 rodam em paralelo, cada uma no seu worktree, e
são as últimas. Quando terminarem, integro as duas e marco a tabela de
cobertura.

› Message from general-purpose
T-032 concluída no commit `fd717ab` (`docs(T-032): README e CLAUDE.md para
  política e câmbio em arquivo`), na branch worktree-agent-a09e865364a46759e. Só
markdown mudou: README.md e CLAUDE.md. Não editei tasks.md nem código.

Fiz o `git merge --ff-only main` antes de começar. A branch ficou em d42f0be,
o commit com a T-030.

**Verificação:** rodei o comando novo do README de verdade, com `--output` na
pasta temporária. Saiu com código 0 e `total_reembolsavel` 815,43. Apaguei o
arquivo e não sobrou `resultado.json` no repo.

**README.md**

- O comando de execução agora traz `--politica` e `--cambio`. Há também uma
  nota de como trocar para o cenário do envelope.
- A tabela de códigos de saída cobre 0, 1 e 2. Registra as mensagens
  `POLITICA_NAO_INFORMADA` e `CAMBIO_NAO_INFORMADO`, ambas com código 2.
- Duas seções novas descrevem os formatos de política e de câmbio. A de
  política usa `exemplos/politica-v3.json` inteiro e um trecho de
  `centros_custo` de `Envelope-02/politica-v4.json`. A de câmbio usa um trecho
  de `Envelope-02/cambio.json`.
- "Como a política muda" não cita mais `Politica.V3`; diz que a política vive
  só no arquivo.
- A estrutura de pastas ganhou `Envelope-02/`.
- As seções de testes e de formatação já estavam corretas e ficaram como
  estavam.

**CLAUDE.md**

- O comando de execução agora traz `--politica` e `--cambio`.
- A convenção que citava `Politica.V3` foi trocada: a política vem só do
  arquivo, as regras consultam a `PoliticaAplicada`, categoria é texto e não há
  enum (`CategoriasPolitica` só nomeia `hospedagem`).
- "Fora de escopo" agora tem os 10 bullets copiados da seção 3 da spec, sem
  alteração.

**Desvios**

- O prettier não está instalado, e `npx --no-install` falhou. Alinhei as
  tabelas do README com um script em Python. Se o prettier reformatar algo, deve
  ser só trivial.
- O Git avisou que README.md passa de LF para CRLF no commit; é a configuração
  de fim de linha do Windows.
  ⎿  2 skills available

Ran 1 shell command (ctrl+o to expand)
● Agent "T-032 README e CLAUDE.md" finished · 59s

● T-032 está integrada. Falta só a T-031, que ainda roda.

› Message from general-purpose
T-031 concluída. Commit `7149431` (`test(T-031): aceite do envelope e do
  exemplo com as políticas v3 e v4`), numa única alteração: o arquivo novo
`tests/Reembolso.Tests/AceiteEnvelopeTests.cs`. Fiz `git merge --ff-only main`
antes e o worktree já tinha o `d42f0be` (T-030).

**Verificação**

- `dotnet build`: 0 avisos, 0 erros.
- `dotnet test`: 548 aprovados, 0 falhas. Os 27 testes novos estão nesse
  total.
- `dotnet format --verify-no-changes`: limpo.
- Mutação 1 (trocar `AwayFromZero` por `ToEven` em `Normalizador.cs`): os
  testes novos **não** pegaram. O caso do 0,055 arredonda para 0,06 nos dois
  modos. Já existem testes de arredondamento em outro lugar, mas não confirmei
  se pegam essa mutação.
- Mutação 2 (dividir o acréscimo de viagem por 200 em vez de 100 em
  `AplicadorLimites.cs`): 3 testes novos falharam
  (`Envelope_Rafael_ConformeTabela93`,
  `RN010_RepresentacaoAmpliadaEmViagem_LimiteDe450` e
  `Exemplo_PoliticaV4_ConformeTabela92`). Reverti as duas mutações antes do
  commit.

**Cobertura**

- **Seção 9:** `Exemplo_PoliticaV4_ConformeTabela92` (351,43),
  `Envelope_Rafael_ConformeTabela93` (1.948,26; solicitado 2.457,52),
  `Envelope_Dani_ConformeTabela94` (373,76) e
  `Envelope_DuasExecucoes_MesmaSaida`, que compara os bytes das duas execuções
  para os dois arquivos do envelope. Os testes das tabelas conferem item a item:
  moeda, `taxa_cambio`, `data_taxa`, `valor_solicitado` (nulo no e-006),
  `valor_reembolsavel`, `status`, `motivo`, `em_viagem`, `limite_aplicado`, mais
  os totais e `politica.origem`/`centro_custo`. Também conferem justificativas
  escolhidas (d-002 e d-013 na 9.2; e-001, e-002, e-005 a e-009 na 9.3; f-003 na
  9.4). As tabelas 9.2 a 9.4 não trazem justificativa, então derivei esses
  textos à mão dos modelos da seção 4.3, nunca da saída do sistema.
- **Tabela 9.1:** o `Exemplo_ItensETotais_ConformeSecao9` existente (815,43)
  já cobre item a item, então não duplico. Acrescentei
  `Exemplo_PoliticaV3_TotalConformeTabela91`, que confere só os totais e a
  origem `padrao`.
- **Seção 7, linhas novas:** um teste por linha, nos nomes `RN014_*`,
  `RN012_*`, `RN006_*`, `RN013_*`, `RN005_*`, `RN010_*` e `RN015_*`. Uma linha
  cobre as três variantes da moeda ausente, nula e em minúsculas; a moeda
  inválida tem um teste com `""` e outro com `"EURO"`. A cultura pt-BR é
  conferida num teste extra, `Formato_UsaCulturaInvariante_...`.

**Divergências código × spec:** nenhuma; tudo passou de primeira. Não alterei
código de produção, `tasks.md`, README nem `CLAUDE.md`.

**Desvios**

- O teste existente `ExemploPontaAPontaTests` usa `Envelope-02/cambio.json`
  para o exemplo; mantive como está.
- No caso de limite zero, a spec diz "com nota" e não fixa o valor; usei
  hospedagem de R$ 200,00 com nota em `CC-ENG-PLATAFORMA`, mais uma alimentação
  no mesmo dia para provar `em_viagem` verdadeiro.
- No caso da política inválida, o limite negativo vem de uma cópia temporária
  da v4 com o limite de 60,00 trocado por -60,00.

Ran 1 shell command (ctrl+o to expand)

● Agent "T-031 testes de aceitação" finished · 2m 34s

Ran 1 shell command (ctrl+o to expand)

● Todas as tasks pendentes (T-021 a T-032) estão feitas e marcadas [x] com o
hash no tasks.md. A tabela de cobertura também está toda marcada. Na última
verificação, dotnet test passou 548 testes, dotnet format --verify-no-changes
ficou limpo e o dotnet build não mostrou avisos. A CLI rodou o exemplo com o
arquivo de política v3 e deu 815,43.

Ordem de execução

- T-021: rodei sozinha, porque ela muda os contratos.
- T-022, T-023, T-024, T-027 e T-029: cinco agentes em paralelo, cada um no
  seu worktree.
- T-025 e T-026: em paralelo, assim que as dependências de cada uma estavam
  integradas.
- T-028 e T-030: sequenciais.
- T-031 e T-032: em paralelo no final.

Integrei por cherry-pick, com dotnet test a cada task e um commit docs(tasks):
conclui T-0NN por task. Os worktrees e as branches temporárias foram
removidos. Cada agente fez uma mutação rápida no código para provar que os
testes pegam erro.

Pontos para você decidir

- Acréscimo de viagem zero: com acrescimo_em_viagem_percentual = 0, a
  justificativa sai com "(ampliado em 0% por viagem)". É o que o modelo da
  spec 4.3 manda, mas pode ficar estranho. Se quiser omitir o trecho, a spec
  precisa dizer isso primeiro.
- {percentual} fracionário: a spec só mostra "50%". O código formata até duas
  casas com vírgula (12,5).
- taxa_cambio na saída: sai com 2 a 10 casas decimais, porque a spec não fixa
  o formato.
- Ordem de leitura da CLI: lê política, depois câmbio, depois a solicitação, e
  mostra o primeiro erro. A spec não fixa essa ordem.
- Arredondamento: o teste do AwayFromZero com 0,055 não distingue ToEven de
  AwayFromZero. Só a mutação ToZero foi pega. Isso lembra o D-003.
- centros_custo: o leitor de política trata como opcional, porque a spec 9.1
  diz "sem centros_custo" para a v3.

docs/RELATORIO.md continua modificado por você, e eu não toquei nele. Ele e a
pasta .claude/ seguem fora dos commits. Faltam o relatório e o export da
sessão em docs/sessions/.

> <ide_opened_file>The user opened the file
> c:\estudo\IA\sdd-desafio\Envelope-02\politica-v4.json in the IDE. This may or
> may not be related to the current task.</ide_opened_file>

> respostas:
> 1 - ajuste a spec para omitir o trecho,
> 2 - sobre o percentual, taxa de cambio e arrendondamento, vamos definir no
> plan só trabalhar com 2 casas decimais.
> 3 - ordem da leitura do CLI pode ser esta proposta mesmo.
> 4 - Pelo que analisei do envelope, a V3 deixou de existir pois era uma regra
> fixa, agora é um arquivo à parte, e o que era V3 é basicamente o padrão da
> V4, então o parametro politica se torna obrigatorio. (Esta é uma definição
> que deve estar na SPEC, PLAN e decision)
> preencha o docs/RELATORIO.md

Searched for 1 pattern, ran 1 shell command (ctrl+o to expand)

● As quatro respostas são regras novas, então pela regra do projeto a spec, o
plano, o DECISIONS.md e as tasks mudam antes do código. Delego essa parte a um
agente.

● Agent(Spec 2.2, plan, decisions, tasks)
⎿  Backgrounded agent (↓ to manage · ctrl+o to expand)

● Enquanto isso, levanto os números do envelope no git para o relatório.

Ran 2 shell commands (ctrl+o to expand)

› Message from general-purpose
Os três commits estão feitos, só com markdown. Não rodei nenhum teste: não há
código novo, e a spec e o plano ficam à frente do código até as T-033 a T-035.
`docs/RELATORIO.md` e `.claude/` ficaram intocados e `docs/RELATORIO.md`
segue como único arquivo sujo.

**Commits (todos com o trailer `Co-Authored-By`)**

- `d80983f` docs(spec): spec 2.2, acréscimo zero, duas casas decimais e fim da
  política v3 (D-010 a D-012)
- `388d01f` docs(plan): plano 2.2, duas casas decimais, ordem de leitura e
  política sempre em arquivo (DT-013 a DT-016)
- `e015ef5` docs(tasks): tasks 2.2, T-033 a T-035 (acréscimo zero, duas casas,
  fim da política v3)

**O que entrou**

- **D-010 (acréscimo zero):** `{limite_txt}` na seção 4.3 e a RN-010 omitem o
  trecho "ampliado em ..." quando o acréscimo é 0. Entrou no aceite da RN-010,
  na seção 7 e na nova AMB-036. O limite, `em_viagem` e `limite_aplicado` não
  mudam.
- **D-011 (duas casas e ordem de leitura):** vale para o percentual do arquivo
  de política e para a taxa do arquivo de câmbio. Mais de duas casas invalida o
  arquivo e a mensagem cita o campo; zeros à direita não contam. `taxa_cambio`
  sai com duas casas e o `{percentual}` com até duas, vírgula e sem zeros à
  direita. A ordem de leitura (política, câmbio, solicitação; primeiro erro
  vence) está na seção 4 e no plano como DT-014. Criei a AMB-035 (casas) e a
  AMB-037 (ordem). A AMB-016 aponta para a AMB-035. A seção 7 ganhou 6 linhas.
- **D-012 (fim da política v3):** definição na seção 4, nota na AMB-031 e nota
  em 4.1.1 dizendo que não existe política embutida e que `--politica` é
  obrigatório, sem valor padrão. O exemplo 4.2, o aceite da seção 9 e a seção
  9.1 passam a usar `exemplos/politica-padrao.json` com `versao` "v4". As
  menções ao texto original do RH nas AMBs ficaram entre aspas. Os totais não
  mudaram (R$ 815,43).
- **Plano:** DT-013 (duas casas), DT-014 (ordem de leitura), DT-015
  (`{limite_txt}` com acréscimo zero) e DT-016 (política sempre arquivo). Tirei
  `Politica.V3` e `politica-v3` do plano, menos a menção ao nome antigo na
  DT-016.
- **Tasks:** T-033, T-034 e T-035 sequenciais, nas ondas 13, 14 e 15. Linhas
  de cobertura de RN-001, RN-010, RN-012, RN-014 e spec 4.3 voltaram para `[ ]`
  e ganharam as tasks e AMBs novas.

**O que decidi por conta própria**

- Criei AMB-035, AMB-036 e AMB-037 em vez de só mexer na AMB-016. A AMB-016 só
  ganhou um ponteiro.
- A ordem de leitura começa pelas opções (uso incorreto, código 2, como o
  `ComandoCalcular` já faz). Depois vêm política, câmbio e solicitação.
- Zeros à direita não contam como casa (`5.930` vale). Acréscimo 0 continua
  válido.
- `taxa_cambio` com 2 casas fica como número JSON com escala 2 (`5.90`). O
  plano sugere `v + 0.00m`.
- Na T-035, os helpers de teste `PoliticasDeTeste.V3` e `V3Arquivo` viram
  `SoPadrao` e `SoPadraoArquivo`. Foi escolha minha, não do usuário.
- No `tasks.md`, as menções às tasks concluídas (T-002, T-021, T-023, T-031)
  ficaram como histórico. O grep do aceite da T-035 as exclui, junto com
  `DECISIONS.md`, `docs/sessions/`, `Envelope-02/00-ENVELOPE-LACRADO.md`,
  `DESAFIO.md` e a DT-016.
- Alinhei as tabelas da spec, do plano e do `DECISIONS.md` com script Python.
  As tabelas do `tasks.md` já estavam no formato compacto `|---|` e mantive
  assim. Como o script realinha as colunas inteiras, o diff da spec ficou maior
  que o conteúdo novo, porque a linha longa de `{limite_txt}` alargou a tabela
  4.3.

**Para o usuário conferir**

- O texto do `{limite_txt}` e a linha de `{percentual}` na seção 4.3, e os
  exemplos da seção 7.
- O README e o `CLAUDE.md` ainda citam `politica-v3.json` e `Politica.V3`.
  Isso é trabalho da T-035, não mexi.
- O nome do arquivo `exemplos/politica-padrao.json` e `versao` "v4" na T-035
  (D-012).
- Não verifiquei se os fixtures atuais já têm no máximo duas casas. Conferi só
  o que o envelope mostra (5.93, 5.96, 50%).

● Agent "Spec 2.2, plan, decisions, tasks" finished · 2m 53s

● A spec 2.2, o plano e as tasks T-033 a T-035 estão commitados. Agora executo
as três em sequência, num agente só, com um commit por task.

● Agent(Executar T-033, T-034, T-035)
⎿  Backgrounded agent (↓ to manage · ctrl+o to expand)

● A spec 2.2, o plano 2.2 e o DECISIONS.md (D-010 a D-012) estão commitados, e o
agente já está executando T-033 a T-035. Só preencho o RELATORIO.md depois
que ele terminar, para os números do envelope saírem definitivos.

● Background command "sleep 240; cd /c/estudo/IA/sdd-desafio && git log
--oneline | head -4" completed (exit code 0)

● Esse aviso é só do sleep de antes, sem novidade. O agente das T-033 a T-035
continua rodando. Aviso quando terminar e então preencho o relatório.

› Message from general-purpose
T-033, T-034 e T-035 estão concluídas e commitadas no main. Ficam 566 testes,
todos verdes, e a tabela de cobertura está toda marcada `[x]`. Rodei `dotnet
  build` (0 avisos), `dotnet test` e `dotnet format --verify-no-changes` em cada
task. `docs/RELATORIO.md` e `.claude/` não foram tocados nem commitados.

| Task          | Commit                    | Commit `docs(tasks)`                    | Testes |
| ------------- | ------------------------- | --------------------------------------- | ------ |
| T-033         | 937a6d3 `feat(T-033)`     | e387598                                 | 552    |
| T-034         | a84a192 `feat(T-034)`     | b185812                                 | 566    |
| T-035         | 79345f3 `refactor(T-035)` | 6989116 (marca também as 5 linhas `[ ]` |
| da cobertura) | 566                       |

**Mutações:** cada uma derrubou testes e foi revertida.

- T-033: sem a guarda `percentual > 0`, 4 testes falham.
- T-034: sem a validação de duas casas no `LeitorCambio`,
  `RN012_Cambio_TaxaComTresCasas_RejeitaCitandoOCampo` falha.
- T-035: com o limite de alimentação do `exemplos/politica-padrao.json` mudado
  de 60 para 61, 5 testes falham.

**CLI na T-035:** `exemplos/despesas-exemplo.json` com
`exemplos/politica-padrao.json` e `Envelope-02/cambio.json` dá
`total_reembolsavel` 815.43 e código de saída 0.

**Decisões:**

- **T-033:** só o `limite_txt` mudou, em `ModelosJustificativa.LimiteTxt`. O
  esperado do `RN010_AcrescimoZero_NaoAmplia` mudou conforme a spec (copiei o
  texto da spec): `Limite diário de alimentação é R$ 90,00; excedente de R$
10,00 cortado.`
- **T-034:** `LeitorJson.ExigirAteDuasCasas` é usada em `LeitorPolitica` e
  `LeitorCambio`; a mensagem cita o campo (`taxas.2026-07-13.EUR: no máximo duas
casas decimais.`). `taxa_cambio` sai com `"0.00"`. `Formato.Percentual` já
  dava até duas casas sem zeros à direita; só acrescentei testes. Os fixtures
  `politica-v4.json`, `cambio.json` e `politica-padrao.json` cumprem duas casas.
- **T-035:** o `git mv` preservou o histórico e `versao` virou `"v4"`.
  Renomeei `V3`/`V3Arquivo` para `SoPadrao`/`SoPadraoArquivo`. `README.md`,
  `CLAUDE.md` e os testes ficaram sem "v3". As asserções de `versao: "v3"` agora
  esperam `"v4"`. O grep do aceite só acha `plan.md` (DT-016) e o histórico do
  `tasks.md`, que a task permite.

**Desvios:**

- O teste `RN010_AcrescimoZero_MantemEmViagemELimiteAplicado` está em
  `CasosDeBordaTests`, via `Motor`. `DecisaoLimite` não expõe `EmViagem`, que só
  existe no resultado do `Motor`.
- Os dois testes da CLI sobre a ordem de leitura conferem que a mensagem não
  cita a parte posterior: `despesas` no primeiro e `USD` no segundo. Não
  conferem a mensagem exata da política.
- O `CLAUDE.md` do disco já não tinha a linha "Política só em `Politica.V3`",
  então a mudança nele foi só o comando.
- Nenhuma regra faltou na spec.

Ran 1 shell command (ctrl+o to expand)

● Agent "Executar T-033, T-034, T-035" finished · 3m 39s

Ran 3 shell commands (ctrl+o to expand)

● Apliquei as quatro decisões na spec 2.2, no plano 2.2 e no DECISIONS.md, e
executei as tasks T-033 a T-035. Também preenchi o relatório. Rodei dotnet
test (566 testes), dotnet build e dotnet format no fim de cada task, tudo
verde, e o exemplo continua em R$ 815,43.

Decisões e como ficaram

┌─────┬─────────────┬──────────────────────────────────────────┬─────────┐
│ # │ Sua │ Onde entrou │ Código │
│ │ resposta │ │ │
├─────┼─────────────┼──────────────────────────────────────────┼─────────┤
│ │ Omitir o │ D-010 e AMB-036, d80983f. Com acréscimo │ │
│ 1 │ trecho com │ 0 a justificativa fica "Limite diário de │ T-033, │
│ │ acréscimo │ alimentação é R$ 90,00; ..." │ 937a6d3 │
│ │ zero │ │ │
├─────┼─────────────┼──────────────────────────────────────────┼─────────┤
│ │ Só duas │ │ T-034, │
│ 2 │ casas │ D-011 e AMB-035, plano DT-013 │ a84a192 │
│ │ decimais │ │ │
├─────┼─────────────┼──────────────────────────────────────────┼─────────┤
│ │ Ordem de │ D-011 e AMB-037, plano DT-014: opções, │ já │
│ 3 │ leitura da │ depois política, câmbio e solicitação │ estava │
│ │ CLI │ │ assim │
├─────┼─────────────┼──────────────────────────────────────────┼─────────┤
│ │ │ D-012, plano DT-016: política é sempre │ │
│ 4 │ A V3 deixa │ arquivo e --politica é obrigatório. │ T-035, │
│ │ de existir │ politica-v3.json virou │ 79345f3 │
│ │ │ exemplos/politica-padrao.json │ │
└─────┴─────────────┴──────────────────────────────────────────┴─────────┘

Na decisão 2, o arquivo de política ou de câmbio com percentual ou taxa de
mais de 2 casas passa a ser inválido, e o erro cita o campo. Você só falou em
"trabalhar com 2 casas", então essa rejeição foi escolha minha. Zeros à
direita não contam, então 5.930 vale. Na saída, taxa_cambio sai com 2 casas e
o percentual da justificativa com até 2 casas, sem zeros à direita ("50%",
"12,5%").

Na decisão 4, o nome politica-padrao.json, a versao "v4" no arquivo e os
helpers de teste SoPadrao e SoPadraoArquivo também foram escolha minha.

docs/RELATORIO.md

- Preenchi: a linha de delegação do envelope, a seção "O envelope" inteira
  (diff de absorção, o que absorveu de graça, o que resistiu, a ordem, o que a
  spec poupou) e os totais. Os números vêm do git: 71 arquivos, +5.196/−572,
  e a suíte foi de 424 para 566 testes.
- Deixei marcado <!-- REVISAR --> para você:
  - "Se eu tivesse escrito a spec sabendo desta mudança", que é opinião sua.
  - "Quantos arquivos toquei na mão" (pus 0 de código; confirme).
  - O tempo total, porque os commits não mostram o tempo de conversa e
    revisão.
  - Os três rascunhos que já estavam marcados antes.
- Ainda em aberto: os critérios de aceite da seção 9 da spec seguem sem
  marcar, e resultado.json não está no .gitignore.

O relatório está modificado e não commitado, como pediu. O .claude/ também
segue fora dos commits.
