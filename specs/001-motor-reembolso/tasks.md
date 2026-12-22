# Tasks — Motor de Cálculo de Reembolso

**Versão:** 2.3 · **Baseado na spec:** 2.3 e no plano 2.3

> Cada task vira **um commit**, com o código e os testes dela. Uma task só está concluída quando
> os testes do **Aceite** passam e a suíte inteira continua passando.

**Justificativas:** toda task que decide um `motivo` obtém o texto de `ModelosJustificativa`
(T-002, spec 4.3); nenhuma task escreve frase própria.

**Formato do commit:** `feat(T-003): <descrição>` · `test(T-018): <descrição>` ·
`docs(T-019): <descrição>` · `fix(T-020): <descrição>`. Marcação e hash neste arquivo: `docs(tasks): conclui T-003`.

---

## Ordem de execução e paralelismo

| Onda | Tasks | Como executar | Só começa quando |
|---|---|---|---|
| 0 | T-001, depois T-002 | **Sequencial** | — |
| 1 | T-003 a T-011 e T-013 | **Paralelo** | T-002 integrada |
| 2 | T-012 e T-014 | **Paralelo** entre si | T-012: T-010 e T-011 · T-014: T-011 e T-013 |
| 3 | T-015 | **Sequencial** (integração) | ondas 1 e 2 integradas |
| 4 | T-016 e T-018 | **Paralelo** entre si | T-015 (T-016 também usa T-004 e T-005) |
| 5 | T-017 e T-019 | **Paralelo** entre si | T-016 integrada |
| 6 | T-020 | **Sequencial** (correção da RN-008 e da RN-006, spec 1.5) | ondas 1 a 5 integradas |
| 7 | T-021 | **Sequencial** (contratos do envelope, spec 2.0) | onda 6 integrada |
| 8 | T-022, T-023, T-024, T-027 e T-029 | **Paralelo** | T-021 integrada |
| 9 | T-025 e T-026 | **Paralelo** entre si | T-025: T-024 · T-026: T-022 |
| 10 | T-028 | **Sequencial** (integração no `Motor`) | ondas 8 e 9 integradas |
| 11 | T-030 | **Sequencial** | T-023, T-028 e T-029 |
| 12 | T-031 e T-032 | **Paralelo** entre si | T-030 |
| 13 | T-033 | **Sequencial** (texto do limite em viagem, spec 2.2) | onda 12 integrada |
| 14 | T-034 | **Sequencial** (duas casas decimais; mesmos arquivos da T-033) | T-033 |
| 15 | T-035 | **Sequencial** (fim da política v3; toca testes, exemplos, README e `CLAUDE.md`) | T-034 |
| 16 | T-036 e T-039 | **Paralelo** entre si (T-036: `AplicadorLimites` e `LeitorPolitica`; T-039: `ResolvedorDuplicatas`) | T-035 |
| 17 | T-037 | **Sequencial** (faixas e falha inesperada: `LeitorJson`, os três leitores e `ComandoCalcular`) | T-036 |
| 18 | T-038, T-040 e T-041 | **Paralelo** (T-038: `LeitorPolitica`; T-040: `LeitorSolicitacao`; T-041: `ComandoCalcular`) | T-037 |

```
T-001 → T-002 ─┬─ T-003
               ├─ T-004 ───────────────────────┐
               ├─ T-005 ───────────────────────┤
               ├─ T-006 · T-007 · T-008 · T-009 ┐
               ├─ T-010 ─┬─ T-012 ─────────────┼→ T-015 ─┬─ T-016 ─┬─ T-017
               ├─ T-011 ─┤                     │         │         └─ T-019
               └─ T-013 ─┴─ T-014 ─────────────┘         └─ T-018
```

**Por que algumas não podem ser paralelas**

- **T-001 e T-002** criam os projetos, os tipos e os contratos que todas as outras usam.
- **T-012** precisa saber quais cópias foram descartadas (T-010) e quantas diárias há (T-011).
- **T-014** altera o mesmo componente de limites que a T-013 e usa a contagem da T-011.
- **T-015** junta todas as regras na ordem da seção 8 da spec.
- **T-017** e **T-019** precisam da linha de comando funcionando.
- **T-020** muda de uma vez contratos e código das T-002, T-005, T-010, T-011, T-012, T-014 e T-015
  (`ExtrairDiarias` passa de `int` para `int?` e o `ResolvedorDuplicatas` passa a chamá-lo); não há
  como dividir sem deixar a suíte vermelha.

**Regras para a execução em paralelo**

1. Cada task roda em seu próprio *worktree* e cria arquivos próprios, inclusive o de teste.
2. Task paralela não altera os contratos da T-002. Se precisar, para; o contrato muda em commit
   separado antes de as demais continuarem.
3. Task paralela não edita este arquivo. Quem integra marca `[x]` e o hash.
4. Integração uma a uma, na ordem dos números, rodando `dotnet test` após cada uma.
5. Faltou regra na spec: a task para, a spec é corrigida e o `DECISIONS.md` registra.

---

## Fase 1 — Fundação (onda 0)

- [x] **T-001** — Cria a solução com `Reembolso.Core`, `Reembolso.Cli` e `Reembolso.Tests`
  - **Atende:** base para todas as RN (plano DT-001)
  - **Depende de:** —
  - **Aceite:** `dotnet build` sem avisos; `dotnet test` executa um teste de fumaça; `Core` não
    referencia `Cli`
  - **Commit:** 269eac9

- [x] **T-002** — Define tipos, `enum`s de status e motivo, `Politica.V3`, contrato das regras
  eliminatórias e `ModelosJustificativa` (modelos da spec 4.3, com formatação de dinheiro e datas)
  - **Atende:** spec 4.1, 4.2 e 4.3; RN-003 a RN-011 (contratos); plano seções 3 e 4 e DT-007
  - **Depende de:** T-001
  - **Aceite:** `Politica_V3_TemOsValoresDaPolitica`; `Formato_Dinheiro_IndependeDaCultura`
    (`R$ 1.250,00`, `-R$ 45,00`); `Formato_Data_ddMMaaaa`;
    `Justificativa_ModeloPorMotivo_TextoExatoDaSpec` (todos os modelos e variações da seção 4.3)
  - **Commit:** a0dba1d
  - **Nota:** contrato ampliado em commit separado, antes da onda 1: `CategoriasPolitica.Reconhecer` (texto
    padronizado → `CategoriaPolitica?`), usado por T-008, T-013 e T-014.

## Fase 2 — Regras de negócio

