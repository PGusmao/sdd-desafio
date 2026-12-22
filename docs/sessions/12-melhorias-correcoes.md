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

> <ide_opened_file>The user opened the file
> c:\estudo\IA\sdd-desafio\docs\sessions\11-implementando-envelop.md in the
> IDE. This may or may not be related to the current task.</ide_opened_file>

> commite o relatório

Ran 1 shell command (ctrl+o to expand)

● Commitei o relatório em 1d1b706 (docs(relatorio): preenche o envelope e
atualiza totais). O .claude/ já não aparece como pendente. O
docs/sessions/11-implementando-envelop.md ficou de fora, porque você exporta e
commita as sessões por conta própria.

> Agora só me confirma como ficou a execução do projeto passando todos os
> parametros

Ran 2 shell commands (ctrl+o to expand)
● A execução funciona com os quatro parâmetros (--input, --output, --politica e
--cambio). Rodei a CLI de verdade em três casos:

Caso: Exemplo do enunciado
Entrada: exemplos/despesas-exemplo.json, exemplos/politica-padrao.json,
Envelope-02/cambio.json
Saída: Código 0. Total solicitado 1.861,84, reembolsável 815,43 e não
reembolsável 1.046,41. A política vem com versao "v4" e origem padrao.
────────────────────────────────────────
Caso: Envelope com centro de custo
Entrada: Envelope-02/despesas-envelope.json, Envelope-02/politica-v4.json,
Envelope-02/cambio.json
Saída: Código 0. Centro CC-COMERCIAL, origem centro_custo, solicitado
2.457,52 e reembolsável 1.948,26.
────────────────────────────────────────
Caso: Sem --politica
Entrada: exemplo e câmbio, sem política
Saída: Código 2 e a mensagem POLITICA_NAO_INFORMADA: falta a opção
'--politica', seguida da linha de uso. Nenhum arquivo foi gerado.

Os dois totais batem com as tabelas 9.1 e 9.3 da spec.

Os limites no bloco politica da saída saem como 60.0, 250.0 e assim por
diante, não 60.00. A spec só exige duas casas para os valores monetários dos
itens e para taxa_cambio, então não tratei isso como erro. Se você quiser os
limites também com duas casas, é um ajuste pequeno no escritor, mas a spec
precisa dizer isso antes.

> <ide_selection>The user selected the lines 10 to 10 from
> c:\estudo\IA\sdd-desafio\exemplos\output:
> 2026-07-31

This may or may not be related to the current task.</ide_selection>

> Confira o case de teste do @exemplos/output
> ⎿  Read exemplos\output (256 lines)

Ran 2 shell commands (ctrl+o to expand)

