# Tasks — Motor de Cálculo de Reembolso

**Versão:** 1.4 · **Baseado na spec:** 1.5 e no plano 1.3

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
    nulo); `Justificativa_DiariasInvalidas_TextoExatoDaSpec`; `RN009_DiariasInvalidas_NaoComprovaViagem`;
    `Motor_DiariasInvalidas_VemDepoisDaNotaEAntesDoLimite` (sem nota e `0 diarias` → `SEM_NOTA_FISCAL`; com
    nota → `DIARIAS_INVALIDAS`); `Saida_Motivo_DiariasInvalidas`;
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

## Fase 6 — Envelope (criar no Dia 2)

As novas tasks começam em **T-021**. Não renumerar as anteriores.

---

## Cobertura

Atualizada ao concluir cada task. Os nomes dos testes estão no **Aceite** de cada uma.

| Regra | Ambiguidades | Task | Testado em | OK |
|---|---|---|---|---|
| RN-001 | AMB-016 | T-003 | T-003, T-018 | [x] |
| RN-002 | AMB-014, AMB-020 | T-003 | T-003, T-018 | [x] |
| RN-003 | AMB-015 | T-006 | T-006, T-018 | [x] |
| RN-004 | AMB-013, AMB-021 | T-007 | T-007, T-018 | [x] |
| RN-005 | — | T-008 | T-008 | [x] |
| RN-006 | AMB-011, AMB-012, AMB-024 | T-010, T-020 | T-010, T-018, T-020 | [x] |
| RN-007 | AMB-004, AMB-005, AMB-024 | T-009, T-020 | T-009, T-018, T-020 | [x] |
| RN-008 | AMB-010, AMB-019, AMB-022, AMB-023 | T-011, T-020 | T-011, T-018, T-020 | [x] |
| RN-009 | AMB-006, AMB-007, AMB-009, AMB-018, AMB-023, AMB-024 | T-012, T-020 | T-012, T-018, T-020 | [x] |
| RN-010 | AMB-001, AMB-002, AMB-003, AMB-008, AMB-017 | T-013 | T-013, T-018 | [x] |
| RN-011 | AMB-003, AMB-008, AMB-010, AMB-021 | T-014 | T-014, T-018 | [x] |
| RN-012 | — | T-004 | T-004, T-016 | [x] |
| Spec 4.3 (justificativas) | — | T-002, T-020 | T-002, T-017, T-020 | [x] |