- [x] **T-003** — Arredonda valores e padroniza categorias
  - **Atende:** RN-001, RN-002, AMB-014, AMB-016, AMB-020; plano 4.1 e DT-006
  - **Depende de:** T-002 · **paralela**
  - **Aceite:** `RN001_Arredonda_MetadeParaCima` (33,333 → 33,33; 33,335 → 33,34; 0,005 → 0,01;
    −45,005 → −45,01); `RN002_Categoria_IgnoraCaixaAcentoEspaco`; `RN002_Separadores_ViramUnderscore` (um caso por
    exemplo da RN-002); `RN002_SemSeparador_NaoEDaPolitica`; `RN002_SoSimbolos_FicaVazia`;
    `RN002_ChaveDoFornecedor_PadronizaSemAlterarOTexto`
  - **Commit:** 5e79aba

- [x] **T-006** — Ignora valor zero ou negativo
  - **Atende:** RN-003, AMB-015
  - **Depende de:** T-002 · **paralela**
  - **Aceite:** `RN003_ValorNegativo_Ignorado`; `RN003_ValorZero_Ignorado`
  - **Commit:** e92d9eb

- [x] **T-007** — Recusa despesa fora do período
  - **Atende:** RN-004, AMB-013, AMB-021
  - **Depende de:** T-002 · **paralela**
  - **Aceite:** `RN004_DatasLimite_Aceitas`; `RN004_ForaDoPeriodo_Recusada`;
    `RN004_Hospedagem_ValeACheckIn` (check-in em 30/07 passa; antes de `inicio` recusa)
  - **Commit:** 561c00e

- [x] **T-008** — Recusa categoria fora da política
  - **Atende:** RN-005
  - **Depende de:** T-002 · **paralela**
  - **Aceite:** `RN005_Coworking_Recusado`; `RN005_CategoriasDaPolitica_Passam`
  - **Commit:** 4867656

- [x] **T-009** — Exige nota fiscal acima de R$ 100,00
  - **Atende:** RN-007, AMB-004, AMB-005
  - **Depende de:** T-002 · **paralela**
  - **Aceite:** `RN007_SemNota_100_00_NaoExige`; `RN007_SemNota_100_01_Recusa`;
    `RN007_EmViagem_NaoMudaOPiso`
  - **Commit:** ebb41e8

- [x] **T-010** — Resolve duplicatas e indica a despesa mantida
  - **Atende:** RN-006, AMB-011, AMB-012
  - **Depende de:** T-002 · **paralela**
  - **Aceite:** `RN006_Copia_RecusadaCitandoAMantida`; `RN006_MantemAPrimeiraComNota`;
    `RN006_DescricaoDiferente_ContinuaDuplicata`;
    `RN006_CategoriaEFornecedor_ComparadosPadronizados` (`ALIMENTACAO` × `alimentacao`;
    `Bistro Central` × `bistro-central`); `RN006_TresCopias_MantemUma`
  - **Commit:** 383c17a

- [x] **T-011** — Extrai a quantidade de diárias da descrição
  - **Atende:** RN-008, AMB-010, AMB-019, AMB-022; plano 4.1 e DT-006
  - **Depende de:** T-002 · **paralela**
  - **Aceite:** `RN008_LeDiariasNoitesEPernoites`; `RN008_EspacoOpcional`;
    `RN008_PrimeiraOcorrenciaValida`; `RN008_SemPadraoOuZero_Vale1`;
    `RN008_DecimalNumeroColadoOuPalavraMaior_Vale1`; `RN008_AcimaDosDiasDoPeriodo_Vale1`;
    todos os exemplos da tabela da RN-008 como `[Theory]`
  - **Nota:** `0 noites e 2 diarias` vale 1 (vale a primeira ocorrência, e zero vira 1). A T-012 acrescenta o
    método de dias de viagem à mesma classe `CalendarioViagem` (parcial).
  - **Commit:** a558b06

- [x] **T-012** — Apura os dias de viagem
  - **Atende:** RN-009, AMB-006, AMB-007, AMB-009, AMB-018
  - **Depende de:** T-010, T-011 · **paralela com T-014**
  - **Aceite:** `RN009_DoCheckInAoCheckOut`; `RN009_HotelSemNota_ComprovaViagem`;
    `RN009_HotelForaDoPeriodo_NaoComprova`; `RN009_HotelDuplicado_SoOMantidoComprova`
  - **Commit:** 295c666

- [x] **T-013** — Aplica o limite diário de alimentação e transporte, com ampliação em viagem
  - **Atende:** RN-010, AMB-001, AMB-002, AMB-003, AMB-008, AMB-017
  - **Depende de:** T-002 · **paralela** (recebe os dias de viagem prontos)
  - **Aceite:** `RN010_ValorNoLimite_Aprovado`; `RN010_VariosNoDia_ConsomeNaOrdem`;
    `RN010_LimiteEsgotado_Recusa`; `RN010_EmViagem_Amplia50`; `RN010_Sabado_MesmoLimite`
  - **Commit:** 6bea380

- [x] **T-014** — Aplica o limite de hospedagem por diária
  - **Atende:** RN-011, AMB-003, AMB-008, AMB-010, AMB-021
  - **Depende de:** T-011, T-013 · **paralela com T-012**
  - **Aceite:** `RN011_LimitePorDiaria`; `RN011_ViagemNaoAmplia`;
    `RN011_HospedagensNaoDividemLimite`; `RN011_LimiteAplicado_E250VezesDiarias`;
    `RN011_CheckInNoFimDoPeriodo_PagaDiariasInteiras`
  - **Commit:** 96a92ec

## Fase 3 — Integração e casos de borda

- [x] **T-015** — Motor: orquestra as regras na ordem da spec e calcula o resumo
  - **Atende:** spec seções 4.2 e 8; RN-001 a RN-011
  - **Depende de:** T-003, T-006 a T-014 · **sequencial**
  - **Aceite:** `Motor_PrimeiraRegraQueRecusaDefineOMotivo`; `Motor_ResumoSomaSemDiferenca`;
    `Motor_ItensNaOrdemDaEntrada`
  - **Commit:** 7bf7ed5

- [x] **T-018** — Testa os casos de borda que envolvem mais de uma regra
  - **Atende:** spec seção 7; RN-001 a RN-012
  - **Depende de:** T-015 · **paralela com T-016**
  - **Aceite:** `RN001_RN007_100_004_ViraCemENaoExige`; `RN010_ItemRecusado_NaoConsomeLimite`;
    `RN009_RN010_DiaDoCheckOut_Ampliado`; `RN007_RN009_HotelSemNota_AmpliaAlimentacao`;
    `RN008_RN011_DiariasAbsurdas_PagaUmaDiaria`; `Motor_ListaVazia_TotaisZero`;
    `RN001_RN003_0_004_ViraZeroEIgnorado`; `RN002_RN005_CategoriaVazia_Recusa`;
    `RN002_RN005_CategoriaSemSeparador_Recusa`; `RN002_RN006_DuplicataComGrafiaDiferente`;
    `RN006_TresCopias_UmaPagaDuasCitamAMesma`;
    `RN004_RN011_HospedagemTerminaAposPeriodo_PagaInteira`;
    `RN008_EscritasVariadasDeDiarias_2_3_1_1`
  - **Commit:** 661e9b0