● O exemplos/output bate com a tabela 9.2 da spec ("Mesmo exemplo com a política
v4"), linha a linha. É o caso coberto pelo teste
Exemplo_PoliticaV4_ConformeTabela92.

- Entrada: Marina Volpi, CC-ENG-PLATAFORMA, com a política v4. Alimentação sai
  em R$ 75,00, transporte em R$ 80,00 e hospedagem com limite zero.
- Totais: solicitado 1.861,84, reembolsável 351,43 e não reembolsável
  1.510,41. Os três coincidem com a spec.
- Itens: os 14 coincidem em reembolsável, status, motivo, em_viagem e
  limite_aplicado. Alguns exemplos:
  - d-002 sai parcial com 2,50.
  - d-004 sai SEM_NOTA_FISCAL.
  - d-007 sai DUPLICATA.
  - d-009 sai ignorado.
  - d-010 e d-013 saem CATEGORIA_NAO_REEMBOLSAVEL com em_viagem verdadeiro,
    porque a hospedagem recusada ainda comprova viagem.
  - d-011 sai com limite 112,50.
- Justificativas: os textos seguem os modelos da seção 4.3. A d-011 traz
  "(ampliado em 50% por viagem)" e a d-002 traz "restavam R$ 2,50 após d-001".

O arquivo é uma saída gerada, e o git o mostra como não rastreado. Se não for
fixture, vale apagá-lo ou colocá-lo no .gitignore para não ser commitado sem
querer.

> <ide_opened_file>The user opened the file c:\estudo\IA\sdd-desafio\2026-12-22
> -171450-execute-todas-as-tasks-que-ainda-estão-aguardando.txt in the IDE.
> This may or may not be related to the current task.</ide_opened_file>

> verifique se ainda há lacunas e contra exemplos, pois vou considerar done o
> desafio

Searched for 1 pattern, ran 3 shell commands (ctrl+o to expand)

● Os nomes de teste da rastreabilidade já estão checados. Agora peço uma revisão
independente da spec contra o código, procurando contraexemplos reais.

● Agent(Revisão adversarial spec vs código)
⎿  Backgrounded agent (↓ to manage · ctrl+o to expand)

● Já achei três pendências de higiene e lancei uma revisão independente da spec
contra o código, que ainda está rodando:

- Os critérios de aceite da seção 9 da spec seguem sem marcar.
- O exemplos/output não está no .gitignore.
- O tasks.md cita dois nomes de teste que não existem,
  Politica*PadraoArquivo_TemOsNumerosDoEnunciado (o teste real é
  Politica_SoPadraoArquivo*...) e alguns nomes antigos da T-020.

Quando o revisor terminar, junto os achados dele aos meus.

› Message from general-purpose
Revisão adversarial (somente leitura; nada alterado no repo). Todas as
entradas estão em
`C:\Users\Pedro\AppData\Local\Temp\claude\s\755717754954\scratchpad` como
`<nome>.i.json` (despesas), `.p.json` (política), `.c.json` (câmbio), com o
gerador `h.py`. Comando em todos os casos: `dotnet run --no-build --project
  src/Reembolso.Cli -- calcular --input <n>.i.json --politica <n>.p.json
  --cambio <n>.c.json --output <n>.out.json`.

**Verificado e sem divergência**

- As tabelas 9.1, 9.2, 9.3 e 9.4 batem item a item e nos totais: 815,43 /
  351,43 / 1.948,26 / 373,76.
- Duas execuções da mesma entrada geram arquivos idênticos (hash igual).
- Entrada inválida não grava arquivo. Saída pré-existente é mantida, e há
  teste para isso.
- Exit 2 para uso incorreto: sem `--politica` (`POLITICA_NAO_INFORMADA`), sem
  `--cambio`, subcomando ou opção desconhecidos.
- Moeda minúscula (`eur`, `usd`) vira maiúscula. Taxa de sábado usa a de 17/07
  com `data_taxa`.
- Moeda sem taxa não entra nos totais. Antes da primeira cotação também é
  `MOEDA_SEM_TAXA`.
- Hospedagem em EUR de R$ 593 sem nota é recusada por `SEM_NOTA_FISCAL` e
  comprova viagem. Hospedagem em GBP não comprova.
- Alimentação com limite 0 vira `CATEGORIA_NAO_REEMBOLSAVEL`.
- Categoria nova (`Café & Bar`) recebe o acréscimo de viagem.
- CC `" cc comercial "` resolve para `CC-COMERCIAL`, e a saída traz o texto
  como informado.
- Vigência no dia exato processa o item; o dia anterior é recusado, e a
  hospedagem anterior não comprova viagem.
- Duplicata: `eur`, `EUR` e `ALIMENTACAO` são cópias. Moeda ausente e `BRL`
  também. Moedas diferentes não.
- Validação: `valor` string, `id` com espaços, `moeda` numérica ou `éur`,
  `2026-02-30`, `descricao` nula, política com `moeda_base` `brl`, `hospedagem`
  com periodicidade `dia`, câmbio com `usd` repetido. Todos dão exit 1.
- Lista vazia fecha em 0,00.

**Achados, por severidade**

1. **BUG DE CÓDIGO + lacuna de spec: o limite ampliado não é arredondado, e os
   totais deixam de ser a soma dos itens.** Isso viola o critério de aceite da
   seção 9 ("`total_reembolsavel` é a soma exata dos itens") e a regra "valores
   monetários têm no máximo duas casas" (4.2).
   - `AplicadorLimites.LimiteDoDia` faz `limite * (1 + p/100)` sem arredondar.
     A RN-010 não diz como arredondar.
   - Caso `t1`: política v4 com `padrao.alimentacao.limite = 30.01`, 3 dias de
     viagem (hospedagem de 4 diárias), uma alimentação de R$ 100 por dia. - O limite ampliado vale 45,015. Cada item sai `valor_reembolsavel` 45,02
     e `excedente de R$ 54,99`. - Os itens somam 385,06 (250 + 3 × 45,02), mas `total_reembolsavel` sai
     385,05. - 45,02 + 54,99 = 100,01, não 100.
   - Caso `t2`: `acrescimo_em_viagem_percentual = 33.33` (aceito pela
     validação), limite 60. - O limite ampliado vale 79,998 e cada item sai 80,00. - `total_reembolsavel` sai 489,99 e `total_nao_reembolsavel` 60,01. Os
     itens somam 490,00 e 60,00.
   - Causa raiz: a política aceita `limite` e
     `nota_fiscal_obrigatoria_acima_de` com mais de 2 casas. Só percentual e taxa
     são limitados (RN-012). Exemplo: `limite = 33.333` e `piso = 100.005` são
     aceitos (`p-limite3dec`, `p-piso3dec`).
   - Correção sugerida: arredondar o limite do dia pela RN-001 e exigir 2
     casas em `limite` e `piso`. Registrar em D-xxx.

2. **BUG DE CÓDIGO: exceção não tratada, sem exit 1.** O processo cai com
   stack trace e exit code 3762504530, em vez do exit 1 da RN-012 / DT-005.
   - `c1`: despesa em USD com `valor` 7e28. Dá `OverflowException` em
     `ConversorMoeda`.
   - `c1b`: dois valores de 5e28 em BRL. Dá `OverflowException` na soma dos
     totais.
   - `c2`: hospedagem com check-in em `9999-12-31`. Dá
     `ArgumentOutOfRangeException` em `CalendarioViagem.ApurarDiasDeViagem`, em
     `AddDays`.
   - Hoje o `catch` do `ComandoCalcular` só cobre
     `SolicitacaoInvalidaException`. Falta validar faixa de valor e data, ou
     capturar `OverflowException` e `ArgumentOutOfRangeException`.

3. **BUG DE CÓDIGO (baixo): categoria da política que padroniza para vazio faz
   a categoria vazia ser reembolsável.** A RN-002 diz que categoria vazia "está
   fora da política".
   - Caso `cat-vazia`: `padrao` com a chave `"!!!"` (limite 50, `dia`). O
     leitor aceita, e `PadronizarTexto("!!!")` dá `""`.
   - Despesas com `categoria: ""`, `"???"` e `"  "` passam a ser pagas. A
     justificativa sai `Limite diário de  é R$ 50,00` e as outras viram
     `DUPLICATA`.
   - Correção sugerida: o leitor da política deve rejeitar chave de categoria
     que padroniza para vazio. Isso vale também para chave de centro de custo.

4. **LACUNA / CONTRADIÇÃO DE SPEC (baixa): RN-001 contra RN-014 no valor
   original.**
   - A RN-001 arredonda o valor antes de qualquer regra. A RN-014 converte
     sobre o produto exato do valor não arredondado.
   - Caso `tA`: - `m2` = 0,0004 USD sai `ignorado` (0,00). - `m3` = 0,004 USD tem `valor_original` 0,00, mas `valor_solicitado`
     0,02. - `m3` é recusado como `DUPLICATA de m2`, que é um item ignorado, e perde
     R$ 0,02.
   - O código segue a RN-014, e a duplicata usa o valor original arredondado.
     A spec precisa dizer qual das duas prevalece e se uma duplicata pode citar um
     item ignorado.

5. **LACUNA DE SPEC (baixa):** `periodo.competencia` aceita qualquer texto
   (`"lixo"` dá exit 0), apesar de a tabela 4.1 dizer `AAAA-MM`. A RN-012 cita
   "tipo inválido" sem definir o formato. Decidir: validar ou declarar que é
   livre.

6. **LACUNA DE SPEC (baixa):** a taxa usada é a última cotação anterior, sem
   limite de antiguidade. Despesa em 2026-12 usaria a cotação de 28/07 sem aviso.
   A `data_taxa` aparece na saída, mas a spec não diz se há prazo máximo.

7. **COMPORTAMENTO NÃO ESPECIFICADO (baixa), CLI:**
   - `--output` igual a `--input` sobrescreve a entrada em silêncio. Testado e
     confirmado.
   - Faltando `--input` e `--politica` ao mesmo tempo, o erro informado é o de
     `--input`. A spec só define a ordem de leitura dos arquivos, não a das opções
     ausentes.
   - Arquivo de política ou câmbio inexistente imprime "Solicitação inválida:
     ..." (rótulo genérico).
   - A forma `--input=X` é rejeitada com código 2.

8. **DOCUMENTAÇÃO:**
   - Todos os checkboxes da seção 9 da spec continuam `[ ]`, e o cabeçalho diz
     "Status: rascunho" na 2.2. Para dar por concluído, marcar e atualizar o
     status.
   - Várias decisões seguem "A revisar" sem fechamento: AMB-027 (parte),
     AMB-029, AMB-031 (`CAMBIO_NAO_INFORMADO`), AMB-032, AMB-033, AMB-034 e o
     modelo de AMB-026.
   - Os esperados 9.2 a 9.4 foram calculados à mão. A revisão confirmou que o
     código bate com eles.

**Itens do envelope lacrado**

- A, B, a dica de "política padrão" e a de "taxa da data" estão cobertos
  (RN-013, RN-014, AMB-025 a AMB-030).
- O item C está declarado fora de escopo, na seção 3 e em D-008. Como é
  opcional, não há perda.
- Não achei item do envelope sem cobertura nem fora de escopo.
- Sugestão de arquivos em `exemplos/envelope/`: os fixtures estão em
  `Envelope-02/`, o que é aceitável.

**Cobertura de testes dos critérios da seção 9**

- Demonstrados por teste: duas execuções com os mesmos bytes
  (`Cli_MesmaEntradaDuasVezes_BytesIdenticos`), sem arquivo em entrada inválida,
  ordem política antes da solicitação, exit 2, e as tabelas 9.x.
- Não achei teste para os achados 1 a 4 acima. Os testes cobrem limite com 2
  casas e acréscimo de 50% ou 12,5% sobre limites "redondos". Não há teste de
  overflow nem de data máxima.
- Fora dos achados, não vi divergência entre spec, plan, tasks e DECISIONS. As
  menções restantes a "v3" são históricas, em D-xxx e nas AMBs, e coerentes com
  a D-012.

● Ainda há lacunas. As tabelas 9.1 a 9.4 batem item a item, mas a revisão achou
três bugs reproduzíveis e algumas lacunas de spec. Não alterei nada, porque as
correções 1, 2 e 4 criam regra nova e você decide antes.

Bugs de código (reproduzidos)

1. O limite ampliado em viagem não é arredondado, e o total deixa de ser a
   soma dos itens.
   - Efeito: com alimentacao.limite = 30.01 e 50% de acréscimo, o limite
     ampliado vale 45,015. Cada item sai 45,02 e o total_reembolsavel sai
     385,05, quando a soma dos itens dá 385,06. Isso quebra o critério da
     seção 9 ("soma exata dos itens").
   - Causa: a política aceita limite e nota_fiscal_obrigatoria_acima_de com
     mais de 2 casas, e a RN-010 não diz como arredondar.
   - Correção sugerida: arredondar o limite do dia pela RN-001 e exigir 2
     casas em limite e no piso da nota, como já foi decidido para percentual e
     taxa (D-011).
2. Estouro numérico derruba a CLI com stack trace em vez de código 1. Acontece
   com valor 7e28 em USD, com dois valores de 5e28 e com check-in em
   9999-12-31. Correção: validar a faixa de valor e de data, ou capturar essas
   exceções.
3. Categoria vazia pode ser paga. Se a política tem a chave "!!!", ela
   padroniza para texto vazio. Despesas com categoria "" ou "???" passam a ser
   reembolsadas, contra a RN-002. Correção: o leitor da política rejeita
   chave que padroniza para vazio.

Lacunas de spec

- A RN-001 arredonda o valor antes de tudo, mas a RN-014 converte sobre o
  valor exato. Um item de 0,004 USD fica com valor_original 0,00 e
  valor_solicitado 0,02, e ainda pode ser recusado como duplicata de um item
  ignorado. A spec precisa dizer qual regra prevalece.
- periodo.competencia aceita qualquer texto, embora a tabela 4.1 diga AAAA-MM.
- A taxa de câmbio usa a última cotação anterior sem prazo máximo de
  antiguidade.
- Na CLI:
  - --output igual a --input sobrescreve a entrada sem aviso.
  - Arquivo de política inexistente sai com o rótulo "Solicitação inválida".
  - A forma --input=X dá código 2.

Documentação, o que falta para dar por concluído

- Os checkboxes da seção 9 da spec seguem [ ], e o cabeçalho ainda diz
  "Status: rascunho".
- Várias AMBs seguem "A revisar": 027, 029, 031, 032, 033, 034 e o modelo
  da 026.
- O tasks.md cita nomes de teste que não existem (o T-035 diz
  Politica*PadraoArquivo*..., mas o real é Politica*SoPadraoArquivo*..., e há
  nomes antigos da T-020).
- exemplos/output ainda não está no .gitignore.

Cobertura do envelope: os itens A e B estão cobertos, e o C está declarado
fora de escopo (D-008). Não achei item do envelope sem cobertura.

Minha sugestão: tratar os achados 1, 2 e 3 como uma decisão D-013 mais uma
task, e fechar a documentação (marcar a seção 9, resolver as AMBs e corrigir
os nomes de teste). Os outros itens você decide se entram ou se ficam
declarados na spec. Quer que eu faça isso?

● Agent "Revisão adversarial spec vs código" finished · 4m 25s

> Aprovo a correção dos bugs e lacunas, documente na spec, plan e task e
> decision e

● Sua mensagem terminou cortada ("...task e decision e"). Entendi que é para
documentar e corrigir tudo o que o revisor achou, e é isso que faço. Primeiro
a documentação (spec, plano, tasks e DECISIONS.md), depois o código.

● Agent(Spec 2.3, D-013, tasks de correção)
⎿  Backgrounded agent (↓ to manage · ctrl+o to expand)

● A documentação da spec 2.3 está sendo escrita pelo agente, e o código vem
depois dela. Aviso quando estiver pronta.

› Message from general-purpose
Os sete achados estão documentados: spec 2.3, plan 2.3 e tasks 2.3, mais uma
decisão D-013 que agrupa tudo. Não escrevi nem alterei código nem testes, e
não rodei `dotnet test` (só documentação). `docs/RELATORIO.md` e
`docs/sessions/11-*.md` seguem sujos e fora dos commits.

**Commits**

- `7f0b8e6` `docs(spec): spec 2.3, lacunas da revisão adversarial (D-013)` —
  spec.md e DECISIONS.md juntos.
- `c015f80` `docs(plan): plano 2.3, ... (DT-017 a DT-022)`
- `edf24b6` `docs(tasks): tasks 2.3, T-036 a T-041 ...`
- `4f6e837` `chore: ignora exemplos/output e resultado.json` — quarto commit,
  só o `.gitignore`.

Todos têm o trailer `Co-Authored-By: Claude Sonnet 5.5`. As tabelas de spec,
plan e DECISIONS foram alinhadas com script Python; as de tasks.md ficaram no
estilo compacto que já tinham.

**Escolhi uma decisão só, a D-013**, com as AMB-038 a AMB-044:

- **AMB-038:** limite ampliado arredondado; `limite` e
  `nota_fiscal_obrigatoria_acima_de` com no máximo 2 casas.
- **AMB-039:** faixas de valor e data (nova seção 4.1.3); falha inesperada
  vira código 1.
- **AMB-040:** chave vazia ou repetida na política.
- **AMB-041:** despesa `ignorado` fora da duplicata (RN-003/RN-006 e seção 8).
- **AMB-042:** competência `AAAA-MM`, sem precisar coincidir com
  `inicio`/`fim`.
- **AMB-043:** cotação sem prazo de antiguidade, com a `data_taxa` como
  registro de auditoria.
- **AMB-044:** `SAIDA_IGUAL_A_ENTRADA`, rótulos `Política inválida:`, `Câmbio
inválido:` e `Solicitação inválida:`, `--opcao=valor` como uso incorreto.

A AMB-037 foi atualizada com a ordem das opções. Entraram 19 linhas na seção
7, 2 critérios novos na seção 9 e 2 perguntas ao RH na seção 10.

**Tasks criadas** (todas `[ ]`, com Atende/Depende/Aceite):

- **T-036:** limite ampliado arredondado; `limite` e piso com 2 casas.
- **T-037:** faixas de valor e data; falha inesperada vira código 1.
- **T-038:** chave vazia ou repetida na política.
- **T-039:** `ignorado` fora da duplicata.
- **T-040:** competência `AAAA-MM`; teste de que a cotação não tem prazo.
- **T-041:** CLI — rótulos, `SAIDA_IGUAL_A_ENTRADA`, `--opcao=valor`, ordem
  das opções.

Ondas: 16 = T-036 em paralelo com T-039; 17 = T-037; 18 = T-038, T-040 e T-041
em paralelo. A tabela de cobertura voltou a `[ ]` nas regras tocadas (RN-001,
002, 003, 005, 006, 010, 012, 014 e a spec 4.3).

**Escolhas por conta própria**

- **Faixas:** valor, limite e piso até 1.000.000.000.000,00; percentual até
  1.000; taxa até 1.000.000,00.
- **Datas:** 1900-01-01 a 2100-12-31, em vez de 0001..9998. Com 0001..9998,
  `data + diárias` ainda estoura num período longo, então escolhi a faixa mais
  estreita.
- **Chaves repetidas na política:** o código já recusava depois de padronizar;
  só passou a estar na spec, com teste na T-038.
- **Ordem das opções (7d):** conferi no código, que já informa a primeira
  ausente na ordem `--input`, `--output`, `--politica`, `--cambio`. Só
  registrei.
- **`--opcao=valor` (7c):** já dá "opção desconhecida" com código 2. Só
  registrei e acrescentei teste.
- **Duplicata (item 4):** a seção 8 já avalia o valor não positivo (regra 2)
  antes da duplicata (regra 6), mas as cópias são apuradas antes de tudo. Por
  isso acrescentei uma frase na introdução da seção 8, sem mudar a ordem das
  regras.
- **`SAIDA_IGUAL_A_ENTRADA`:** comparação sem distinguir maiúsculas só no
  Windows; links simbólicos e físicos não são resolvidos, e a spec declara isso.
- **Seção 9:** marquei `[x]` os critérios com teste existente, citando o nome
  do teste (9.1, 9.2, 9.3 e 9.4, política aplicada, sem `--politica`/`--cambio`,
  todo item na saída, justificativa igual ao modelo, solicitação inválida não
  grava, duas execuções iguais). Deixei `[ ]` a soma exata do total e os casos
  da seção 7: a soma exata só fica garantida depois da T-036, e as linhas novas
  da seção 7 ainda não têm teste.
- **Nomes de teste:** T-035 corrigido para
  `Politica_SoPadraoArquivo_TemOsNumerosDoEnunciado`. Na T-020,
  `Justificativa_DiariasInvalidas_TextoExatoDaSpec` virou
  `Justificativa_ModeloPorMotivo_TextoExatoDaSpec` (linha `DIARIAS_INVALIDAS`) e
  `Saida_Motivo_DiariasInvalidas` virou `Saida_StatusEMotivo_ComoNaSpec` (linha
  `DiariasInvalidas`). Conferi por grep os demais nomes da T-020: todos
  existem.

**Para você decidir**

- **Status da spec:** continua `rascunho` no cabeçalho. Não toquei.
- **AMBs antigas "A revisar":** AMB-026 (modelo), AMB-027, AMB-029, AMB-031,
  AMB-032, AMB-033, AMB-034 e as partes marcadas em AMB-023 e AMB-025. Não mudei
  nenhuma.
- **AMBs novas com parte "A revisar":** AMB-039 (valores das faixas), AMB-037
  e AMB-044 (rótulos, `SAIDA_IGUAL_A_ENTRADA`, ordem das opções). Os valores e
  os nomes foram escolhidos por mim, não por você ou pelo RH.
- **Seção 10:** duas perguntas novas ao RH — prazo máximo da cotação e se os
  tetos de valor e data servem.
- **Teste de falha inesperada (T-037):** é um `[Theory]` com entradas
  patológicas (aninhamento enorme, `1e999`, caminho inválido). Quem implementar
  precisa achar quais delas hoje escapam como exceção.

● A documentação 2.3 está commitada, com a D-013 e as tasks T-036 a T-041.
Executo a onda 16: T-036 e T-039 em paralelo.

● 2 background agents launched (↓ to manage)
├ T-036 limite arredondado
└ T-039 ignorado fora da duplicata

● Agent "Spec 2.3, D-013, tasks de correção" finished · 6m 21s

● T-036 e T-039 estão rodando em paralelo. Quando terminarem, integro as duas e
lanço a T-037 (faixas e estouro), depois T-038, T-040 e T-041 em paralelo.

› Message from general-purpose
T-036 concluída. Commit **d266fad** `fix(T-036): limite ampliado em viagem
  arredondado pela RN-001 e limite e piso da política com até duas casas`, com o
trailer pedido. Fica na branch `worktree-agent-a8c515660f6a6d852`, depois do
`git merge --ff-only main` (4f6e837).

**Código**

- `AplicadorLimites.LimiteDoDia`: o limite ampliado em viagem passa por
  `Math.Round(v, 2, AwayFromZero)`. O valor arredondado é o que consome, vai a
  `LimiteAplicado` e entra na justificativa.
- `LeitorPolitica`: `limite` (em `padrao` e em `centros_custo`) e
  `nota_fiscal_obrigatoria_acima_de` usam `LeitorJson.ExigirAteDuasCasas`. O
  erro cita o campo, por exemplo `padrao.alimentacao.limite` ou
  `centros_custo.CC-X.alimentacao.limite`.

**Testes** (novo arquivo
`tests/Reembolso.Tests/LimiteAmpliadoArredondadoTests.cs`)

- Os nomes do Aceite estão todos lá:
  - `RN010_LimiteAmpliado_ArredondaPelaRN001`: 30,01 com 50% e alimentação de
    R$ 50,00 dá `parcial`, 45,02, `limite_aplicado` 45,02 e a justificativa da
    spec.
  - `RN010_PercentualComDuasCasas_LimiteArredondado`: 60,00 com 33,33% dá
    80,00; R$ 85,00 fica `parcial` com 80,00.
  - `RN010_LimiteAmpliadoFracionario_TotalEASomaExataDosItens`: dois itens no
    mesmo dia, o total é igual à soma dos itens (245,02, contando a hospedagem de
    200 que cria o dia de viagem).
  - `RN001_LimiteAmpliado_MeioCentavoSobe`: 45,015 vira 45,02.
  - `RN012_Politica_LimiteComTresCasas_RejeitaCitandoOCampo`: 60.001 em
    `padrao`.
  - `RN012_Politica_LimiteComZerosADireita_Aceita`: 60.000.
  - `RN012_Politica_PisoComTresCasas_RejeitaCitandoOCampo`: 100.005.
- Acrescentei
  `RN012_Politica_LimiteComTresCasasNoCentroDeCusto_RejeitaCitandoOCampo` para o
  caso do mesmo limite dentro de um centro de custo.

**Verificação**

- `dotnet build` com 0 avisos e 0 erros.
- `dotnet test`: 574 aprovados, 0 falhas (as tabelas 9.1 a 9.4 continuam
  verdes).
- `dotnet format --verify-no-changes` sem diferenças.
- Mutação: removi o `Math.Round` e 4 testes falharam. Restaurei, e a suíte
  voltou a passar.

**Desvios:** nenhum. Não editei `tasks.md`, não toquei em
`ResolvedorDuplicatas` e não faltou regra na spec. O git avisou que o fim de
linha LF será trocado por CRLF nos dois arquivos que mexi
(`AplicadorLimites.cs` e o novo teste); o commit saiu normalmente.

Ran 1 shell command (ctrl+o to expand)

● Agent "T-036 limite arredondado" finished · 1m 37s

Ran 2 shell commands (ctrl+o to expand)

● T-036 está integrada (574 testes verdes). A T-037 não toca em duplicata, então
já a lanço enquanto a T-039 termina.

● Agent(T-037 faixas e falha inesperada)
⎿  Backgrounded agent (↓ to manage · ctrl+o to expand)

● A T-036 está integrada, e T-037 e T-039 rodam em paralelo. Quando as duas
voltarem, integro e lanço T-038, T-040 e T-041.
› Message from general-purpose
T-039 concluída no commit `fb5ff16` (`fix(T-039): despesa ignorada não entra
  na detecção de duplicata`), na branch worktree-agent-ae467e1847554d6ba, depois
do ff-only com main (4f6e837). Não editei tasks.md.

**Código:** em `src/Reembolso.Core/ResolvedorDuplicatas.cs`, o laço de
agrupamento pula (`continue`) as despesas com `ValorArredondado <= 0m`. É o
mesmo predicado da `RegraValorPositivo`, então a ignorada não é original nem
cópia. A chave continua com o valor original arredondado. Despesa sem valor em
BRL (moeda sem taxa, `null`) segue no grupo, e GBP duplicada continua em
`MOEDA_SEM_TAXA`. Atualizei o doc-comment com RN-003 e AMB-041.

**Testes:** arquivo novo
`tests/Reembolso.Tests/ResolvedorDuplicatasIgnoradoTests.cs`, com os 5 nomes
do Aceite:

- `RN006_Ignorado_NaoEMantida`
- `RN006_Ignorado_NaoECopia`
- `RN006_DoisIgnorados_NenhumaDuplicata`
- `RN006_ChaveContinuaOValorOriginalArredondado`
- `RN006_SemTaxa_ContinuaComAMoedaSemTaxaAntes`

Os testes passam pelo `Motor` com USD a 5,50. No contraexemplo, 0,0004 USD sai
`ignorado` e 0,004 USD sai `aprovado` com R$ 0,02, nas duas ordens.

**Verificação:**

- `dotnet build`: 0 avisos, 0 erros.
- `dotnet test`: 571 aprovados, 0 falhas.
- `dotnet format --verify-no-changes`: ok.
- Mutação (filtro trocado por `<= -999m`): `RN006_Ignorado_NaoEMantida` falhou
  e as outras passaram. Restaurei o filtro e o diff final confere.

**Desvios:**

- Dias de viagem e hospedagem ignorada: `CalendarioViagem.ApurarDiasDeViagem`
  já exclui `ValorArredondado` ≤ 0, então não mudei nada lá. A hospedagem
  ignorada deixa de entrar no grupo e, com isso, também não pode ser mantida nem
  fornecer nota herdada (RN-007). Não escrevi teste específico para a
  hospedagem ignorada.
- `RN006_Ignorado_NaoECopia` passa mesmo sem o filtro, porque a ignorada cai
  em `ValorNaoPositivo` antes de `Duplicata`. O teste cobre o resultado
  esperado, mas só `NaoEMantida` quebra na mutação.
- Rodei `git checkout -p` por engano durante a mutação. Ele travou sem
  descartar nada e o working tree ficou como esperado.
- Faltou nenhuma regra na spec.

Ran 1 shell command (ctrl+o to expand)

● Agent "T-039 ignorado fora da duplicata" is waiting on its own background work
· 3m 24s

● T-039 está integrada (579 testes). Aguardo a T-037, de que T-038, T-040 e
T-041 dependem por tocarem os mesmos leitores e a CLI.

› Message from general-purpose
T-037 está feita no commit **e22669a**, na branch
worktree-agent-a3f3dae8b8a24018d. O `git merge --ff-only main` funcionou e a
main continha o 914ba58. O build tem 0 avisos, `dotnet test` dá 600 aprovados
e 0 falhas, e `dotnet format --verify-no-changes` não acusa diferenças.
`tasks.md` não foi editado.

**O que mudou**

- **`LeitorJson`:** ganhou as constantes das faixas, `ExigirFaixa` e
  `ExigirDataNaFaixa`. `ComoData` e `Data` já aplicam a faixa de datas. Número
  que não cabe em `decimal` agora dá "número fora do que o sistema comporta",
  citando o campo.
- **`LeitorSolicitacao`:** usa a faixa de data nas datas e a faixa de ±10¹² em
  `despesas[].valor`.
- **`LeitorPolitica`:** limite e piso vão de 0 a 10¹², e o percentual de 0 a

1000. A vigência passa pela faixa de data.

- **`LeitorCambio`:** a taxa vai até 1.000.000,00 e a chave de `taxas` passa
  pela faixa de data.
- **`ComandoCalcular`:** o corpo foi movido para `Processar`, envolto num
  `catch (Exception)` final. A saída é `Falha inesperada: <Message>` em
  `stderr`, código 1, sem pilha e sem arquivo gravado.
- **Testes:** `tests/Reembolso.Tests/FaixasEFalhaInesperadaTests.cs` (arquivo
  novo) cobre todos os testes do Aceite da task, com o [Theory]
  `Cli_EntradaPatologica_Codigo1SemStackTrace`.

**O que escapava de verdade, reproduzido antes de corrigir**

- **Com o `ComandoCalcular` antigo e as faixas já ativas:** só uma entrada
  escapou como exceção, uma string JSON com surrogate solto (`"\ud800"`).
  `JsonElement.GetString` lança `InvalidOperationException`, que o `catch` de
  `SolicitacaoInvalidaException` não pegava.
- **Os outros casos do [Theory]:** aninhamento de 1.000 níveis, `1e999`,
  caminho inválido, saída ou entrada apontando para pasta e valor no teto já
  saíam com código 1. Os testes ficaram no Theory como proteção.
- **Casos do revisor:** o valor 7e28 em USD e os dois valores de 5e28 BRL só
  estouravam no `Motor`, e agora são barrados pelas faixas.

**Verificação**

- **Mutação:** troquei `TetoTaxa` por `decimal.MaxValue` no `LeitorCambio` e 5
  testes ficaram vermelhos. Reverti. A segunda mutação (neutralizar a faixa de
  data) não compilou por causa de `TreatWarningsAsErrors`, então não conta como
  verificação.
- **CLI à mão:** os três casos do revisor terminam com código 1, sem stack
  trace e sem arquivo de saída.
  - 7e28 USD: `despesas[0].valor: valor fora da faixa aceita (de
-1000000000000 até 1000000000000).`
  - Dois valores de 5e28 BRL: a mesma mensagem.
  - Check-in 9999-12-31: `despesas[0].data: data fora da faixa aceita (de
1900-01-01 até 2100-12-31).`

**Desvios**

- Não testei UTF-8 inválido. `File.ReadAllText` troca os bytes por U+FFFD e o
  programa continua com código 0, comportamento que a spec não cobre. Não é um
  bug que a task peça para corrigir, mas fica o aviso.
- As mensagens de erro ainda saem com o rótulo fixo `Solicitação inválida:`.
  Os rótulos por arquivo são da T-041, então não mexi.
- `LeitorSolicitacao` continua com helpers próprios, e só inseri as chamadas
  de faixa neles, para não conflitar com a T-040, que corre em paralelo.

Não faltou regra na spec.

Ran 1 shell command (ctrl+o to expand)

● Agent "T-037 faixas e falha inesperada" finished · 2m 31s

● Última onda: T-038, T-040 e T-041 em paralelo.

● 3 background agents launched (↓ to manage)
├ T-038 chaves vazias política
├ T-040 competência e cotação
└ T-041 CLI rótulos e saída

● T-037 está integrada (605 testes), e T-038, T-040 e T-041 rodam em paralelo.
Quando voltarem, integro as três, marco a cobertura e rodo a verificação
final.

› Message from general-purpose
T-038 concluída no commit c40b09b (`fix(T-038): rejeita chave de política que
  vira vazia e testa chaves repetidas`, com o trailer Co-Authored-By). O merge
`--ff-only main` trouxe o 5b5fd25 (T-037). `dotnet build` fechou com 0 avisos
e 0 erros, `dotnet test` com 611 aprovados e 0 falhas, e `dotnet format
  --verify-no-changes` sem diferenças.

- **Código:** só `src/Reembolso.Cli/LeitorPolitica.cs` mudou. Chave que
  `PadronizarTexto` reduz a "" agora é rejeitada em `padrao`, em `centros_custo`
  e em categoria dentro de centro. A mensagem cita o campo, por exemplo
  `padrao.---` e `centros_custo.!!!`.
- **Testes novos:**
  `tests/Reembolso.Tests/PoliticaChaveVaziaOuRepetidaTests.cs` tem 6 testes.
  - **Categoria vazia:**
    `RN012_Politica_CategoriaQueViraVazia_Rejeita_NoPadrao` (`"---"`) e
    `..._DentroDeCentro` (`"..."`).
  - **Centro vazio:** `RN012_Politica_CentroDeCustoQueViraVazio_Rejeita`
    (`"!!!"`).
  - **Chaves repetidas:**
    `RN012_Politica_ChavesRepetidasAposPadronizar_Rejeita_Categoria`
    (`Alimentação` e `alimentacao`) e `..._Centro` (`CC-ADM` e `cc-adm`). O
    comportamento já existia e agora tem teste.
  - **Categoria vazia de despesa:**
    `RN005_CategoriaVaziaDeDespesa_ContinuaForaDaPolitica` passa por
    `LeitorPolitica`, `LeitorSolicitacao` e `Motor`. O item sai `Recusado` com
    `CATEGORIA_NAO_REEMBOLSAVEL`.
- **Mutação:** voltei `LeitorPolitica.cs` ao estado anterior com `git
checkout` e rodei os testes novos. Os 3 de chave vazia falharam. Os de chave
  repetida e o do RN005 passaram, como esperado. Depois restaurei o arquivo; o
  diff dos 10 acréscimos voltou intacto.
- **Caso do revisor (chave `"!!!"` em `padrao`):** não rodei o CLI com esse
  arquivo. Sem a correção, a chave padroniza para "" e vira uma categoria vazia
  no `padrao`. Isso bate com a categoria vazia de despesa, que então seria paga,
  como o revisor descreveu. O teste
  `..._CategoriaQueViraVazia_Rejeita_NoPadrao` usa `"---"` e fecha esse caso.

Desvios: não toquei em `tasks.md`, em `LeitorSolicitacao` nem em
`ComandoCalcular`, nem na spec e no plan (a spec 2.3 e o DT-019 já cobriam a
regra).

Sobrou um arquivo solto fora do repositório, `c:\tmp_lp.bak`. Foi um erro meu
de caminho ao fazer o backup da mutação. A remoção foi bloqueada pela checagem
de segurança do ambiente, então peço que alguém apague esse arquivo à mão.

Ran 1 shell command (ctrl+o to expand)

● Agent "T-038 chaves vazias política" finished · 1m 17s

● T-038 está integrada (611 testes). Faltam T-040 e T-041.

› Message from general-purpose
T-041 está feita no commit **258a500** (`fix(T-041): rótulos de erro por
  arquivo, SAIDA_IGUAL_A_ENTRADA e testes de --opcao=valor e ordem das opções`,
com o trailer pedido). O `git merge --ff-only main` funcionou e a base tinha
5b5fd25. Não mexi em `tasks.md` nem nos leitores.

**O que mudou**

- `src/Reembolso.Cli/ComandoCalcular.cs`:
  - Há um `try` por leitor (política, câmbio e solicitação), na ordem política
    → câmbio → solicitação. Cada um usa o seu rótulo: `Política inválida:`,
    `Câmbio inválido:`, `Solicitação inválida:`. Arquivo inexistente ou ilegível
    cai no rótulo do próprio arquivo, porque o leitor já lança
    `SolicitacaoInvalidaException`.
  - Antes de ler qualquer arquivo, `--output` é comparado com `--input`,
    `--politica` e `--cambio` por `Path.GetFullPath`. A comparação ignora
    maiúsculas só no Windows (`OperatingSystem.IsWindows()`) e não resolve links.
    Se forem iguais, a CLI sai com código 2 e a mensagem `Erro de uso:
SAIDA_IGUAL_A_ENTRADA: '--output' aponta para o mesmo arquivo de
'--politica'.`, seguida da linha de uso. Nada é lido nem gravado.
  - `--opcao=valor` e a ordem das opções ausentes já se comportavam como a
    spec pede, então só ganharam testes.
- Novo `tests/Reembolso.Tests/ComandoCalcularErrosTests.cs`, com os testes do
  Aceite:
  - `Cli_SaidaIgualAEntrada_Codigo2_SaidaIgualAEntrada` e
    `Cli_SaidaIgualAEntrada_NaoLeNemGrava`, ambos [Theory] sobre `--input`,
    `--politica` e `--cambio`. Cobrem caminho absoluto, `./`, relativo ao
    diretório atual e, no Windows, maiúsculas diferentes. O segundo confere que o
    arquivo de entrada fica byte a byte intacto.
  - Os rótulos, cada um com arquivo inexistente e com arquivo inválido, todos
    com código 1: `Cli_PoliticaInexistente_RotuloPoliticaInvalida`,
    `Cli_PoliticaInvalida_RotuloPoliticaInvalida`,
    `Cli_CambioInvalido_RotuloCambioInvalido`,
    `Cli_SolicitacaoInvalida_RotuloSolicitacaoInvalida`. Acrescentei
    `Cli_CambioInexistente_RotuloCambioInvalido`,
    `Cli_SolicitacaoInexistente_RotuloSolicitacaoInvalida`,
    `Cli_PoliticaECambioInvalidos_InformaSoAPolitica` e
    `Cli_SaidaIgualAEntrada_ArquivoDeEntradaInexistente_AindaCodigo2`.
  - `Cli_OpcaoComIgual_Codigo2_UsoIncorreto` (as quatro opções com `=`) e
    `Cli_OpcaoComIgual_NoLugarDaOpcao_Codigo2`.
  - `Cli_OpcoesAusentes_InformaAPrimeiraDaOrdem`, com os três casos da spec.

**Verificação**

- `dotnet build` ficou com 0 avisos e 0 erros.
- `dotnet test` passou com 625 testes e nenhuma falha.
- `dotnet format --verify-no-changes` ficou limpo.
- Mutação 1, que desligava a checagem de saída igual à entrada: os testes de
  `SaidaIgualAEntrada` falharam.
- Mutação 2, que mudava o texto do rótulo `Câmbio inválido:`:
  `Cli_CambioInvalido_RotuloCambioInvalido` falhou.
- As duas mutações foram revertidas, e o diff final é só o da implementação.
- Rodei a CLI à mão em quatro casos:
  - `--output` igual à política, com `./x/../P.JSON`: código 2,
    `SAIDA_IGUAL_A_ENTRADA`, política intacta.
  - Política inexistente: código 1, `Política inválida: ...`.
  - `--input=x`: código 2, `opção desconhecida '--input=x'`.
  - Execução normal: código 0.

**Desvios**

- Nenhum de regra. A mensagem leva o prefixo `Erro de uso:` e a linha de uso,
  como os outros erros de uso. A spec só fixa o token `SAIDA_IGUAL_A_ENTRADA`.
- Num teste manual meu, um `p.json` caiu na raiz do repositório e entrou no
  commit sem querer. Removi o arquivo e dei `--amend`, então o commit final tem
  só os 2 arquivos acima.

Ran 1 shell command (ctrl+o to expand)

● Agent "T-041 CLI rótulos e saída" finished · 1m 54s

› Message from general-purpose
T-040 concluída no commit **6837de1**, `fix(T-040): valida competência AAAA-MM
  e testa cotação sem prazo de antiguidade`, com o trailer pedido. Antes dele,
`git merge --ff-only main` deixou o worktree em 5b5fd25 (T-037).

- **Código:** `src/Reembolso.Cli/LeitorSolicitacao.cs` ganhou o método
  `Competencia`. Ele exige `AAAA-MM` com mês de 01 a 12 e, se falhar, lança
  `SolicitacaoInvalidaException` com a mensagem `periodo.competencia:
competência inválida '...'`. A competência não é cruzada com `inicio` e `fim`.
  Não mexi no código da cotação, só no teste.
- **Testes novos:** `tests/Reembolso.Tests/CompetenciaECotacaoAntigaTests.cs`,
  com os quatro testes do Aceite:
  - `RN012_Competencia_FormatoAAAAMM_Aceita`: `2026-07`, `2026-12` e
    `0001-01`.
  - `RN012_Competencia_Invalida_RejeitaCitandoOCampo`: os 8 valores do Aceite.
  - `RN012_Competencia_NaoPrecisaCoincidirComPeriodo_Aceita`: passa pelo
    `Motor`, e a saída copia `2026-06` com período de julho.
  - `RN014_CotacaoMuitoAntiga_Vale`: cotação 211 dias antes (2026-01-01 para
    2026-07-31); converte e `data_taxa` informa a data.
- **Verificação:**
  - `dotnet build` ficou com 0 avisos e 0 erros.
  - `dotnet test` passou com 618 aprovados e 0 falhas, incluindo as tabelas
    9.x e `Exemplo_ItensETotais_ConformeSecao9`.
  - `dotnet format --verify-no-changes` ficou sem diferenças.
  - Mutação: troquei o teste do mês por `>= 0`, 2 testes falharam, e restaurei
    o código a partir de um backup. A árvore voltou a 618 verdes.
  - Todo `competencia` nos JSON do repositório é `"2026-07"`, e a CLI com
    `exemplos/despesas-exemplo.json` saiu com código 0.
- **Desvio:** o teste existente
  `LeitorSolicitacaoTests.RN012_OutrosTextosVazios_Aceita` usava `competencia:
""`, que agora é rejeitada pela spec 4.1 e AMB-042. Troquei só esse valor para
  `"2026-07"` em `tests/Reembolso.Tests/LeitorSolicitacaoTests.cs`; o objetivo
  do teste (textos vazios nos demais campos) continua o mesmo.
- **Não toquei:** `tasks.md`, `LeitorPolitica` e `ComandoCalcular`/`Program`.
  Quem integra precisa marcar `[x]` e registrar o hash 6837de1 na T-040.
- **Aviso do git:** o commit emitiu só avisos de LF→CRLF nos dois arquivos de
  teste. Nenhuma regra faltou na spec.

● Agent "T-040 competência e cotação" finished · 1m 58s

Ran 3 shell commands (ctrl+o to expand)

● Os bugs e as lacunas que a revisão apontou foram corrigidos e documentados, e
o repositório está commitado. Na última verificação, dotnet test passou com
644 testes e dotnet build e dotnet format ficaram limpos. Sua mensagem
terminou cortada ("...task e decision e"). Entendi que era para documentar e
também corrigir, e fiz as duas coisas.

Documentação (7f0b8e6, c015f80, edf24b6, 4f6e837)

- Spec 2.3, plano 2.3, tasks 2.3 (T-036 a T-041) e a decisão D-013 no
  DECISIONS.md, com as AMB-038 a AMB-044.
- O .gitignore agora cobre exemplos/output e resultado.json.

Correções

┌───────┬──────────────────────────────────────────────────────────────────┐
│ Task │ Correção │
├───────┼──────────────────────────────────────────────────────────────────┤
│ │ O limite ampliado em viagem é arredondado, e limite e o piso da │
│ T-036 │ política aceitam no máximo 2 casas. O total volta a ser a soma │
│ │ exata dos itens. │
├───────┼──────────────────────────────────────────────────────────────────┤
│ │ Faixas de valor e data na seção 4.1.3. Os estouros do revisor │
│ T-037 │ (7e28, 5e28 e 9999-12-31) agora dão código 1, sem stack trace. │
│ │ Uma falha inesperada também sai com código 1. │
├───────┼──────────────────────────────────────────────────────────────────┤
│ T-038 │ Chave de política que padroniza para vazio é rejeitada, e as │
│ │ chaves repetidas ganharam teste. │
├───────┼──────────────────────────────────────────────────────────────────┤
│ T-039 │ Item ignorado não entra na detecção de duplicata. │
├───────┼──────────────────────────────────────────────────────────────────┤
│ T-040 │ periodo.competencia exige AAAA-MM. A cotação sem prazo de │
│ │ antiguidade ficou documentada e com teste. │
├───────┼──────────────────────────────────────────────────────────────────┤
│ T-041 │ SAIDA_IGUAL_A_ENTRADA, os rótulos Política inválida: e Câmbio │
│ │ inválido:, e --opcao=valor com código 2. │
└───────┴──────────────────────────────────────────────────────────────────┘

Também marquei a cobertura e os critérios da seção 9 da spec (com o nome do
teste). Corrigi os nomes de teste inexistentes que o tasks.md citava.

Escolhas minhas que o revisor listou como "A revisar" (nenhum RH nem você
definiu):

- Os tetos: valores até 10¹², percentual até 1000, taxa até 1.000.000 e datas
  de 1900 a 2100.
- Os nomes SAIDA_IGUAL_A_ENTRADA e os rótulos de erro.
- A seção 10 da spec ganhou duas perguntas ao RH (prazo da cotação e os
  tetos).

Pendências que são suas

- O "Status: rascunho" do cabeçalho da spec e as AMBs antigas ainda marcadas
  "A revisar" (026, 027, 029, 031, 032, 033, 034). Não mexi, porque isso é
  decisão sua.
- O docs/RELATORIO.md foi commitado antes das T-036 a T-041. Os números dele
  (566 testes, 71 arquivos) estão defasados, e a D-013 não aparece nele. Posso
  atualizar.
- Sobrou o arquivo c:\tmp_lp.bak, criado por um agente fora do repositório. A
  remoção foi bloqueada pelo ambiente, então apague à mão.
- Um worktree de agente da T-039 está travado em .claude/worktrees/. É só
  limpeza, e o commit dela já foi integrado.
- O docs/sessions/11-implementando-envelop.md segue sem commit, como você faz.

Quer que eu atualize o relatório com a rodada da D-013?

> <ide_opened_file>The user opened the file
> c:\estudo\IA\sdd-desafio\specs\001-motor-reembolso\spec.md in the IDE. This
> may or may not be related to the current task.</ide_opened_file>

> atualize o relatório com a rodada da D-013

Ran 5 shell commands (ctrl+o to expand)

● Estou fechando a atualização do relatório com a rodada da D-013, e já commitei
em 8f80d98.

- Contadores: passaram para 13 decisões (D-001 a D-013), 44 AMBs, spec 2.3,
  tasks T-021 a T-041 e 644 testes. O diff de absorção ficou em 80 arquivos,
  +6.651/−612.
- Parágrafo novo na Diligência: conta a revisão adversarial feita depois do
  "pronto". Cita os três bugs que a suíte verde não pegava, o arredondamento
  do limite, o estouro numérico e a categoria vazia, e a correção na ordem do
  projeto (D-013 e spec 2.3 antes das T-036 a T-041). Registra também o limite
  honesto: o revisor foi outro agente de IA, e os tetos e os nomes dos
  códigos de erro são escolhas do Claude que você aprovou em bloco, ainda "A
  revisar" nas AMB-037, 039 e 044.
- Fora do commit: docs/sessions/11-implementando-envelop.md e .claude/, como
  você faz com as sessões.

Pendências suas, sem mudança: o "Status: rascunho" da spec e as AMBs antigas
marcadas "A revisar". Também ficou o c:\tmp_lp.bak, criado por um agente fora
do repositório, que a checagem de segurança não deixou apagar.

● Agent "T-039 ignorado fora da duplicata" finished · 48m 52s

● O agente da T-039 terminou de vez, então o worktree dele deve estar
destravado. Faço a limpeza final.

Ran 1 shell command (ctrl+o to expand)

● Limpei o último worktree, o da T-039, que estava travado, e apaguei a branch
temporária dele. Agora só resta o repositório principal. O main está em
8f80d98, e fora dos commits ficam apenas o .claude/ e o
docs/sessions/11-implementando-envelop.md, que você exporta e commita por
conta própria.

As pendências que dependem de você continuam as mesmas:

- O "Status: rascunho" da spec e as AMBs antigas marcadas "A revisar".
- O arquivo c:\tmp_lp.bak, que um agente criou fora do repositório e a
  checagem de segurança não deixou apagar.

> marque o status da spec como aprovada e remova o .bak

Listed 1 directory, ran 1 shell command · 1 failed (ctrl+o to expand)

● O arquivo c:\tmp_lp.bak já não existe, então não há o que remover. Resta
marcar o status da spec.

Ran 1 shell command (ctrl+o to expand)
● Marquei a spec 2.3 como aprovada no cabeçalho e commitei em 283fe8c.

O c:\tmp_lp.bak já não existe, nem por esse caminho nem como outro .bak na
raiz do C:\, então não havia nada para remover. Talvez o agente tenha apagado
depois.

As AMBs antigas marcadas "A revisar" (026, 027, 029, 031, 032, 033, 034)
continuam como estavam. Só mudei o status do cabeçalho, como você pediu.

> as AMB foram revisadas

Searched for 1 pattern, ran 4 shell commands (ctrl+o to expand)

● Terminei: registrei a revisão das AMBs e commitei em 775fa6b.

- Spec: as 9 AMBs que estavam "Decidida (…, A revisar)" agora dizem "revisada
  em 2026-12-22", e a AMB-026 (que estava só "A revisar") passou a "Decidida".
  A legenda da seção 6 registra que o autor revisou todas as propostas
  pendentes. Não sobrou nenhum "A revisar" como status.
- DECISIONS.md: os dois "pontos ainda a revisar", da D-013 (faixas e códigos
  de erro) e o do sinal de menos, passaram a "revisado e confirmado pelo autor
  em 2026-12-22".
- Relatório: a frase da Diligência que dizia que os tetos seguiam "A revisar"
  agora diz que você os revisou e confirmou.

A revisão que registrei é a que você acabou de me informar. Não reabri o
conteúdo de nenhuma AMB. Os arquivos continuam como estavam, e só os
marcadores de status mudaram.

Não restou pendência minha. Fora dos commits ficam só o .claude/ e o
docs/sessions/11-implementando-envelop.md, que você exporta por conta própria.