## Fase 4 — Entrada, saída e CLI

- [x] **T-004** — Lê e valida a solicitação
  - **Atende:** RN-012, spec 4.1
  - **Depende de:** T-002 · **paralela**
  - **Aceite:** `RN012_CampoAusente_CitaOCampo`; `RN012_TipoOuDataInvalidos_Rejeita`;
    `RN012_InicioDepoisDoFim_Rejeita`; `RN012_IdVazio_Rejeita`; `RN012_IdRepetido_Rejeita`;
    `RN012_FornecedorVazio_Aceita`; `RN012_ListaVazia_Aceita`
  - **Nota:** `periodo.competencia` é aceito como qualquer texto (a spec a chama de informativa); `id` repetido
    é comparado de forma exata (`D-1` ≠ `d-1`); a spec não diz mais que isso. Revisar com a T-016/T-017 se preciso.
  - **Commit:** 2fa30db

- [x] **T-005** — Escreve o resultado em JSON
  - **Atende:** spec 4.2; plano DT-004
  - **Depende de:** T-002 · **paralela**
  - **Aceite:** `Saida_TemTodosOsCamposDaSpec`; `Saida_StatusEMotivo_ComoNaSpec`;
    `Saida_AcentosLegiveis`
  - **Nota:** valores saem com 1 a 2 casas (`60.0`, `110.5`), como no exemplo da spec 4.2; a T-017 deve comparar
    números, não texto.
  - **Commit:** 37483b8

- [x] **T-016** — Comando `calcular`, códigos de saída e gravação segura
  - **Atende:** spec seção 4; RN-012; plano DT-005
  - **Depende de:** T-004, T-005, T-015 · **paralela com T-018**
  - **Aceite:** `Cli_EntradaValida_GravaECodigo0`; `RN012_EntradaInvalida_NaoGravaECodigo1`;
    `Cli_UsoIncorreto_Codigo2`
  - **Nota:** falha ao gravar o resultado (pasta inexistente, destino impedido) também sai com código 1; opção
    repetida ou valor começando por `--` é uso incorreto (código 2). A spec e o DT-005 não dizem isso; registrar no
    README.
  - **Commit:** 4811531

- [x] **T-017** — Teste de ponta a ponta com o arquivo de exemplo
  - **Atende:** spec seção 9
  - **Depende de:** T-016 · **paralela com T-019**
  - **Aceite:** `Exemplo_ItensETotais_ConformeSecao9` (14 itens, reembolsável R$ 815,43, com `em_viagem` e
    `limite_aplicado` de cada item); `Exemplo_Justificativas_D001eD002_TextoDaSpec` (seção 4.2);
    `Exemplo_DuasExecucoes_MesmaSaida`. Esperados copiados da spec, nunca da saída do sistema.
  - **Commit:** 523fea6

- [x] **T-019** — README (como rodar e testar) e `CLAUDE.md` apontando para o `plan.md`
  - **Atende:** entregáveis do desafio; spec seção 9
  - **Depende de:** T-016 · **paralela com T-017**
  - **Aceite:** seguir o README num clone limpo gera o resultado do exemplo; `CLAUDE.md` sem
    campos `<...>`
  - **Commit:** 794537c

---

## Fase 5 — Correções

- [x] **T-020** — Fix RN-008 e RN-006: `noite` volta a ser lida, vale a maior ocorrência válida, diárias
  inválidas recusam a hospedagem e a mantida de uma hospedagem duplicada é a de diárias válidas, com a nota
  da outra
  - **Atende:** RN-006, RN-007, RN-008, RN-009; spec 4.2, 4.3 e 8; AMB-019, AMB-022, AMB-023, AMB-024; D-004,
    D-005; plano 4.1, DT-008 e DT-009
  - **Depende de:** T-010, T-011, T-012, T-014, T-015, T-018 · **sequencial**
  - **Altera:** `CalendarioViagem.ExtrairDiarias` (expressão e algoritmo do plano 4.1: todas as ocorrências,
    descarta as fora de 1 a dias do período, vale a maior; devolve `int?`, `null` = inválida) e
    `ApurarDiasDeViagem` (não conta hospedagem inválida); `ResolvedorDuplicatas` (T-010: recebe o
    período, escolhe a mantida da hospedagem pelas diárias e informa as que herdam nota) e `RegraNotaFiscal`
    (T-009: considera nota herdada); nova `RegraDiariasValidas` na posição 6 do `Motor` (depois da nota,
    antes do limite); `Motivo.DiariasInvalidas` e o método do modelo em `ModelosJustificativa` (T-002);
    mapeamento `DIARIAS_INVALIDAS` no `EscritorResultado` (T-005); testes das T-010, T-011, T-012, T-014 e
    T-018 que dependem da regra antiga (primeira ocorrência, zero ou absurdo valendo 1).
  - **Aceite:** `RN008_Noites_SaoLidas` (`Airbnb 3 noites` → 3); `RN008_Diariamente_ELida` (`2 diariamente` → 2);
    `RN008_VariasOcorrencias_ValeAMaior` (`2 pernoites e 3 diarias` → 3; `2 noites e 3 diarias` → 3;
    `5 noites (2 diarias)` → 5); `RN008_ZeroNegativoOuAbsurdo_SaoDescartados` (`0 diarias e 2 pernoites` → 2;
    `Hotel -2 diarias e 3 pernoites` → 3; `99999999 diarias e 2 pernoites` → 2);
    `RN008_SemOcorrencia_Vale1` (`Hotel`, `Hotel centro`, `Apto2 diarias`, `Duas diarias`, `1,5 diarias`,
    `2 diariasx` → 1); `RN008_SinalDeMenos_SoColadoAoNumero` (`Hotel -2 diarias` inválida; `Hotel-2 diarias` e
    `Hotel Rio - 2 diarias` → 2); `RN008_NenhumaOcorrenciaValida_Invalida` (`0 diarias`, `99999999 diarias`,
    `-99999999999999999999 diarias`, `0 diarias e 99999999 pernoites`); as 27 linhas da tabela da RN-008
    como `[Theory]`; `RN008_RegraDiariasValidas_RecusaComOModelo` (texto exato da 4.3 e `limite_aplicado`
    nulo); `Justificativa_ModeloPorMotivo_TextoExatoDaSpec` (linha `DIARIAS_INVALIDAS`); `RN009_DiariasInvalidas_NaoComprovaViagem`;
    `Motor_DiariasInvalidas_VemDepoisDaNotaEAntesDoLimite` (sem nota e `0 diarias` → `SEM_NOTA_FISCAL`; com
    nota → `DIARIAS_INVALIDAS`); `Saida_StatusEMotivo_ComoNaSpec` (linha `DiariasInvalidas`);
    `RN006_Hospedagem_MantidaTemDiariasValidas_ERecebeANota` (`d-a` com nota e `0 diarias`, `d-b` sem nota e
    `2 pernoites`: `d-b` mantida e paga, `d-a` `DUPLICATA` citando `d-b`);
    `RN006_Hospedagem_ComNotaEDiariasValidas_Mantem` (a primeira válida com nota vence);
    `RN006_Hospedagem_NenhumaValida_VigoraARegraGeral`; `RN007_HospedagemDuplicada_NotaDeQualquerCopia`;
    `RN009_HospedagemDuplicada_ViagemComAsDiariasDaMantida`. Casos de borda da T-018 ajustados:
    `RN008_EscritasVariadasDeDiarias_2_3_1_2_4` (era `..._2_3_1_1`), `RN008_RN009_DiariasAbsurdas_Recusa` (era
    `RN008_RN011_DiariasAbsurdas_PagaUmaDiaria`), e novos `RN008_RN011_SemQuantidade_PagaUmaDiaria`,
    `RN008_RN009_DiariasZeroOuNegativas_RecusaENaoComprova`, `RN007_RN008_SemNotaEDiariasZero_RecusaPorNota`,
    `RN008_ZeroAoLadoDeValida_Paga`, `RN008_VariasQuantidades_ValeAMaior`,
    `RN008_AbsurdoAoLadoDeValida_Paga` e `RN006_RN007_CopiaComNotaEDiariasInvalidas_MesclaNaValida`.
    `Exemplo_ItensETotais_ConformeSecao9` segue verde sem mudar.
  - **Nota:** `exemplos/despesas-exemplo.json` não muda (é do enunciado). `d-013` ("Airbnb 3 noites", 22/07)
    vale 3 diárias, como já valia na spec 1.3, e continua recusado por falta de nota e `em_viagem` (22 a
    25/07); nenhuma outra despesa cai nessas datas, então a seção 9 não muda. O código atual segue a spec 1.3
    até esta task. O critério do sinal de menos (AMB-023) está decidido: `-` colado ao número é negativo.
  - **Commit:** e0f3523

---

## Fase 6 — Envelope (Dia 2: política por centro de custo, moeda e câmbio)

A spec 2.0 (D-006, D-007, D-008) muda a política de código para arquivo, converte moedas e não implementa o item C. As tasks T-021 a T-032 continuam a numeração. Os fixtures `Envelope-02/` e o arquivo de exemplo da política (hoje
`exemplos/politica-padrao.json`, renomeado na T-035) são dados de teste; os esperados vêm das tabelas 9.1 a 9.4 da spec, nunca de uma execução do sistema.

- [x] **T-021** — Contratos do envelope: tipos, motivos, modelos de justificativa e migração mecânica dos testes
  - **Atende:** spec 4.1 a 4.3; RN-013 a RN-015 (contratos); plano seções 3 e 4, DT-010 a DT-012
  - **Depende de:** T-020 · **sequencial** (os contratos mudam em commit próprio antes das demais)
  - **Altera:** `Despesa.Moeda` (`BRL` se ausente); `DespesaNormalizada` (`ValorOriginal`, `ValorArredondado?`, `Taxa`,
    `DataTaxa`); `Politica`, `LimiteCategoria`, `Periodicidade`, `PoliticaAplicada`, `TabelaCambio` (só os tipos);
    `ResultadoItem` e `Resultado` (campos novos); `Motivo.MoedaSemTaxa` e `Motivo.LancamentoForaDaPoliticaVigente`;
    `ModelosJustificativa` (`{limite_diaria}`, `{piso}`, `{percentual}`, `representação`, modelos novos); remove
    `enum CategoriaPolitica` e `Politica.V3`; os testes passam a usar `PoliticasDeTeste.V3` (mesmos números do
    enunciado), de modo que a suíte continua verde e o `Exemplo_ItensETotais_ConformeSecao9` não muda.
  - **Aceite:** `Justificativa_ModeloPorMotivo_TextoExatoDaSpec` com os 4 modelos novos ou alterados
    (`MOEDA_SEM_TAXA`, `LANCAMENTO_FORA_DA_POLITICA_VIGENTE`, limite zero, hospedagem com `{limite_diaria}`) e o
    `{percentual}` de `limite_txt`; `dotnet test` verde.
  - **Commit:** d18cec4

- [x] **T-022** — Resolve a política aplicada (centro de custo ou padrão)
  - **Atende:** RN-013; AMB-025
  - **Depende de:** T-021 · **paralela**
  - **Aceite:** `RN013_CentroComEntrada_UsaOCentroDeCusto` (`CC-COMERCIAL`: alimentação 90 e representação 300);
    `RN013_CentroSemEntrada_UsaOPadrao` (`CC-SUPORTE-N2`, sem `representacao`); `RN013_CategoriaOmitida_CaiNoPadrao`
    (`CC-ADM`, hospedagem 250, `origem` `padrao`); `RN013_CategoriaDeNenhum_NaoEDaPolitica`;
    `RN013_CentroDeCusto_ComparaPadronizado` (`cc-comercial`); `RN013_Origem_PorCategoriaEGeral`
  - **Commit:** 72eb9ee

- [x] **T-023** — Lê e valida os arquivos de política e de câmbio; cria `exemplos/politica-v3.json`
  - **Atende:** RN-012 (arquivos), spec 4.1.1 e 4.1.2; AMB-031; DT-010
  - **Depende de:** T-021 · **paralela**
  - **Aceite:** `RN012_Politica_LeArquivoV4` (valores de `Envelope-02/politica-v4.json`); `RN012_Politica_LimiteNegativo_Rejeita`;
    `RN012_Politica_PeriodicidadeInvalida_Rejeita`; `RN012_Politica_HospedagemNaoDiaria_Rejeita`;
    `RN012_Politica_MoedaBaseNaoBRL_Rejeita`; `RN012_Politica_CampoAusente_CitaOCampo`; `RN012_Cambio_LeArquivo`;
    `RN012_Cambio_TaxaNaoPositiva_Rejeita`; `RN012_Cambio_DataInvalida_Rejeita`;
    `Politica_V3Arquivo_TemOsNumerosDoEnunciado` (60, 80, 250, nota 100, 50%)
  - **Commit:** f9f06cf

- [x] **T-024** — Converte moeda estrangeira para BRL
  - **Atende:** RN-014, RN-001; AMB-028, AMB-029, AMB-030; plano DT-011
  - **Depende de:** T-021 · **paralela**
  - **Aceite:** `RN014_TaxaDoProprioDia` (22,00 EUR em 14/07 → 130,46, `data_taxa` 14/07);
    `RN014_DiaSemCotacao_UsaAUltimaAnterior` (30,00 EUR em 18/07 → 178,80, 17/07); `RN014_MoedaForaDaTabela_SemTaxa` (GBP);
    `RN014_AntesDaPrimeiraCotacao_SemTaxa` (10,00 USD em 10/07); `RN014_Brl_NaoConverte`; `RN014_MoedaMinuscula_Aceita`;
    `RN001_Conversao_ArredondaUmaVez` (0,01 USD a 5,50 → 0,06); `RN014_CotacaoPorMoeda` (dia com USD e sem EUR usa o EUR anterior)
  - **Commit:** 00c3042

- [x] **T-025** — Recusa moeda sem taxa e despesa anterior à vigência
  - **Atende:** RN-014 (recusa), RN-015, RN-009 (hospedagem sem taxa ou fora da vigência não comprova viagem); AMB-032, AMB-034; DT-011, DT-012
  - **Depende de:** T-024 · **paralela com T-026**
  - **Aceite:** `RN014_RegraMoedaComTaxa_RecusaComOModelo` (texto exato, `valor_solicitado` nulo, `limite_aplicado` nulo);
    `RN015_AnteriorAVigencia_Recusa` (30/06 com vigência 01/07); `RN015_NaDataDeVigencia_Processa` (01/07);
    `RN015_Hospedagem_ForaDaVigencia_NaoComprovaViagem`; `RN009_HospedagemSemTaxa_NaoComprovaViagem`
  - **Commit:** 8d6a509

- [x] **T-026** — Categoria, nota e limites pela política aplicada
  - **Atende:** RN-005, RN-007, RN-010, RN-011; AMB-026, AMB-027, AMB-030
  - **Depende de:** T-022 · **paralela com T-025**
  - **Altera:** `RegraCategoriaDaPolitica` (categoria fora ou com limite zero), `RegraNotaFiscal` (piso da política, valor em BRL),
    `AplicadorLimites` (limite diário e da diária da política; acréscimo em viagem para toda categoria de periodicidade `Dia`, nunca para a `Diaria`; sem 60/80/250 literais)
  - **Aceite:** `RN005_LimiteZero_RecusaComModeloProprio` (hospedagem em `CC-ENG-PLATAFORMA`: `recusado`, nunca `parcial`);
    `RN005_LimiteZero_HospedagemComprovaViagem`; `RN005_CategoriaNovaForaDoCentro_Recusa` (f-003);
    `RN007_PisoDaPolitica_ComparaEmBrl` (40,00 USD sem nota = R$ 220,00 → recusado);
    `RN010_Representacao_EmViagem_Amplia` (R$ 340,00 em dia de viagem → aprovado, `limite_aplicado` R$ 450,00; fora de viagem → R$ 300,00); `RN010_Hospedagem_NuncaAmplia`;
    `RN010_AlimentacaoEmViagem_AmplificaPeloPercentualDoArquivo` (R$ 135,00); `RN010_AcrescimoZero_NaoAmplia`;
    `RN011_LimiteDaDiariaDaPolitica` (R$ 400,00 × 3 = R$ 1.200,00)
  - **Commit:** d2d88ae

- [x] **T-027** — Duplicata considera moeda e valor original
  - **Atende:** RN-006; AMB-030
  - **Depende de:** T-021 · **paralela**
  - **Aceite:** `RN006_MoedasDiferentes_NaoSaoDuplicatas` (10,00 EUR e 10,00 USD); `RN006_MesmaMoedaEValor_Duplicata`;
    `RN006_BrlAusenteEBrlExplicito_SaoIguais`
  - **Commit:** fe9dff8

- [x] **T-028** — `Motor` na ordem da seção 8 da spec 2.0, com política aplicada e totais
  - **Atende:** spec 4.2 (totais, `politica`) e seção 8; RN-013 a RN-015, RN-009
  - **Depende de:** T-022 a T-027 · **sequencial**
  - **Altera:** `Motor` (recebe `Politica` e `TabelaCambio`; resolve a política do centro de custo, converte, 9 regras na ordem da seção 8, `Resumo` ignorando itens sem valor em BRL)
  - **Aceite:** `Motor_Ordem_MoedaSemTaxaAntesDeTudo`; `Motor_Ordem_VigenciaDepoisDoPeriodo`;
    `Motor_Totais_ItemSemTaxaFicaFora`; `Motor_PoliticaAplicada_VaiNoResultado`; `Exemplo_ItensETotais_ConformeSecao9` continua verde
  - **Commit:** 64bcc08

- [x] **T-029** — Leitura de `moeda` e saída com campos de moeda e bloco `politica`
  - **Atende:** spec 4.1, 4.2; RN-012 (`moeda`), AMB-033
  - **Depende de:** T-021 · **paralela**
  - **Aceite:** `RN012_Moeda_AusenteENulaValemBrl`; `RN012_Moeda_VaziaOuInvalida_Rejeita` (`""`, `"EURO"`);
    `Saida_TemMoedaValorOriginalTaxaEDataTaxa`; `Saida_ValorSolicitadoNulo_EmMoedaSemTaxa`;
    `Saida_BlocoPolitica_VersaoVigenciaOrigemELimites`; `Saida_Motivos_NovosComoNaSpec`
  - **Commit:** e24b8ee

- [x] **T-030** — Comando `calcular` com `--politica` e `--cambio` obrigatórios
  - **Atende:** spec seção 4; RN-012; AMB-031; plano DT-005, DT-010
  - **Depende de:** T-023, T-028, T-029 · **sequencial**
  - **Aceite:** `Cli_SemPolitica_Codigo2_PoliticaNaoInformada`; `Cli_SemCambio_Codigo2_CambioNaoInformado`;
    `Cli_PoliticaInvalida_Codigo1_NaoGrava`; `Cli_CambioInvalido_Codigo1_NaoGrava`; `Cli_EntradaValida_GravaECodigo0` com os quatro argumentos
  - **Commit:** af40e46

- [x] **T-031** — Testes de aceitação do envelope e do exemplo com as duas políticas
  - **Atende:** spec 7 (casos novos) e 9 (tabelas 9.1 a 9.4); todas as RN da fase
  - **Depende de:** T-030 · **paralela com T-032**
  - **Aceite:** `Exemplo_ItensETotais_ConformeSecao9` com `exemplos/politica-v3.json` (815,43); `Exemplo_PoliticaV4_ConformeTabela92`
    (351,43); `Envelope_Rafael_ConformeTabela93` (1.948,26; solicitado 2.457,52); `Envelope_Dani_ConformeTabela94` (373,76);
    um teste por linha nova da seção 7; `Envelope_DuasExecucoes_MesmaSaida`. Esperados copiados da spec.
  - **Commit:** 92b58b9

- [x] **T-032** — README e `CLAUDE.md` para a política em arquivo
  - **Atende:** entregáveis do desafio; D-006
  - **Depende de:** T-030 · **paralela com T-031**
  - **Aceite:** o README traz o comando novo, os códigos de saída e os formatos de política e de câmbio; `CLAUDE.md`
    com o comando atual, sem `Politica.V3`, e a seção "Fora de escopo" igual à seção 3 da spec; o README roda o exemplo

---
  - **Commit:** 0937547

---

## Fase 7 — Refinamentos da spec 2.2 (D-010, D-011, D-012)

A spec 2.2 muda três pontos que o envelope deixou em aberto: o texto do acréscimo zero (D-010), as duas casas
decimais e a ordem de leitura (D-011) e o fim da "política v3" (D-012). As três tasks são **sequenciais**: mexem
nos mesmos arquivos (`ModelosJustificativa`, leitores, escritor, testes), e a T-035 renomeia fixtures que as duas
anteriores usam.

- [x] **T-033** — Acréscimo de viagem zero omite o trecho da justificativa
  - **Atende:** spec 4.3 (`{limite_txt}`), RN-010; AMB-036; D-010; plano DT-015
  - **Depende de:** T-032 · **sequencial**
  - **Altera:** `ModelosJustificativa` (`{limite_txt}`: o trecho "ampliado em ..." só aparece em viagem **e** com
    acréscimo maior que zero); nenhuma regra nem o `Motor`: o limite, o `em_viagem` e o `limite_aplicado` não mudam.
  - **Aceite:** `RN010_AcrescimoZero_OmiteOTrecho_EmDiaDeViagem` (acréscimo 0, alimentação R$ 50,00 em viagem:
    `aprovado`, justificativa `Limite diário de alimentação é R$ 60,00; valor dentro do limite.`);
    `RN010_AcrescimoZero_OmiteOTrecho_EmLimiteExcedido` (texto exato do modelo, sem "ampliado");
    `RN010_AcrescimoZero_MantemEmViagemELimiteAplicado` (`em_viagem` verdadeiro, `limite_aplicado` R$ 60,00);
    `RN010_AcrescimoPositivo_MantemOTrecho` (50% continua `(ampliado em 50% por viagem)`);
    `RN010_AcrescimoZero_NaoAmplia` (T-026) e `Justificativa_ModeloPorMotivo_TextoExatoDaSpec` continuam verdes;
    `dotnet test` verde.
  - **Commit:** 937a6d3

- [x] **T-034** — Percentual e taxa com no máximo duas casas decimais
  - **Atende:** RN-001, RN-012, RN-014, spec 4.1.1, 4.1.2, 4.2, 4.3 e seção 4 (ordem de leitura); AMB-035, AMB-037;
    D-011; plano DT-013, DT-014
  - **Depende de:** T-033 · **sequencial**
  - **Altera:** `LeitorPolitica` (`acrescimo_em_viagem_percentual`) e `LeitorCambio` (cada taxa) rejeitam, citando o
    campo, valor com mais de duas casas (zeros à direita não contam); o escritor emite `taxa_cambio` com duas casas
    (`5.9` → `5.90`); `Formato.Percentual` (usado por `ModelosJustificativa`) escreve até duas casas, vírgula e sem
    zeros à direita; `ComandoCalcular` só ganha o teste da ordem de leitura (já é política, câmbio, solicitação).
  - **Aceite:** `RN012_Politica_PercentualComTresCasas_RejeitaCitandoOCampo` (12.345);
    `RN012_Politica_PercentualComDuasCasas_Aceita` (12.5 e 12.25; `12.50` também);
    `RN012_Cambio_TaxaComTresCasas_RejeitaCitandoOCampo` (5.931); `RN012_Cambio_TaxaComZerosADireita_Aceita` (5.930);
    `Saida_TaxaCambio_ComDuasCasas` (5.9 → `5.90`; 5.93 → `5.93`; nulo em BRL);
    `Justificativa_Percentual_AteDuasCasasSemZerosADireita` (`50%`, `12,5%`, `12,25%`);
    `Cli_PoliticaESolicitacaoInvalidas_InformaSoOErroDaPolitica`; `Cli_PoliticaECambioInvalidos_InformaSoOErroDaPolitica`;
    `Exemplo_ItensETotais_ConformeSecao9` e as tabelas 9.2 a 9.4 continuam verdes (os fixtures já têm duas casas);
    `dotnet test` verde.
  - **Commit:** a84a192

- [x] **T-035** — Remove a "política v3": `politica-padrao.json` e nomes sem v3
  - **Atende:** spec seção 4, 4.1.1, 4.2 (exemplo), 9 e 9.1; AMB-031 (nota); D-012; plano DT-016
  - **Depende de:** T-034 · **sequencial**
  - **Altera:** renomeia `exemplos/politica-v3.json` para `exemplos/politica-padrao.json` (mesmo conteúdo, `versao`
    `v4`, `vigencia` igual); `PoliticasDeTeste.V3` e `V3Arquivo` viram `SoPadrao` e `SoPadraoArquivo` (nomes e testes
    como `Politica_V3Arquivo_TemOsNumerosDoEnunciado` → `Politica_SoPadraoArquivo_TemOsNumerosDoEnunciado`); README
    e `CLAUDE.md` (comando, descrição do arquivo, `Politica.V3` e "política v3" como política própria); mensagens e
    comentários de teste com "v3". Sem mudança de comportamento.
  - **Aceite:** `dotnet test` verde e `dotnet format --verify-no-changes` sem diferenças; `Exemplo_ItensETotais_ConformeSecao9`
    com `exemplos/politica-padrao.json` dá R$ 815,43; o comando do README, rodado com o novo arquivo, produz o
    resultado da tabela 9.1; `grep -ri "politica-v3\|politica_v3\|PoliticasDeTeste.V3\|Politica.V3"` não acha nada
    fora de `DECISIONS.md`, `docs/sessions/`, `Envelope-02/00-ENVELOPE-LACRADO.md` e `DESAFIO.md`, do histórico das tasks
    concluídas em `tasks.md` e da DT-016 do plano (as menções ao requisito original do RH nas AMBs ficam, entre aspas).
  - **Commit:** 79345f3

---

## Fase 8 — Lacunas da revisão adversarial da spec 2.3 (D-013)

A spec 2.3 (D-013, AMB-038 a AMB-044) corrige sete lacunas achadas depois das T-001 a T-035. Cada task é pequena e
**não muda** as tabelas 9.1 a 9.4: os fixtures do envelope têm no máximo duas casas, valores e datas dentro das
faixas e `competencia` no formato. O paralelismo está na tabela da seção "Ordem de execução": T-036 e T-039 não
mexem nos mesmos arquivos; T-037 vem depois da T-036 (`LeitorPolitica`); T-038, T-040 e T-041 só dependem da T-037.

- [x] **T-036** — Limite ampliado em viagem arredondado; `limite` e piso com no máximo duas casas
  - **Atende:** RN-001, RN-010, RN-012, spec 4.1.1, 4.2 e seção 9 (soma exata); AMB-038; D-013; plano DT-017
  - **Depende de:** T-035 · **paralela com T-039**
  - **Altera:** `AplicadorLimites` (o limite diário ampliado passa por `Math.Round(v, 2, AwayFromZero)` antes de
    consumir, de ir a `LimiteAplicado` e à justificativa); `LeitorPolitica` (`limite` de `padrao` e de `centros_custo` e
    `nota_fiscal_obrigatoria_acima_de` rejeitam mais de duas casas, citando o campo).
  - **Aceite:** `RN010_LimiteAmpliado_ArredondaPelaRN001` (limite 30,01, 50%, alimentação R$ 50,00 em dia de viagem:
    `parcial`, R$ 45,02, `limite_aplicado` R$ 45,02, justificativa `Limite diário de alimentação é R$ 45,02 (ampliado em 50% por viagem); excedente de R$ 4,98 cortado.`);
    `RN010_PercentualComDuasCasas_LimiteArredondado` (60,00 e 33,33% → R$ 80,00; R$ 85,00 → `parcial`, R$ 80,00);
    `RN010_LimiteAmpliadoFracionario_TotalEASomaExataDosItens` (`resumo.total_reembolsavel` igual à soma dos
    `valor_reembolsavel`, com dois itens no mesmo dia); `RN001_LimiteAmpliado_MeioCentavoSobe` (45,015 → 45,02);
    `RN012_Politica_LimiteComTresCasas_RejeitaCitandoOCampo` (`padrao.alimentacao.limite` 60.001 e o mesmo dentro de
    um centro de custo); `RN012_Politica_LimiteComZerosADireita_Aceita` (60.000);
    `RN012_Politica_PisoComTresCasas_RejeitaCitandoOCampo` (100.005); as tabelas 9.1 a 9.4 continuam verdes;
    `dotnet test` verde e `dotnet format --verify-no-changes` sem diferenças.
  - **Commit:** f792869

- [x] **T-037** — Faixas de valor e data e falha inesperada como erro de entrada (código 1)
  - **Atende:** RN-012, spec 4, 4.1.3 e seção 9 (critério de exceção); AMB-039; D-013; plano DT-018
  - **Depende de:** T-036 · **sequencial**
  - **Altera:** `LeitorJson` (`ExigirFaixa` e `ExigirDataNaFaixa`; número que não cabe em `decimal` vira erro citando o
    campo); `LeitorSolicitacao`, `LeitorPolitica` e `LeitorCambio` aplicam as faixas da seção 4.1.3;
    `ComandoCalcular` captura qualquer exceção não prevista (código 1, mensagem em `stderr`, sem pilha).
  - **Aceite:** `RN012_Valor_AcimaDoTeto_RejeitaCitandoOCampo` (1000000000000.01 e -1000000000000.01 rejeitam;
    1000000000000.00 e -1000000000000.00 valem); `RN012_Valor_NaoCabeEmDecimal_Rejeita` (`1e30`, `1e400`);
    `RN012_Politica_LimiteEPisoAcimaDoTeto_Rejeita`; `RN012_Politica_PercentualAcimaDe1000_Rejeita` (1000.01 rejeita,
    1000 vale); `RN012_Cambio_TaxaAcimaDoTeto_Rejeita` (1000000.01 rejeita, 1000000.00 vale);
    `RN012_Datas_ForaDaFaixa_Rejeita` (`1899-12-31`, `2101-01-01`, `0001-01-01`, `9999-12-31` em `periodo.inicio`,
    `periodo.fim`, `despesas[].data`, `vigencia` e na chave de `taxas`); `RN012_Datas_NasBordasDaFaixa_Aceita`
    (`1900-01-01` e `2100-12-31`); `Cli_ValoresNoTeto_TotalNaoEstoura` (despesas de 10¹² em moeda com taxa 1.000.000,00);
    `Cli_EntradaPatologica_Codigo1SemStackTrace` ([Theory]: aninhamento de 1.000 níveis, número `1e999`, caminho com
    caractere inválido; `stderr` sem `at ` nem `Exception`, nenhum resultado gravado); as tabelas 9.1 a 9.4 continuam
    verdes; `dotnet test` verde e `dotnet format --verify-no-changes` sem diferenças.
  - **Commit:** 0e3c6ac

- [x] **T-038** — Chave vazia ou repetida na política invalida o arquivo
  - **Atende:** RN-002, RN-005, RN-012; AMB-040; D-013; plano DT-019
  - **Depende de:** T-037 · **paralela com T-040 e T-041**
  - **Altera:** `LeitorPolitica` (chave de `padrao`, de `centros_custo` e de categoria dentro de um centro que
    `PadronizarTexto` reduz a `""` lança citando o campo).
  - **Aceite:** `RN012_Politica_CategoriaQueViraVazia_Rejeita` (`"---"` em `padrao`; `"..."` dentro de um centro);
    `RN012_Politica_CentroDeCustoQueViraVazio_Rejeita` (`"!!!"` em `centros_custo`);
    `RN012_Politica_ChavesRepetidasAposPadronizar_Rejeita` (`Alimentação` e `alimentacao`; `CC-ADM` e `cc-adm`;
    comportamento que já existia, agora testado); `RN005_CategoriaVaziaDeDespesa_ContinuaForaDaPolitica`
    (`categoria: ""` → `CATEGORIA_NAO_REEMBOLSAVEL`, solicitação aceita); `dotnet test` verde.
  - **Commit:** 2fa4098

- [x] **T-039** — Despesa `ignorado` não entra na detecção de duplicata
  - **Atende:** RN-003, RN-006, seção 8; AMB-041; D-013; plano DT-020
  - **Depende de:** T-035 · **paralela com T-036**
  - **Altera:** `ResolvedorDuplicatas` (filtra, antes de agrupar, as despesas com valor em BRL zero ou negativo, pelo
    mesmo predicado da `RegraValorPositivo`); a chave de duplicata continua com o valor original arredondado.
  - **Aceite:** `RN006_Ignorado_NaoEMantida` (0,0004 USD primeiro, 0,004 USD depois, taxa 5,50: a segunda é
    `aprovado`, R$ 0,02, não `DUPLICATA`); `RN006_Ignorado_NaoECopia` (a ordem inversa, mesmo resultado);
    `RN006_DoisIgnorados_NenhumaDuplicata` (duas despesas de R$ 0,00 iguais: as duas `ignorado`);
    `RN006_ChaveContinuaOValorOriginalArredondado` (0,004 USD e 0,0041 USD, ambos R$ 0,02, são duplicatas);
    `RN006_SemTaxa_ContinuaComAMoedaSemTaxaAntes` (duas GBP iguais: `MOEDA_SEM_TAXA` nas duas); as tabelas 9.1 a 9.4
    continuam verdes; `dotnet test` verde.
  - **Commit:** 530a0a6

- [x] **T-040** — Competência `AAAA-MM`; cotação sem prazo de antiguidade
  - **Atende:** RN-012, RN-014, spec 4.1; AMB-042, AMB-043; D-013; plano DT-021
  - **Depende de:** T-037 · **paralela com T-038 e T-041**
  - **Altera:** `LeitorSolicitacao` (`periodo.competencia` valida `^[0-9]{4}-(0[1-9]|1[0-2])$`, citando o campo); nenhum
    código para a cotação, só o teste.
  - **Aceite:** `RN012_Competencia_FormatoAAAAMM_Aceita` (`2026-07`, `2026-12`, `0001-01`);
    `RN012_Competencia_Invalida_RejeitaCitandoOCampo` ([Theory]: `2026-13`, `2026-00`, `2026-7`, `202607`,
    `julho/2026`, `2026-07-01`, ` 2026-07`, vazio); `RN012_Competencia_NaoPrecisaCoincidirComPeriodo_Aceita`
    (`2026-06` com período de julho; a saída copia `2026-06`);
    `RN014_CotacaoMuitoAntiga_Vale` (última cotação 211 dias antes: converte e `data_taxa` informa a data);
    `Exemplo_ItensETotais_ConformeSecao9` e as tabelas 9.2 a 9.4 continuam verdes; `dotnet test` verde.
  - **Commit:** 765286d

- [x] **T-041** — CLI: rótulos de erro, `SAIDA_IGUAL_A_ENTRADA`, `--opcao=valor` e ordem das opções
  - **Atende:** spec 4, RN-012; AMB-037, AMB-044; D-013; plano DT-022
  - **Depende de:** T-037 · **paralela com T-038 e T-040**
  - **Altera:** `ComandoCalcular` (um `try` por leitor, com os rótulos `Política inválida:`, `Câmbio inválido:` e
    `Solicitação inválida:`; comparação dos caminhos completos de `--output` com os de `--input`, `--politica` e
    `--cambio`, código 2 e `SAIDA_IGUAL_A_ENTRADA`, antes de ler qualquer arquivo).
  - **Aceite:** `Cli_SaidaIgualAEntrada_Codigo2_SaidaIgualAEntrada` ([Theory]: `--output` igual a `--input`, a
    `--politica` e a `--cambio`; o mesmo arquivo por caminho relativo e absoluto, com `./`, e, no Windows, com
    maiúsculas diferentes); `Cli_SaidaIgualAEntrada_NaoLeNemGrava` (o arquivo de entrada fica intacto);
    `Cli_PoliticaInexistente_RotuloPoliticaInvalida`, `Cli_PoliticaInvalida_RotuloPoliticaInvalida`,
    `Cli_CambioInvalido_RotuloCambioInvalido`, `Cli_SolicitacaoInvalida_RotuloSolicitacaoInvalida` (todas código 1);
    `Cli_OpcaoComIgual_Codigo2_UsoIncorreto` (`--input=x`); `Cli_OpcoesAusentes_InformaAPrimeiraDaOrdem` (sem
    `--output` e `--politica`: informa `--output`; sem `--politica` e `--cambio`: `POLITICA_NAO_INFORMADA`; sem
    `--input` e `--cambio`: `--input`); `Cli_UsoIncorreto_Codigo2` e os testes da ordem de leitura (T-034) continuam
    verdes; `dotnet test` verde e `dotnet format --verify-no-changes` sem diferenças.

---
  - **Commit:** 8304fa2

## Cobertura

Atualizada ao concluir cada task. Os nomes dos testes estão no **Aceite** de cada uma.

| Regra | Ambiguidades | Task | Testado em | OK |
|---|---|---|---|---|
| RN-001 | AMB-016, AMB-030, AMB-035, AMB-038 | T-003, T-024, T-034, T-036 | T-003, T-018, T-024, T-031, T-034 | [x] |
| RN-002 | AMB-014, AMB-020, AMB-040 | T-003, T-038 | T-003, T-018 | [x] |
| RN-003 | AMB-015, AMB-041 | T-006, T-028, T-039 | T-006, T-018, T-031 | [x] |
| RN-004 | AMB-013, AMB-021 | T-007 | T-007, T-018 | [x] |
| RN-005 | AMB-026, AMB-040 | T-008, T-026, T-038 | T-008, T-026, T-031 | [x] |
| RN-006 | AMB-011, AMB-012, AMB-024, AMB-030, AMB-041 | T-010, T-020, T-027, T-039 | T-010, T-018, T-020, T-027, T-031 | [x] |
| RN-007 | AMB-004, AMB-005, AMB-024, AMB-030 | T-009, T-020, T-026 | T-009, T-018, T-020, T-026, T-031 | [x] |
| RN-008 | AMB-010, AMB-019, AMB-022, AMB-023 | T-011, T-020 | T-011, T-018, T-020 | [x] |
| RN-009 | AMB-006, AMB-007, AMB-009, AMB-018, AMB-023, AMB-024, AMB-034 | T-012, T-020, T-025 | T-012, T-018, T-020, T-025, T-031 | [x] |
| RN-010 | AMB-001, AMB-002, AMB-003, AMB-008, AMB-017, AMB-027, AMB-036, AMB-038 | T-013, T-026, T-033, T-036 | T-013, T-018, T-026, T-031, T-033 | [x] |
| RN-011 | AMB-003, AMB-008, AMB-010, AMB-021 | T-014, T-026 | T-014, T-018, T-026, T-031 | [x] |
| RN-012 | AMB-031, AMB-033, AMB-035, AMB-037, AMB-038 a AMB-040, AMB-042, AMB-044 | T-004, T-023, T-029, T-030, T-034, T-035, T-036, T-037, T-038, T-040, T-041 | T-004, T-016, T-023, T-029, T-030, T-034, T-035 | [x] |
| RN-013 | AMB-025 | T-022, T-028 | T-022, T-028, T-031 | [x] |
| RN-014 | AMB-028, AMB-029, AMB-030, AMB-035, AMB-043 | T-024, T-025, T-034, T-040 | T-024, T-025, T-031, T-034 | [x] |
| RN-015 | AMB-032 | T-025 | T-025, T-031 | [x] |
| Spec 4.3 (justificativas) | AMB-035, AMB-036, AMB-038 | T-002, T-020, T-021, T-033, T-034, T-036 | T-002, T-017, T-020, T-021, T-033, T-034 | [x] |
