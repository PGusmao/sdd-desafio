> /clear

> <ide_opened_file>The user opened the file
> c:\estudo\IA\sdd-desafio\specs\001-motor-reembolso\tasks.md in the IDE. This
> may or may not be related to the current task.</ide_opened_file>

> Analise as @specs/001-motor-reembolso/tasks.md que estão a fazer e execute,
> quero que as execute em paralelo onde cada agente siga com sua execução
> mantendo sempre o status da task atualizado, se necessario, pode inserir uma
> nota à task como lembrete/observação importante
> ⎿  Read specs\001-motor-reembolso\tasks.md (238 lines)

● Vou começar lendo o estado atual do repositório, a spec, o plano e as memórias
do fluxo de trabalho.

Read 2 files, listed 1 directory, ran 2 shell commands, recalled 2 memories (ctrl+o to expand)

● Tarefas T-001 a T-003 estão prontas, e a onda 1 libera nove em paralelo. Antes
de lançar os agentes, vou fechar o contrato de reconhecimento da categoria
padronizada da política (regra 2 do tasks.md) num commit separado. · summary

● Write(src\Reembolso.Core\CategoriasPolitica.cs)
⎿  Wrote 22 lines to src\Reembolso.Core\CategoriasPolitica.cs
1 namespace Reembolso.Core;
2
3 /// <summary>Liga a categoria já padronizada (RN-002) às categor
ias cobertas pela política.</summary>
4 public static class CategoriasPolitica
5 {
6 /// <summary>
7 /// Devolve a categoria da política correspondente ao texto
já padronizado, ou <c>null</c> se ele
8 /// estiver fora da política (RN-005). <c>transporteurbano</
… +15 lines (ctrl+o to expand)

● Write(tests\Reembolso.Tests\CategoriasPoliticaTests.cs)
⎿  Wrote 37 lines to tests\Reembolso.Tests\CategoriasPoliticaTests.cs
1 using Reembolso.Core;
2
3 namespace Reembolso.Tests;
4
5 public class CategoriasPoliticaTests
6 {
7 // RN-002 / RN-005
8
9 [Theory]
10 [InlineData("alimentacao", CategoriaPolitica.Alimentacao)]
… +27 lines (ctrl+o to expand)

Ran 1 shell command (ctrl+o to expand)

● Contrato validado (89 testes, 0 avisos, formatação ok). Commito e registro o
início da onda 1 no tasks.md, com uma nota no contrato na T-002.

● Bash(git add src/Reembolso.Core/CategoriasPolitica.cs
tests/Reembolso.Tests/CategoriasPoliticaTests.cs && git commit -q -m
"feat(T-002): reconhece a categoria padron…)
⎿  1 file changed (binary, mode only, too large, or hidden by a rule or
hook)
specs\001-motor-reembolso\tasks.md

● Contrato e status estão commitados; agora lanço os 9 agentes da onda 1 em
paralelo, cada um no seu worktree, enquanto tasks.md e a integração ficam
comigo. · summary

● 9 background agents launched (↓ to manage)
├ T-004 Leitor da solicitação
├ T-005 Escritor do resultado JSON
├ T-006 Regra valor não positivo
├ T-007 Regra fora do período
├ T-008 Regra categoria fora da política
├ T-009 Regra nota fiscal
├ T-010 Resolvedor de duplicatas
├ T-011 Extrai diárias da descrição
└ T-013 Limite diário com ampliação

● Os 9 agentes da onda 1 estão rodando em paralelo (T-004 a T-011 e T-013), cada
um em seu worktree. Aguardo as notificações de conclusão, e depois integro as
tasks uma a uma, na ordem dos números, com dotnet test após cada uma.

› Message from general-purpose
T-006 concluída e commitada.

- Branch do worktree: `worktree-agent-ad69d719616549d89`
- Commit: `542fb63` — `feat(T-006): ignora despesa de valor zero ou negativo
(RN-003)`, com o trailer Co-Authored-By.
- Arquivos novos (só estes dois):
  - `src/Reembolso.Core/Regras/RegraValorPositivo.cs`
  - `tests/Reembolso.Tests/RegraValorPositivoTests.cs`
- Assinaturas públicas:
  - `public sealed class RegraValorPositivo : IRegraEliminatoria`, com
    construtor sem parâmetros.
  - `public Eliminacao? Avaliar(DespesaNormalizada despesa, ContextoAvaliacao
contexto)`.
  - A regra usa `ValorArredondado`. Se o valor é ≤ 0, devolve
    `Eliminacao(Status.Ignorado, Motivo.ValorNaoPositivo,
ModelosJustificativa.ValorNaoPositivo(valor))`. Senão devolve `null`.
- Testes novos: 5.
  - `RN003_ValorNegativo_Ignorado` usa `d-009` com −45,00 e o texto exato da
    spec.
  - `RN003_ValorZero_Ignorado`.
  - `RN003_ValorQueArredondaParaZero_Ignorado` cobre R$ 0,004, montado com
    `Normalizador.Normalizar`.
  - `RN003_ValorPositivoMinimo_Passa` usa 0,01 e espera `null`.
  - `RN003_MeioCentavoPositivo_ArredondaParaUmCentavoEPassa` usa 0,005, que
    vira 0,01 e passa. Esse teste a mais foi ideia minha.
- Verificação:
  - `dotnet build`: 0 avisos, 0 erros.
  - `dotnet test`: 85 aprovados, 0 falhas. A suíte inteira está verde.
  - `dotnet format --verify-no-changes`: passou, código 0.
  - Mutação: troquei `<= 0m` por `< 0m`. Os testes de valor zero e de 0,004
    falharam. Desfiz a mutação e a suíte voltou a ficar verde.
- Dúvidas de spec: nenhuma.
- Não editei `tasks.md`, então a T-006 continua sem `[x]` e sem o hash do
  commit. Isso fica para a coordenação.
- O git avisou que vai trocar LF por CRLF nos dois arquivos novos. É só um
  aviso de line ending, e o `dotnet format` passou.

● O relatório da T-006 traz um número que não bate: 85 testes na suíte, quando a
main tem 89 mais os 5 novos. Pode ser que o worktree tenha nascido de um
commit anterior ao contrato que adicionei. Vou conferir a base dos worktrees.

Ran 1 shell command (ctrl+o to expand)

● Agent "T-006 Regra valor não positivo" finished · 54s

› Message from general-purpose
T-007 feita e commitada.

- Branch do worktree: `worktree-agent-a3effa35fe7a68143`
- Commit: `83fac5a` — `feat(T-007): recusa despesa fora do período (RN-004)`,
  com o trailer Co-Authored-By.
- Arquivos novos:
  - `src/Reembolso.Core/Regras/RegraPeriodo.cs`
  - `tests/Reembolso.Tests/RegraPeriodoTests.cs`
- Assinaturas públicas:
  - `public sealed class RegraPeriodo : IRegraEliminatoria`, com construtor
    sem parâmetros.
  - `public Eliminacao? Avaliar(DespesaNormalizada despesa, ContextoAvaliacao
contexto)`.
  - A regra usa `contexto.Periodo` e `despesa.Despesa.Data`. Fora de `inicio ≤
data ≤ fim` devolve `Eliminacao(Status.Recusado, Motivo.ForaDoPeriodo,
ModelosJustificativa.ForaDoPeriodo(...))`. Senão devolve `null`.
- Testes novos: 8 casos (4 métodos). O total da suíte subiu de 79 para 87.
  - `RN004_DatasLimite_Aceitas` é um Theory com 3 casos: 01/07, 15/07 e 31/07.
  - `RN004_ForaDoPeriodo_Recusada_UmDiaDeDiferenca` é um Theory com 2 casos:
    30/06 e 01/08.
  - `RN004_ForaDoPeriodo_Recusada` cobre o d-008 (15/04) com o texto exato
    `Data 15/04/2026 fora do período de 01/07/2026 a 31/07/2026.`.
  - `RN004_Hospedagem_ValeACheckIn`: check-in 30/07 com "5 diarias" passa.
    Check-in 29/06 é recusado, com a justificativa da spec.
- Mutação: troquei `<=` por `<` no `fim` e `>=` por `>` no `inicio`. Cada
  troca derrubou `RN004_DatasLimite_Aceitas`. Desfiz as duas.
- Verificação:
  - `dotnet build`: 0 avisos, 0 erros.
  - `dotnet test`: 87 aprovados, 0 falhas, suíte inteira.
  - `dotnet format --verify-no-changes`: passou, código de saída 0.
- Dúvidas de spec: nenhuma. Não toquei em `tasks.md`, `spec.md`, `plan.md` nem
  nos contratos da T-002.
- Aviso do git: avisa que LF vira CRLF nos dois arquivos novos. É só config de
  EOL do Windows.

● Agent "T-007 Regra fora do período" finished · 58s

● As worktrees de T-008 e T-013 já partem da base nova, e T-006 e T-007 estão
prontas para integrar, com dotnet test após cada uma e atualização do
tasks.md. · summary

● Bash(cat > "C:/Users/Pedro/AppData/Local/Temp/claude/s/778348355192/scratchpad
/conclui.py" <<'EOF'
import re,sys…)
⎿  Updated specs\001-motor-reembolso\tasks.md +4 -8
84 `RN002_ChaveDoFornecedor_PadronizaSemAlterarOTexto`
85 - **Commit:** 5e79aba
86
87 -- [ ] **T-006** — Ignora valor zero ou negativo  
 87 +- [x] **T-006** — Ignora valor zero ou negativo  
 88 - **Atende:** RN-003, AMB-015
89 - **Depende de:** T-002 · **paralela**
90 - **Aceite:** `RN003_ValorNegativo_Ignorado`; `RN003_ValorZe
           ro_Ignorado`
91 - - **Status:** em andamento (onda 1, agente em worktree própr
-io)  
 92 - - **Commit:**  
 93 -  
 94 -- [ ] **T-007** — Recusa despesa fora do período  
 91 + - **Commit:** e92d9eb  
 92 +- [x] **T-007** — Recusa despesa fora do período  
 93 - **Atende:** RN-004, AMB-013, AMB-021
94 - **Depende de:** T-002 · **paralela**
95 - **Aceite:** `RN004_DatasLimite_Aceitas`; `RN004_ForaDoPeri
           odo_Recusada`;
96 `RN004_Hospedagem_ValeACheckIn` (check-in em 30/07 passa;
antes de `inicio` recusa)
99 - - **Status:** em andamento (onda 1, agente em worktree própr
-io)  
 100 - - **Commit:**  
 101 -  
 97 + - **Commit:** 561c00e  
 98 - [ ] **T-008** — Recusa categoria fora da política
99 - **Atende:** RN-005
100 - **Depende de:** T-002 · **paralela**
⎿  Created src\Reembolso.Core\Regras\RegraPeriodo.cs +27
1 +using Reembolso.Core.Dominio;  
 2 +using Reembolso.Core.Justificativas;  
 3 +  
 4 +namespace Reembolso.Core.Regras;  
 5 +  
 6 +/// <summary>  
 7 +/// RN-004: só é reembolsável a despesa com <c>inicio</c> ≤ <c>
+data</c> ≤ <c>fim</c>.  
 8 +/// Na hospedagem a data é o check-in; as diárias que passam de + <c>fim</c> não importam aqui (AMB-021).  
 9 +/// </summary>  
 10 +public sealed class RegraPeriodo : IRegraEliminatoria  
 11 +{  
 12 + public Eliminacao? Avaliar(DespesaNormalizada despesa, Cont
+extoAvaliacao contexto)  
 13 + {  
 14 + var data = despesa.Despesa.Data;  
 15 + var periodo = contexto.Periodo;  
 16 +  
 17 + if (data >= periodo.Inicio && data <= periodo.Fim)  
 18 + {  
 19 + return null;  
 20 + }  
 21 +  
 22 + return new Eliminacao(  
 23 + Status.Recusado,  
 24 + Motivo.ForaDoPeriodo,  
 25 + ModelosJustificativa.ForaDoPeriodo(data, periodo.In
+icio, periodo.Fim));  
 26 + }  
 27 +}  
 ⎿  Created src\Reembolso.Core\Regras\RegraValorPositivo.cs +20
1 +using Reembolso.Core.Dominio;  
 2 +using Reembolso.Core.Justificativas;  
 3 +  
 4 +namespace Reembolso.Core.Regras;  
 5 +  
 6 +/// <summary>  
 7 +/// RN-003: despesa com valor zero ou negativo (já arredondado, + RN-001) é ignorada e não paga nada.  
 8 +/// </summary>  
 9 +public sealed class RegraValorPositivo : IRegraEliminatoria  
 10 +{  
 11 + public Eliminacao? Avaliar(DespesaNormalizada despesa, Cont
+extoAvaliacao contexto)  
 12 + {  
 13 + ArgumentNullException.ThrowIfNull(despesa);  
 14 +  
 15 + var valor = despesa.ValorArredondado;  
 16 + return valor <= 0m  
 17 + ? new Eliminacao(Status.Ignorado, Motivo.ValorNaoPo
+sitivo, ModelosJustificativa.ValorNaoPositivo(valor))  
 18 + : null;  
 19 + }  
 20 +}  
 ⎿  Created tests\Reembolso.Tests\RegraPeriodoTests.cs +79
1 +using Reembolso.Core;  
 2 +using Reembolso.Core.Dominio;  
 3 +using Reembolso.Core.Regras;  
 4 +  
 5 +namespace Reembolso.Tests;  
 6 +  
 7 +public class RegraPeriodoTests  
 8 +{  
 9 + private static readonly Periodo Julho = new("2026-07", new
+DateOnly(2026, 7, 1), new DateOnly(2026, 7, 31));  
 10 +  
 11 + private static ContextoAvaliacao Contexto() =>  
 12 + new(Julho, Politica.V3, new Dictionary<string, string>(
+));  
 13 +  
 14 + private static DespesaNormalizada Despesa(  
 15 + string id, DateOnly data, string categoria, string desc
+ricao, decimal valor, bool nota = false) =>  
 16 + new(new Despesa(id, data, categoria, descricao, "Fornec
+edor", valor, nota),  
 17 + categoria, valor, 0);  
 18 +  
 19 + private static Eliminacao? Avaliar(DespesaNormalizada despe
+sa) =>  
 20 + new RegraPeriodo().Avaliar(despesa, Contexto());  
 21 +  
 22 + [Theory]  
 23 + [InlineData(2026, 7, 1)] // inicio exato  
 24 + [InlineData(2026, 7, 15)] // meio do período  
 25 + [InlineData(2026, 7, 31)] // fim exato (d-014)  
 26 + public void RN004_DatasLimite_Aceitas(int ano, int mes, int + dia)  
 27 + {  
 28 + var despesa = Despesa("d-014", new DateOnly(ano, mes, d
+ia), "alimentacao", "almoço", 40m);  
 29 +  
 30 + Assert.Null(Avaliar(despesa));  
 31 + }  
 32 +  
 33 + [Theory]  
 34 + [InlineData(2026, 6, 30)] // um dia antes de inicio  
 35 + [InlineData(2026, 8, 1)] // um dia depois de fim  
 36 + public void RN004_ForaDoPeriodo_Recusada_UmDiaDeDiferenca(i
+nt ano, int mes, int dia)  
 37 + {  
 38 + var despesa = Despesa("d-100", new DateOnly(ano, mes, d
+ia), "alimentacao", "almoço", 40m);  
 39 +  
 40 + var eliminacao = Avaliar(despesa);  
 … +39 lines (ctrl+o to expand)
⎿  Created tests\Reembolso.Tests\RegraValorPositivoTests.cs +66
1 +using Reembolso.Core;  
 2 +using Reembolso.Core.Dominio;  
 3 +using Reembolso.Core.Regras;  
 4 +  
 5 +namespace Reembolso.Tests;  
 6 +  
 7 +public class RegraValorPositivoTests  
 8 +{  
 9 + private static readonly ContextoAvaliacao Contexto = new(  
 10 + new Periodo("2026-07", new DateOnly(2026, 7, 1), new Da
+teOnly(2026, 7, 31)),  
 11 + Politica.V3,  
 12 + new Dictionary<string, string>());  
 13 +  
 14 + private static Eliminacao? Avaliar(string id, decimal valor
+)  
 15 + {  
 16 + var despesa = new Despesa(id, new DateOnly(2026, 7, 10)
+, "alimentacao", "Despesa", "Fornecedor", valor, true);  
 17 + return new RegraValorPositivo().Avaliar(Normalizador.No
+rmalizar(despesa, 0), Contexto);  
 18 + }  
 19 +  
 20 + [Fact]  
 21 + public void RN003_ValorNegativo_Ignorado()  
 22 + {  
 23 + var eliminacao = Avaliar("d-009", -45.00m);  
 24 +  
 25 + Assert.NotNull(eliminacao);  
 26 + Assert.Equal(Status.Ignorado, eliminacao.Status);  
 27 + Assert.Equal(Motivo.ValorNaoPositivo, eliminacao.Motivo
+);  
 28 + Assert.Equal("Valor de -R$ 45,00 não é positivo; despes
+a ignorada.", eliminacao.Justificativa);  
 29 + }  
 30 +  
 31 + [Fact]  
 32 + public void RN003_ValorZero_Ignorado()  
 33 + {  
 34 + var eliminacao = Avaliar("d-zero", 0.00m);  
 35 +  
 36 + Assert.NotNull(eliminacao);  
 37 + Assert.Equal(Status.Ignorado, eliminacao.Status);  
 38 + Assert.Equal(Motivo.ValorNaoPositivo, eliminacao.Motivo
+);  
 39 + Assert.Equal("Valor de R$ 0,00 não é positivo; despesa
+ignorada.", eliminacao.Justificativa);  
 40 + }  
 … +26 lines (ctrl+o to expand)

› Message from general-purpose
T-009 está implementada e commitada. Não encontrei dúvida de spec.

- **Branch do worktree:** `worktree-agent-a976bc4628b939ebe`
- **Commit:** `0743e10` — `feat(T-009): recusa despesa sem nota fiscal acima
do piso de R$ 100,00`, com o trailer `Co-Authored-By`.
- **Arquivos novos (só estes dois):**
  - `src/Reembolso.Core/Regras/RegraNotaFiscal.cs`
  - `tests/Reembolso.Tests/RegraNotaFiscalTests.cs`
  - Não toquei em `tasks.md`, na spec, no plan nem em nenhum contrato da
    T-002.
- **Assinatura pública:** `public sealed class RegraNotaFiscal :
IRegraEliminatoria`, com construtor sem parâmetros e `public Eliminacao?
Avaliar(DespesaNormalizada despesa, ContextoAvaliacao contexto)`.
- **Comportamento da regra:**
  - Despesa sem nota e com `ValorArredondado` estritamente maior que
    `contexto.Politica.PisoNotaFiscal` devolve `Eliminacao(Status.Recusado,
Motivo.SemNotaFiscal, ModelosJustificativa.SemNotaFiscal(valor, piso))`.
  - Em qualquer outro caso devolve `null`.
  - O piso vem da política, sem literal. A regra não olha viagem nem
    categoria.
- **Testes novos:** 12 casos de teste em 9 métodos, sendo 4 do `Theory`
  `RN007_ComNota_QualquerValor_NaoExige` e 2 do `RN007_EmViagem_NaoMudaOPiso`.
  - Os três do Aceite estão com o nome exato: `RN007_SemNota_100_00_NaoExige`,
    `RN007_SemNota_100_01_Recusa` (texto exato da spec),
    `RN007_EmViagem_NaoMudaOPiso` (`Politica.V3` e `FatorViagem = 3m`).
  - Extras: com nota qualquer valor passa, 99,99 sem nota passa e `d-013`
    (hospedagem 690,00 sem nota) recusa.
  - Também cobri 100,004 via `Normalizador.Normalizar` virando 100,00 sem
    exigir nota, duas despesas de R$ 60 no mesmo dia (individual, não soma), e
    `PisoNotaFiscal = 200m` mudando o comportamento.
- **Verificação:**
  - `dotnet build` fechou com 0 avisos e 0 erros.
  - `dotnet test` passou a suíte inteira: 93 aprovados, 0 falhas.
  - `dotnet format --verify-no-changes` passou, saída 0.
- **Mutação:** troquei `<=` por `<` na regra e 5 testes falharam, entre eles
  `RN007_SemNota_100_00_NaoExige` e `RN007_EmViagem_NaoMudaOPiso`. Desfiz e
  voltou tudo a verde.
- **Aviso do git:** apareceu "LF will be replaced by CRLF" no commit, só por
  causa do `autocrlf`. Não afeta nada.

● Agent "T-009 Regra nota fiscal" finished · 1m 5s

› Message from general-purpose
T-008 concluída e commitada.

- **Branch do worktree:** `worktree-agent-aa689490949766945`
- **Commit:** `4f6b5b2` — `feat(T-008): recusa categoria fora da política
(RN-005)`, com o trailer Co-Authored-By.
- **Arquivos novos (só eles):**
  - `src/Reembolso.Core/Regras/RegraCategoriaDaPolitica.cs`
  - `tests/Reembolso.Tests/RegraCategoriaDaPoliticaTests.cs`
- **Assinatura pública:** `public sealed class RegraCategoriaDaPolitica :
IRegraEliminatoria`, com construtor sem parâmetros e o método `Eliminacao?
Avaliar(DespesaNormalizada despesa, ContextoAvaliacao contexto)`.
  - A regra usa `CategoriasPolitica.Reconhecer(despesa.CategoriaPadronizada)`.
  - Se o resultado for `null`, devolve `Eliminacao(Status.Recusado,
Motivo.CategoriaNaoReembolsavel,
ModelosJustificativa.CategoriaNaoReembolsavel(categoriaPadronizada))`.
  - Senão, devolve `null`.
- **Testes novos:** 4 métodos, que dão 13 casos. A suíte foi de 89 para 102.
  - `RN005_Coworking_Recusado`: `d-005`, `coworking`, R$ 89,00, com o texto
    exato da spec.
  - `RN005_CategoriasDaPolitica_Passam`: Theory com 9 grafias, entre elas
    `ALIMENTACAO`, `Alimentação`, `Transporte-Urbano`, `transporte / urbano` e
    `Hospedagem`.
  - `RN005_CategoriaSemSeparador_Recusada`: `transporteurbano`.
  - `RN005_CategoriaVazia_Recusada`: Theory com `""` e `"---"`; a
    justificativa sai com `''`.
- **Verificação:**
  - `dotnet build`: 0 avisos, 0 erros.
  - `dotnet test`: 102 aprovados, 0 falhas (suíte inteira).
  - `dotnet format --verify-no-changes`: exit 0.
  - Mutação: troquei `is null` por `is not null`; 13 testes falharam. Desfiz a
    mutação e a suíte voltou a ficar verde.
- **Avisos que você precisa saber:**
  1. O worktree estava em `f118ad2`, anterior ao commit `84428fc`
     (`CategoriasPolitica.cs`, que o brief dava como pronto). Esse arquivo só
     existia na `main`. Fiz `git merge --ff-only main` na branch do worktree, sem
     commit de merge. Por isso a branch agora também contém `9071446` (docs da onda
     1 em `tasks.md`) e `84428fc`. A branch ficou com 2 commits a mais da `main`
     antes do meu, só que já pertencem a ela.
  2. O caminho do brief, `tests/Reembolso.Tests/RegraCategoriaDaPolitica
Tests`, tinha um espaço que parecia erro de digitação. Criei só o arquivo
     `RegraCategoriaDaPoliticaTests.cs` na pasta de testes, sem subpasta.
  3. Não editei `tasks.md`. A task continua `[ ]` e o campo "Commit:" está
     vazio; isso fica com o coordenador.
- **Dúvidas de spec:** nenhuma. RN-005, AMB-020 e os casos de borda "sem
  separador" e "vazia" cobriram tudo.

● Agent "T-008 Regra categoria fora da política" finished · 1m 19s

› Message from general-purpose
T-011 concluída e commitada.

- Branch: `worktree-agent-aac0d912ddbed2256`
- Commit: `2f5c2fb` — `feat(T-011): extrai a quantidade de diárias da
descrição (RN-008)`, com o trailer Co-Authored-By.
- Arquivos novos (só estes dois):
  - `src/Reembolso.Core/CalendarioViagem.cs`
  - `tests/Reembolso.Tests/CalendarioViagemDiariasTests.cs`
- Assinatura pública: `public static partial class CalendarioViagem { public
static int ExtrairDiarias(string descricao, Periodo periodo); }`
  - Lança `ArgumentNullException` se `descricao` ou `periodo` for nulo.
  - A expressão é exatamente a do plano 4.1, com
    `RegexOptions.CultureInvariant`, via `[GeneratedRegex]`.
  - A etapa 1 (remover acentos e converter para minúsculas) foi reimplementada
    num `RemoverAcentos` privado da própria classe. O `Normalizador` não foi
    editado.
  - O número é lido com `int.TryParse`, `NumberStyles.None` e cultura
    invariante. Estouro, zero, valor maior que `Fim.DayNumber − Inicio.DayNumber +
1` e ausência de ocorrência retornam 1.
- Para a T-012: a classe é `partial`, então é só acrescentar o método novo
  nela. O `RemoverAcentos` privado e o `PadraoDiarias()` já existem lá. Também
  já há `using System.Globalization/Text/RegularExpressions` e `using
Reembolso.Core.Dominio`.
- Testes novos: 60 casos, passando de 64 para 124 na suíte. São 15 linhas do
  `[Theory]` com a tabela da RN-008, mais os 6 nomes do Aceite como
  `[Theory]`/`[Fact]` com casos adicionais. Também há
  `RN008_NoLimiteDosDiasDoPeriodo_ValeOQueEstaEscrito` e
  `RN008_DescricaoNula_LancaArgumentNullException`. Os casos extras cobrem
  dígitos Unicode não-ASCII (`٢ noites`, `٢2 noites`) e estouro de `int`
  (`99999999999999999999 noites`).
- Mutação: removi o lookbehind do decimal e o lookahead do fim da palavra.
  Falharam 7 testes (`1,5 diarias`, `2 diariamente` etc.) e desfiz a mutação.
- Verificação final:
  - `dotnet build`: 0 avisos e 0 erros.
  - `dotnet test`: 124 aprovados, 0 falhas.
  - `dotnet format --verify-no-changes`: saída 0.
  - `git status` limpo.
- Dúvida de spec: nenhuma que mude o comportamento. Um ponto de interpretação:
  `0 noites e 2 diarias` retorna 1, porque a primeira ocorrência (0) vale e o
  zero vira 1. Isso segue "vale a primeira" mais "zero → 1". Esse caso não está
  na tabela nem nos testes.
- Um comando de limpeza (`rm` de um `.bak` temporário) foi barrado pela
  verificação de segurança. Era um `cp` com caminho inválido que provavelmente
  nem criou arquivo, e o `git status` está limpo.

● Agent "T-011 Extrai diárias da descrição" finished · 1m 20s

● T-008, T-009 e T-011 chegaram. A branch da T-008 avançou até a main antes de
commitar, então faço cherry-pick só do commit próprio dela. Integro as três em
ordem.

● Bash(integra() { t=$1; b=$2
        git cherry-pick $b >/dev/null || { echo "CONFLITO $t"; return 1; }…)
  ⎿  Updated specs\001-motor-reembolso\tasks.md +6 -12
       95    - **Aceite:** `RN004_DatasLimite_Aceitas`; `RN004_ForaDoPeri
           odo_Recusada`;
       96      `RN004_Hospedagem_ValeACheckIn` (check-in em 30/07 passa;
           antes de `inicio` recusa)
       97    - **Commit:** 561c00e
       98 -- [ ] **T-008** — Recusa categoria fora da política           
       98 +- [x] **T-008** — Recusa categoria fora da política           
       99    - **Atende:** RN-005
      100    - **Depende de:** T-002 · **paralela**
      101    - **Aceite:** `RN005_Coworking_Recusado`; `RN005_CategoriasD
           aPolitica_Passam`
      102 -  - **Status:** em andamento (onda 1, agente em worktree própr
          -io)                                                           
      103 -  - **Commit:**                                               
      104 -                                                              
      105 -- [ ] **T-009** — Exige nota fiscal acima de R$ 100,00  
 102 + - **Commit:** 4867656  
 103 +- [x] **T-009** — Exige nota fiscal acima de R$ 100,00  
 104 - **Atende:** RN-007, AMB-004, AMB-005
105 - **Depende de:** T-002 · **paralela**
106 - **Aceite:** `RN007_SemNota_100_00_NaoExige`; `RN007_SemNot
           a_100_01_Recusa`;
107 `RN007_EmViagem_NaoMudaOPiso`
110 - - **Status:** em andamento (onda 1, agente em worktree própr
-io)  
 111 - - **Commit:**  
 112 -  
 108 + - **Commit:** ebb41e8  
 109 - [ ] **T-010** — Resolve duplicatas e indica a despesa mantid
a
110 - **Atende:** RN-006, AMB-011, AMB-012
111 - **Depende de:** T-002 · **paralela**
...
116 - **Status:** em andamento (onda 1, agente em worktree própr
io)
117 - **Commit:**
118
123 -- [ ] **T-011** — Extrai a quantidade de diárias da descrição
119 +- [x] **T-011** — Extrai a quantidade de diárias da descrição
120 - **Atende:** RN-008, AMB-010, AMB-019, AMB-022; plano 4.1 e
DT-006
121 - **Depende de:** T-002 · **paralela**
122 - **Aceite:** `RN008_LeDiariasNoitesEPernoites`; `RN008_Espa
           coOpcional`;
123 `RN008_PrimeiraOcorrenciaValida`; `RN008_SemPadraoOuZero_V
           ale1`;
124 `RN008_DecimalNumeroColadoOuPalavraMaior_Vale1`; `RN008_Ac
           imaDosDiasDoPeriodo_Vale1`;
125 todos os exemplos da tabela da RN-008 como `[Theory]`
130 - - **Status:** em andamento (onda 1, agente em worktree própr
-io)  
 131 - - **Commit:**  
 132 -  
 126 + - **Commit:** a558b06  
 … +3 lines (ctrl+o to expand)
⎿  Created src\Reembolso.Core\CalendarioViagem.cs +60
1 +using System.Globalization;  
 2 +using System.Text;  
 3 +using System.Text.RegularExpressions;  
 4 +using Reembolso.Core.Dominio;  
 5 +  
 6 +namespace Reembolso.Core;  
 7 +  
 8 +/// <summary>Quantidade de diárias (RN-008) e dias de viagem (R
+N-009).</summary>  
 9 +public static partial class CalendarioViagem  
 10 +{  
 11 + /// <summary>  
 12 + /// Lê a quantidade de diárias da descrição de uma hospedag
+em (RN-008): a primeira ocorrência de  
 13 + /// número inteiro em algarismos seguido de <c>diária</c>, +<c>noite</c> ou <c>pernoite</c>  
 14 + /// (padrão do plano 4.1). Sem ocorrência, com zero ou com
+número maior que os dias do período  
 15 + /// (inclusive estouro de <see cref="int"/>), vale 1.  
 16 + /// </summary>  
 17 + public static int ExtrairDiarias(string descricao, Periodo
+periodo)  
 18 + {  
 19 + ArgumentNullException.ThrowIfNull(descricao);  
 20 + ArgumentNullException.ThrowIfNull(periodo);  
 21 +  
 22 + var texto = RemoverAcentos(descricao).ToLowerInvariant(
+);  
 23 + var ocorrencia = PadraoDiarias().Match(texto);  
 24 + if (!ocorrencia.Success)  
 25 + {  
 26 + return 1;  
 27 + }  
 28 +  
 29 + var diasDoPeriodo = periodo.Fim.DayNumber - periodo.Ini
+cio.DayNumber + 1;  
 30 + if (!int.TryParse(ocorrencia.Groups[1].Value, NumberSty
+les.None, CultureInfo.InvariantCulture, out var diarias)  
 31 + || diarias == 0  
 32 + || diarias > diasDoPeriodo)  
 33 + {  
 34 + return 1;  
 35 + }  
 36 +  
 37 + return diarias;  
 38 + }  
 39 +  
 40 + // Etapa 1 do plano 4.1: decompor acentos, descartar marcas + combinantes.  
 … +20 lines (ctrl+o to expand)
⎿  Created src\Reembolso.Core\Regras\RegraCategoriaDaPolitica.cs +23
1 +using Reembolso.Core.Dominio;  
 2 +using Reembolso.Core.Justificativas;  
 3 +  
 4 +namespace Reembolso.Core.Regras;  
 5 +  
 6 +/// <summary>  
 7 +/// RN-005: categoria diferente das três da política é recusada + integralmente. A comparação usa a  
 8 +/// categoria já padronizada (RN-002); categoria vazia e <c>tra
+nsporteurbano</c> estão fora da política.  
 9 +/// </summary>  
 10 +public sealed class RegraCategoriaDaPolitica : IRegraEliminator
+ia  
 11 +{  
 12 + public Eliminacao? Avaliar(DespesaNormalizada despesa, Cont
+extoAvaliacao contexto)  
 13 + {  
 14 + ArgumentNullException.ThrowIfNull(despesa);  
 15 +  
 16 + return CategoriasPolitica.Reconhecer(despesa.CategoriaP
+adronizada) is null  
 17 + ? new Eliminacao(  
 18 + Status.Recusado,  
 19 + Motivo.CategoriaNaoReembolsavel,  
 20 + ModelosJustificativa.CategoriaNaoReembolsavel(d
+espesa.CategoriaPadronizada))  
 21 + : null;  
 22 + }  
 23 +}  
 ⎿  Created src\Reembolso.Core\Regras\RegraNotaFiscal.cs +26
1 +using Reembolso.Core.Dominio;  
 2 +using Reembolso.Core.Justificativas;  
 3 +  
 4 +namespace Reembolso.Core.Regras;  
 5 +  
 6 +/// <summary>  
 7 +/// RN-007: despesa sem nota fiscal e com valor estritamente ac
+ima do piso da política é recusada.  
 8 +/// Avalia a despesa individual (não a soma do dia) e não conhe
+ce viagem: o piso não é ampliado.  
 9 +/// </summary>  
 10 +public sealed class RegraNotaFiscal : IRegraEliminatoria  
 11 +{  
 12 + public Eliminacao? Avaliar(DespesaNormalizada despesa, Cont
+extoAvaliacao contexto)  
 13 + {  
 14 + var piso = contexto.Politica.PisoNotaFiscal;  
 15 +  
 16 + if (despesa.Despesa.TemNotaFiscal || despesa.ValorArred
+ondado <= piso)  
 17 + {  
 18 + return null;  
 19 + }  
 20 +  
 21 + return new Eliminacao(  
 22 + Status.Recusado,  
 23 + Motivo.SemNotaFiscal,  
 24 + ModelosJustificativa.SemNotaFiscal(despesa.ValorArr
+edondado, piso));  
 25 + }  
 26 +}  
 ⎿  Created tests\Reembolso.Tests\CalendarioViagemDiariasTests.cs +111
1 +using Reembolso.Core;  
 2 +using Reembolso.Core.Dominio;  
 3 +  
 4 +namespace Reembolso.Tests;  
 5 +  
 6 +public class CalendarioViagemDiariasTests  
 7 +{  
 8 + // Período de 31 dias (julho/2026) usado pela spec no exem
+plo "31 noites".  
 9 + private static readonly Periodo Julho = new("2026-07", new + DateOnly(2026, 7, 1), new DateOnly(2026, 7, 31));  
 10 +  
 11 + // RN-008 — todos os exemplos da tabela da spec  
 12 +  
 13 + [Theory]  
 14 + [InlineData("Hotel Rio - 2 diarias", 2)]  
 15 + [InlineData("Airbnb 3 noites", 3)]  
 16 + [InlineData("Hotel Copa, 2 Diárias", 2)]  
 17 + [InlineData("2diarias", 2)]  
 18 + [InlineData("4 PERNOITES", 4)]  
 19 + [InlineData("1 pernoite", 1)]  
 20 + [InlineData("2 noites e 3 diarias", 2)]  
 21 + [InlineData("Apto2 noites", 1)]  
 22 + [InlineData("Hotel centro", 1)]  
 23 + [InlineData("Duas noites", 1)]  
 24 + [InlineData("1,5 diarias", 1)]  
 25 + [InlineData("2 diariamente", 1)]  
 26 + [InlineData("0 noites", 1)]  
 27 + [InlineData("31 noites", 31)]  
 28 + [InlineData("99999999 noites", 1)]  
 29 + public void RN008_ExemplosDaTabelaDaSpec(string descricao, + int esperado)  
 30 + {  
 31 + Assert.Equal(esperado, CalendarioViagem.ExtrairDiarias
+(descricao, Julho));  
 32 + }  
 33 +  
 34 + [Theory]  
 35 + [InlineData("Hotel Rio - 2 diarias", 2)]  
 36 + [InlineData("Airbnb 3 noites", 3)]  
 37 + [InlineData("4 pernoites", 4)]  
 38 + [InlineData("1 pernoite", 1)]  
 39 + [InlineData("2 diária", 2)]  
 40 + public void RN008_LeDiariasNoitesEPernoites(string descric
+ao, int esperado)  
 … +71 lines (ctrl+o to expand)
⎿  … +2 files changed
tests\Reembolso.Tests\RegraCategoriaDaPoliticaTests.cs
tests\Reembolso.Tests\RegraNotaFiscalTests.cs
› Message from general-purpose
T-010 concluída e commitada.

- Branch: `worktree-agent-a347455e5e6fd3141`
- Commit: `55f38fc` (`feat(T-010): resolve duplicatas e recusa as cópias
citando a mantida`, com o trailer Co-Authored-By)
- Arquivos novos (nenhum contrato nem documento foi alterado):
  - `src/Reembolso.Core/ResolvedorDuplicatas.cs`
  - `src/Reembolso.Core/Regras/RegraDuplicata.cs`
  - `tests/Reembolso.Tests/ResolvedorDuplicatasTests.cs`
  - `tests/Reembolso.Tests/RegraDuplicataTests.cs`
- Assinaturas públicas:
  - `public static class ResolvedorDuplicatas { public static
IReadOnlyDictionary<string, string> Resolver(IReadOnlyList<DespesaNormalizada>
despesas); }`
  - `public sealed class RegraDuplicata : IRegraEliminatoria` (construtor sem
    parâmetros; `Eliminacao? Avaliar(DespesaNormalizada, ContextoAvaliacao)`)
- Comportamento:
  - O resolvedor ordena por `Posicao`, e a ordem de iteração do dicionário não
    afeta o resultado.
  - A chave do dicionário é o id de cada cópia e o valor é o id da mantida. A
    mantida não aparece como chave.
  - Com três ou mais cópias, todas apontam para a mesma mantida.
- Testes novos: 24 (101 no total na suíte, antes eram 77). São 20 em
  `ResolvedorDuplicatasTests` e 4 em `RegraDuplicataTests`. Os cinco nomes do
  Aceite estão presentes exatamente, e
  `RN006_CategoriaEFornecedor_ComparadosPadronizados` é um `[Theory]` com os
  dois casos (`ALIMENTACAO` × `alimentacao` e `Bistro Central` ×
  `bistro-central`).
- Cobertura dos casos pedidos:
  - `d-006`/`d-007`, com a justificativa exata `Duplicata de d-006: mesma
data, categoria, fornecedor e valor.`
  - primeira cópia sem nota seguida de cópia com nota
  - descrição diferente
  - três cópias
  - 33,333 × 33,33 é duplicata, e 33,33 × 33,34 não é
  - data, fornecedor ou categoria diferentes não são duplicata
  - nenhuma duplicata devolve dicionário vazio
- Mutação:
  - Sem a preferência pela nota fiscal, 4 testes falharam.
  - Com o fornecedor não padronizado, o `[Theory]` do `bistro-central` falhou.
  - As duas mutações foram desfeitas.
- Verificação:
  - `dotnet build`: 0 avisos e 0 erros.
  - `dotnet test`: 101 aprovados e 0 falhas.
  - `dotnet format --verify-no-changes`: passou (código de saída 0).
- Dúvidas de spec: nenhuma. O git avisa que o LF vira CRLF nos arquivos novos,
  mas isso não impediu o commit.

● Agent "T-010 Resolvedor de duplicatas" finished · 1m 24s

› Message from general-purpose
T-004 está pronta e commitada.

- **Branch:** `worktree-agent-ae4b49d322e3495fa`
- **Commit:** `4404e84` — `feat(T-004): leitor e validador da solicitação
(RN-012)`, com o trailer Co-Authored-By.
- **Arquivos novos** (nada existente foi editado):
  - `src/Reembolso.Cli/LeitorSolicitacao.cs`
  - `src/Reembolso.Cli/SolicitacaoInvalidaException.cs`
  - `tests/Reembolso.Tests/LeitorSolicitacaoTests.cs`

**API pública** (namespace `Reembolso.Cli`):

- `public static class LeitorSolicitacao`
  - `public static Solicitacao Ler(string json)`
  - `public static Solicitacao LerArquivo(string caminho)`
- `public sealed class SolicitacaoInvalidaException : Exception`, com os
  construtores `(string message)` e `(string message, Exception
innerException)`.

**Comportamento:**

- Usa `JsonDocument` e `TryGetDecimal` (sem passar por `double`), datas por
  `DateOnly.TryParseExact("yyyy-MM-dd", InvariantCulture)` e nenhum pacote
  externo. O `Core` não foi tocado.
- JSON malformado, raiz que não é objeto e arquivo ilegível lançam
  `SolicitacaoInvalidaException`.
- As mensagens citam o campo, por exemplo `despesas[1].valor`,
  `periodo.inicio`, `colaborador.id`.
- Campo ausente, `null` ou com tipo errado é inválido. Isso vale também para
  número em texto, booleano em texto ou número, e data em outro formato.
- `id` de despesa vazio, só com espaços ou repetido é rejeitado. A comparação
  do `id` repetido é ordinal exata.
- `inicio` > `fim` é rejeitado, e `inicio` = `fim` é aceito.
- `despesas: []` é aceita. Textos vazios (fornecedor e demais) são aceitos,
  exceto o `id` da despesa.

**Testes:** são 29 casos novos no xunit (13 `[Fact]` e 5 `[Theory]` que se
expandem). A suíte tem 122 testes e todos passam. Os 7 nomes do Aceite existem
exatamente como na task. Os esperados vêm da spec.

**Verificação:**

- `dotnet build`: 0 avisos, 0 erros.
- `dotnet test`: 122 aprovados, 0 falhas.
- `dotnet format --verify-no-changes`: sem alterações (código de saída 0).
- Mutação: desliguei o teste de id repetido, o de `inicio > fim` e a checagem
  de id só com espaços. Três testes falharam (`RN012_IdRepetido_Rejeita`,
  `RN012_InicioDepoisDoFim_Rejeita` e `RN012_IdVazio_Rejeita` com `"   "`).
  Desfiz a mutação e a suíte voltou a passar.

**Pontos que a spec não define** (resolvi pelo comportamento mais conservador,
sem inventar regra de negócio):

1. `periodo.competencia` é aceito como qualquer texto (a spec o chama de
   "informativo"). O formato `AAAA-MM` não é validado. Se for para validar, falta
   a regra na spec.
2. A comparação de `id` repetido é exata e diferencia maiúsculas de
   minúsculas. `"D-1"` e `"d-1"` contam como ids distintos, e `"a"` e `"a "`
   também. A spec só diz "repetido".
3. Chave duplicada dentro do mesmo objeto JSON não é tratada. O `JsonDocument`
   aceita e `TryGetProperty` usa o último valor.
4. Um valor numérico fora do alcance de `decimal` (por exemplo `1e400`) é
   rejeitado como "esperava um número".

● Agent "T-004 Leitor da solicitação" finished · 1m 29s

› Message from general-purpose
T-005 está pronta e commitada. Não encontrei dúvida de spec que bloqueasse.

- **Branch:** `worktree-agent-a910aa4db1a82a56d`
- **Commit:** `526f94e` — `feat(T-005): escreve o resultado em JSON conforme a
spec 4.2`. Contém só dois arquivos novos:
  `src/Reembolso.Cli/EscritorResultado.cs` e
  `tests/Reembolso.Tests/EscritorResultadoTests.cs`. Não alterei nenhum
  contrato, a spec, o plano nem o `tasks.md`.

**Assinaturas públicas** (namespace `Reembolso.Cli`):

- `public static class EscritorResultado`
- `public static string Serializar(Resultado resultado)`
- `public static void Escrever(Resultado resultado, Stream destino)` grava em
  UTF-8 sem BOM. A gravação segura em arquivo temporário continua para a T-016.

**Formato:**

- A saída usa `Utf8JsonWriter`, indentada com 2 espaços e quebra de linha
  `\n`, sem `\r` nem newline final.
- A saída de `Serializar` é idêntica, byte a byte, ao exemplo da spec 4.2.
  Isso inclui `110.5`, `60.0` e `50.5`: valores monetários saem com 1 a 2 casas,
  em cultura invariante e sem notação científica.
- `status` e `motivo` vêm de `switch` explícito, sem reflexão.
- `limite_aplicado` nulo vira `null`.
- O escape é `UnsafeRelaxedJsonEscaping`, então os acentos saem como texto
  legível.

**Testes:** 8 casos (6 métodos, 3 deles `[Theory]`) em
`EscritorResultadoTests`, sendo 3 os do Aceite:

- `Saida_TemTodosOsCamposDaSpec`
- `Saida_StatusEMotivo_ComoNaSpec`: `[Theory]` com os 8 pares status/motivo.
- `Saida_AcentosLegiveis`
- `Saida_LimiteAplicadoNulo_ViraNull`
- `Saida_IndependeDaCulturaEDeterministica`: roda em pt-BR, de-DE, en-US e
  fr-FR.
- `Saida_ValoresMonetarios_NumeroSemNotacaoCientifica`

Os valores esperados vêm do exemplo d-001/d-002 da spec 4.2.

**Verificação:**

- `dotnet build`: 0 avisos, 0 erros.
- `dotnet test`: 96 aprovados, 0 falhas (suíte inteira, com os novos).
- `dotnet format --verify-no-changes`: passou, sem diferenças.
- Mutação: troquei o código de `LIMITE_ESGOTADO` e o encoder para o padrão, e
  4 testes falharam. Desfiz as duas mudanças e a suíte voltou a ficar verde.

**Ponto a conferir:** a spec diz só "no máximo duas casas", mas o exemplo
mostra `60.0`, não `60`. Segui o exemplo (mínimo de uma casa), o que ainda é
JSON válido. Se a T-017 comparar texto, isso já bate com a spec. Se preferirem
`60` ou `60.00`, é uma troca de uma linha no formato `"0.0#"`.

● Agent "T-005 Escritor do resultado JSON" finished · 1m 35s

● T-004, T-005 e T-010 chegaram. Integro as três em ordem e registro nas tasks
as decisões de interpretação que os agentes levantaram, como notas.

● Bash(integra() { t=$1; b=$2
        git cherry-pick $b >/dev/null || { echo "CONFLITO $t"; return 1; }…)
  ⎿  Updated specs\001-motor-reembolso\tasks.md +12 -12
      106    - **Aceite:** `RN007_SemNota_100_00_NaoExige`; `RN007_SemNot
           a_100_01_Recusa`;
      107      `RN007_EmViagem_NaoMudaOPiso`
      108    - **Commit:** ebb41e8
      109 -- [ ] **T-010** — Resolve duplicatas e indica a despesa mantid
          -a                                                             
      109 +- [x] **T-010** — Resolve duplicatas e indica a despesa mantid
          +a                                                             
      110    - **Atende:** RN-006, AMB-011, AMB-012
      111    - **Depende de:** T-002 · **paralela**
      112    - **Aceite:** `RN006_Copia_RecusadaCitandoAMantida`; `RN006_
           MantemAPrimeiraComNota`;
      113      `RN006_DescricaoDiferente_ContinuaDuplicata`;
      114      `RN006_CategoriaEFornecedor_ComparadosPadronizados` (`ALIM
           ENTACAO` × `alimentacao`;
      115      `Bistro Central` × `bistro-central`); `RN006_TresCopias_Ma
           ntemUma`
      116 -  - **Status:** em andamento (onda 1, agente em worktree própr
          -io)                                                           
      117 -  - **Commit:**                                               
      118 -                                                              
      116 +  - **Commit:** 383c17a                                       
      117  - [x] **T-011** — Extrai a quantidade de diárias da descrição
      118    - **Atende:** RN-008, AMB-010, AMB-019, AMB-022; plano 4.1 e
            DT-006
      119    - **Depende de:** T-002 · **paralela**
     ...
      121      `RN008_PrimeiraOcorrenciaValida`; `RN008_SemPadraoOuZero_V
           ale1`;
      122      `RN008_DecimalNumeroColadoOuPalavraMaior_Vale1`; `RN008_Ac
           imaDosDiasDoPeriodo_Vale1`;
      123      todos os exemplos da tabela da RN-008 como `[Theory]`
      124 +  - **Nota:** `0 noites e 2 diarias` vale 1 (vale a primeira o
          +corrência, e zero vira 1). A T-012 acrescenta o               
      125 +    método de dias de viagem à mesma classe `CalendarioViagem`
          + (parcial).                                                   
      126    - **Commit:** a558b06
      127  - [ ] **T-012** — Apura os dias de viagem
      128    - **Atende:** RN-009, AMB-006, AMB-007, AMB-009, AMB-018
     ...
      171 
      172  ## Fase 4 — Entrada, saída e CLI
      173 
      174 -- [ ] **T-004** — Lê e valida a solicitação                   
      174 +- [x] **T-004** — Lê e valida a solicitação                   
      175    - **Atende:** RN-012, spec 4.1
      176    - **Depende de:** T-002 · **paralela**
      177    - **Aceite:** `RN012_CampoAusente_CitaOCampo`; `RN012_TipoOu
           DataInvalidos_Rejeita`;
      178      `RN012_InicioDepoisDoFim_Rejeita`; `RN012_IdVazio_Rejeita`
           ; `RN012_IdRepetido_Rejeita`;
      179      `RN012_FornecedorVazio_Aceita`; `RN012_ListaVazia_Aceita`
      180 -  - **Status:** em andamento (onda 1, agente em worktree própr
          -io)                                                           
      181 -  - **Commit:**                                               
      182 -                                                              
      183 -- [ ] **T-005** — Escreve o resultado em JSON                 
     … +17 lines (ctrl+o to expand)
  ⎿  Created src\Reembolso.Cli\EscritorResultado.cs +120
        1 +using System.Globalization;                                   
        2 +using System.Text;                                            
        3 +using System.Text.Encodings.Web;                              
        4 +using System.Text.Json;                                       
        5 +using Reembolso.Core.Dominio;                                 
        6 +                                                              
        7 +namespace Reembolso.Cli;                                      
        8 +                                                              
        9 +/// <summary>Escreve o <see cref="Resultado"/> no JSON da spec
          + 4.2, determinístico e com acentos legíveis (DT-004).</summary
          +>                                                             
       10 +public static class EscritorResultado                         
       11 +{                                                             
       12 +    private static readonly UTF8Encoding Utf8SemBom = new(enco
          +derShouldEmitUTF8Identifier: false);                          
       13 +                                                              
       14 +    public static string Serializar(Resultado resultado)      
       15 +    {                                                         
       16 +        ArgumentNullException.ThrowIfNull(resultado);         
       17 +                                                              
       18 +        using var memoria = new MemoryStream();               
       19 +        Escrever(resultado, memoria);                         
       20 +        return Utf8SemBom.GetString(memoria.ToArray());       
       21 +    }                                                         
       22 +                                                              
       23 +    /// <summary>Escreve em UTF-8, sem BOM. A gravação segura 
          +em arquivo é da T-016.</summary>                              
       24 +    public static void Escrever(Resultado resultado, Stream de
          +stino)                                                        
       25 +    {                                                         
       26 +        ArgumentNullException.ThrowIfNull(resultado);         
       27 +        ArgumentNullException.ThrowIfNull(destino);           
       28 +                                                              
       29 +        var opcoes = new JsonWriterOptions                    
       30 +        {                                                     
       31 +            Indented = true,                                  
       32 +            IndentCharacter = ' ',                            
       33 +            IndentSize = 2,                                   
       34 +            NewLine = "\n",                                   
       35 +            Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscap
          +ing,                                                          
       36 +        };                                                    
       37 +                                                              
       38 +        using var json = new Utf8JsonWriter(destino, opcoes); 
       39 +        json.WriteStartObject();                              
       40 +                                                              
     … +80 lines (ctrl+o to expand)
  ⎿  Created src\Reembolso.Cli\LeitorSolicitacao.cs +175
        1 +using System.Globalization;                                   
        2 +using System.Text.Json;                                       
        3 +using Reembolso.Core.Dominio;                                 
        4 +                                                              
        5 +namespace Reembolso.Cli;                                      
        6 +                                                              
        7 +/// <summary>Lê e valida a solicitação (spec 4.1, RN-012). Qua
          +lquer problema vira <see cref="SolicitacaoInvalidaException"/>
          +.</summary>                                                   
        8 +public static class LeitorSolicitacao                         
        9 +{                                                             
       10 +    private const string FormatoData = "yyyy-MM-dd";          
       11 +                                                              
       12 +    public static Solicitacao LerArquivo(string caminho)      
       13 +    {                                                         
       14 +        string json;                                          
       15 +        try                                                   
       16 +        {                                                     
       17 +            json = File.ReadAllText(caminho);                 
       18 +        }                                                     
       19 +        catch (Exception e) when (e is IOException or Unauthor
          +izedAccessException or ArgumentException or NotSupportedExcept
          +ion)                                                          
       20 +        {                                                     
       21 +            throw new SolicitacaoInvalidaException($"Não foi p
+ossível ler o arquivo de entrada '{caminho}': {e.Message}", e)
+;  
 22 + }  
 23 +  
 24 + return Ler(json);  
 25 + }  
 26 +  
 27 + public static Solicitacao Ler(string json)  
 28 + {  
 29 + JsonDocument documento;  
 30 + try  
 31 + {  
 32 + documento = JsonDocument.Parse(json);  
 33 + }  
 34 + catch (JsonException e)  
 35 + {  
 36 + throw new SolicitacaoInvalidaException($"JSON malf
+ormado: {e.Message}", e);  
 37 + }  
 38 +  
 39 + using (documento)  
 40 + {  
 … +135 lines (ctrl+o to expand)
⎿  Created src\Reembolso.Cli\SolicitacaoInvalidaException.cs +15
1 +namespace Reembolso.Cli;  
 2 +  
 3 +/// <summary>Entrada ilegível ou que viola a RN-012; a CLI conv
+erte em código de saída 1.</summary>  
 4 +public sealed class SolicitacaoInvalidaException : Exception  
 5 +{  
 6 + public SolicitacaoInvalidaException(string message)  
 7 + : base(message)  
 8 + {  
 9 + }  
 10 +  
 11 + public SolicitacaoInvalidaException(string message, Excepti
+on innerException)  
 12 + : base(message, innerException)  
 13 + {  
 14 + }  
 15 +}  
 ⎿  Created src\Reembolso.Core\Regras\RegraDuplicata.cs +18
1 +using Reembolso.Core.Dominio;  
 2 +using Reembolso.Core.Justificativas;  
 3 +  
 4 +namespace Reembolso.Core.Regras;  
 5 +  
 6 +/// <summary>RN-006: recusa a cópia de uma despesa, citando a m
+antida.</summary>  
 7 +public sealed class RegraDuplicata : IRegraEliminatoria  
 8 +{  
 9 + public Eliminacao? Avaliar(DespesaNormalizada despesa, Cont
+extoAvaliacao contexto)  
 10 + {  
 11 + ArgumentNullException.ThrowIfNull(despesa);  
 12 + ArgumentNullException.ThrowIfNull(contexto);  
 13 +  
 14 + return contexto.DuplicatasMantidas.TryGetValue(despesa.
+Despesa.Id, out var idMantida)  
 15 + ? new Eliminacao(Status.Recusado, Motivo.Duplicata, + ModelosJustificativa.Duplicata(idMantida))  
 16 + : null;  
 17 + }  
 18 +}  
 ⎿  … +5 files changed
src\Reembolso.Core\ResolvedorDuplicatas.cs
tests\Reembolso.Tests\EscritorResultadoTests.cs
tests\Reembolso.Tests\LeitorSolicitacaoTests.cs
+2 more

› Message from general-purpose
T-013 está implementada e commitada. Os cinco testes de aceite passam, com os
nomes exatos do tasks.md.

- **Branch:** `worktree-agent-a42d8165bf86ca884`
- **Commit:** `387826a` — `feat(T-013): aplica o limite diário de alimentação
e transporte, com ampliação em viagem`, com o trailer `Co-Authored-By`.
- **Antes de codar:** o worktree estava em `f118ad2` e não tinha
  `CategoriasPolitica.cs`, que a task dá como existente. Ele está em `main`
  (commit `84428fc`, T-002). Fiz `git merge --ff-only main` na minha branch, sem
  commit de merge e sem tocar na `main`. Ao integrar esta branch, o histórico
  vem junto com `84428fc` e `9071446`.

**Arquivos novos**

- `src/Reembolso.Core/AplicadorLimites.cs`
- `tests/Reembolso.Tests/AplicadorLimitesDiariosTests.cs`

**Assinaturas públicas**

- `public sealed record DecisaoLimite(string Id, Status Status, Motivo Motivo,
decimal ValorReembolsavel, decimal LimiteAplicado, string Justificativa);`
- `public sealed class AplicadorLimites` com construtor
  `AplicadorLimites(Politica politica)`.
- `public IReadOnlyList<DecisaoLimite>
AplicarDiarios(IReadOnlyList<DespesaNormalizada> sobreviventes,
IReadOnlySet<DateOnly> diasDeViagem)`

A T-014 deve estender a mesma classe, como combinado. Nenhum contrato da T-002
foi alterado.

**Testes:** 16 novos (17 com os dois subtestes de aceite contados
separadamente não se aplica; são 16 métodos `[Fact]`).

- **Aceite (cinco):** `RN010_ValorNoLimite_Aprovado`,
  `RN010_VariosNoDia_ConsomeNaOrdem`, `RN010_LimiteEsgotado_Recusa`,
  `RN010_EmViagem_Amplia50`, `RN010_Sabado_MesmoLimite`.
- **Mais três casos de `LimiteEsgotado`:** com 2 itens (`d-001 e d-002`), com
  3 itens (`d-001, d-002 e d-003`) e sem citar quem não consumiu.
- **Transporte, ordem e datas:** transporte R$ 80 no limite, e em viagem com
  limite R$ 120 e texto ampliado. Ordem da entrada invertida, data fora da
  viagem sem ampliar, alimentação e transporte independentes, datas diferentes
  independentes e dias intercalados.
- **Hospedagem:** é ignorada nesta fase.

Os valores e textos esperados vêm da spec (4.2, 4.3 e seção 9):
`d-001`/`d-002` (72,50 e 38,00), `d-011` (33,33 com limite 90,00), `d-012` e o
exemplo `restavam R$ 20,00 após d-020`.

**Verificação**

- `dotnet build`: 0 avisos, 0 erros.
- `dotnet test`: suíte inteira verde, 105 aprovados e 0 falhas.
- `dotnet format --verify-no-changes`: saiu com 0, sem alterações.
- **Mutações:** troquei `valor <= restante` por `<` e os testes falharam.
  Forcei `emViagem = false` e dois testes falharam (`EmViagem_Amplia50` e
  `EmViagem_TransporteAte120`). Desfiz as duas.

**Comportamento que a spec não detalha:** `{ids}` e "restavam … após" citam só
os itens que pagaram mais que zero, como a task pediu. Não vi ambiguidade que
mude o resultado, então não tenho dúvida de spec a reportar.

O git avisou que LF vira CRLF nos dois arquivos novos; é só o aviso do
Windows, e o `dotnet format` não reclamou.

● Agent "T-013 Limite diário com ampliação" finished · 1m 43s

● T-013 é a última da onda 1 e já está integrada; vou liberar a onda 2 (T-012 e
T-014) pedindo aos agentes que façam git merge --ff-only main, pois vários
nasceram de uma base antiga. · summary

● Bash(integra() { t=$1; b=$2
        git cherry-pick $b >/dev/null || { echo "CONFLITO $t"; return 1; }…)
  ⎿  Updated specs\001-motor-reembolso\tasks.md +4 -4
      129    - **Depende de:** T-010, T-011 · **paralela com T-014**
      130    - **Aceite:** `RN009_DoCheckInAoCheckOut`; `RN009_HotelSemNo
           ta_ComprovaViagem`;
      131      `RN009_HotelForaDoPeriodo_NaoComprova`; `RN009_HotelDuplic
           ado_SoOMantidoComprova`
      132 +  - **Status:** em andamento (onda 2, agente em worktree própr
          +io)                                                           
      133    - **Commit:**
      134 
      134 -- [ ] **T-013** — Aplica o limite diário de alimentação e tran
          -sporte, com ampliação em viagem                               
      135 +- [x] **T-013** — Aplica o limite diário de alimentação e tran
          +sporte, com ampliação em viagem                               
      136    - **Atende:** RN-010, AMB-001, AMB-002, AMB-003, AMB-008, AM
           B-017
      137    - **Depende de:** T-002 · **paralela** (recebe os dias de vi
           agem prontos)
      138    - **Aceite:** `RN010_ValorNoLimite_Aprovado`; `RN010_VariosN
           oDia_ConsomeNaOrdem`;
      139      `RN010_LimiteEsgotado_Recusa`; `RN010_EmViagem_Amplia50`;
           `RN010_Sabado_MesmoLimite`
      139 -  - **Status:** em andamento (onda 1, agente em worktree própr
          -io)                                                           
      140 -  - **Commit:**                                               
      141 -                                                              
      140 +  - **Commit:** 6bea380                                       
      141  - [ ] **T-014** — Aplica o limite de hospedagem por diária
      142    - **Atende:** RN-011, AMB-003, AMB-008, AMB-010, AMB-021
      143    - **Depende de:** T-011, T-013 · **paralela com T-012**
      144    - **Aceite:** `RN011_LimitePorDiaria`; `RN011_ViagemNaoAmpli
           a`;
      145      `RN011_HospedagensNaoDividemLimite`; `RN011_LimiteAplicado
           _E250VezesDiarias`;
      146      `RN011_CheckInNoFimDoPeriodo_PagaDiariasInteiras`
      147 +  - **Status:** em andamento (onda 2, agente em worktree própr
          +io)                                                           
      148    - **Commit:**
      149 
      150  ## Fase 3 — Integração e casos de borda
  ⎿  Created src\Reembolso.Core\AplicadorLimites.cs +95
       1 +using Reembolso.Core.Dominio;                                  
       2 +using Reembolso.Core.Justificativas;                           
       3 +                                                               
       4 +namespace Reembolso.Core;                                      
       5 +                                                               
       6 +/// <summary>Decisão da fase de limite (RN-010 e RN-011) para u
         +m item que passou pelas regras eliminatórias.</summary>        
       7 +public sealed record DecisaoLimite(                            
       8 +    string Id,                                                 
       9 +    Status Status,                                             
      10 +    Motivo Motivo,                                             
      11 +    decimal ValorReembolsavel,                                 
      12 +    decimal LimiteAplicado,                                    
      13 +    string Justificativa);                                     
      14 +                                                               
      15 +/// <summary>Aplica os limites da política aos itens que sobrev
         +iveram às regras eliminatórias.</summary>                      
      16 +public sealed class AplicadorLimites                           
      17 +{                                                              
      18 +    private readonly Politica _politica;                       
      19 +                                                               
      20 +    public AplicadorLimites(Politica politica)                 
      21 +    {                                                          
      22 +        ArgumentNullException.ThrowIfNull(politica);           
      23 +        _politica = politica;                                  
      24 +    }                                                          
      25 +                                                               
      26 +    /// <summary>                                              
      27 +    /// RN-010: limite diário de alimentação e transporte urban
         +o, por data e categoria, consumido na                          
      28 +    /// ordem da entrada. <paramref name="sobreviventes"/> já p
         +assou pelas regras eliminatórias, e os                         
      29 +    /// itens de outras categorias (a hospedagem tem regra próp
         +ria) são ignorados aqui. Devolve uma                           
      30 +    /// decisão por item considerado, na mesma ordem relativa. 
      31 +    /// </summary>                                             
      32 +    public IReadOnlyList<DecisaoLimite> AplicarDiarios(        
      33 +        IReadOnlyList<DespesaNormalizada> sobreviventes,       
      34 +        IReadOnlySet<DateOnly> diasDeViagem)                   
      35 +    {                                                          
      36 +        ArgumentNullException.ThrowIfNull(sobreviventes);      
      37 +        ArgumentNullException.ThrowIfNull(diasDeViagem);       
      38 +                                                               
      39 +        var consumidoPorDia = new Dictionary<(DateOnly Data, Ca
         +tegoriaPolitica Categoria), List<(string Id, decimal Pago)>>();
      40 +        var decisoes = new List<DecisaoLimite>();              
     … +55 lines (ctrl+o to expand)
  ⎿  Created tests\Reembolso.Tests\AplicadorLimitesDiariosTests.cs +267
        1 +using Reembolso.Core;                                         
        2 +using Reembolso.Core.Dominio;                                 
        3 +                                                              
        4 +namespace Reembolso.Tests;                                    
        5 +                                                              
        6 +public class AplicadorLimitesDiariosTests                     
        7 +{                                                             
        8 +    private static readonly DateOnly Dia = new(2025, 7, 3);   
        9 +    private static readonly IReadOnlySet<DateOnly> SemViagem =
          + new HashSet<DateOnly>();                                     
       10 +                                                              
       11 +    private static DespesaNormalizada Item(                   
       12 +        string id, string categoria, decimal valor, DateOnly? 
          +data = null, int posicao = 0) =>                              
       13 +        new(                                                  
       14 +            new Despesa(id, data ?? Dia, categoria, "descrição
          +", "fornecedor", valor, true),                                
       15 +            categoria,                                        
       16 +            valor,                                            
       17 +            posicao);                                         
       18 +                                                              
       19 +    private static IReadOnlyList<DecisaoLimite> Aplicar(      
       20 +        IReadOnlyList<DespesaNormalizada> itens, IReadOnlySet<
          +DateOnly>? viagem = null) =>                                  
       21 +        new AplicadorLimites(Politica.V3).AplicarDiarios(itens
          +, viagem ?? SemViagem);                                       
       22 +                                                              
       23 +    [Fact]                                                    
       24 +    public void RN010_ValorNoLimite_Aprovado()                
       25 +    {                                                         
       26 +        var d = Assert.Single(Aplicar([Item("d-100", "alimenta
          +cao", 60.00m)]));                                             
       27 +                                                              
       28 +        Assert.Equal(Status.Aprovado, d.Status);              
       29 +        Assert.Equal(Motivo.DentroDoLimite, d.Motivo);        
       30 +        Assert.Equal(60.00m, d.ValorReembolsavel);            
       31 +        Assert.Equal(60.00m, d.LimiteAplicado);               
       32 +        Assert.Equal("Limite diário de alimentação é R$ 60,00; + valor dentro do limite.", d.Justificativa);  
 33 + }  
 34 +  
 35 + [Fact]  
 36 + public void RN010_ValorNoLimite_TransporteAprovado()  
 37 + {  
 38 + var d = Assert.Single(Aplicar([Item("d-101", "transpor
+te_urbano", 80.00m)]));  
 39 +  
 40 + Assert.Equal(Status.Aprovado, d.Status);  
 … +227 lines (ctrl+o to expand)

● 2 background agents launched (↓ to manage)
├ T-012 Dias de viagem
└ T-014 Limite de hospedagem

● A onda 1 está integrada e a onda 2 rodando.

Onda 1 — integrada: T-004, T-005, T-006, T-007, T-008, T-009, T-010, T-011 e
T-013, nesta ordem de integração. A suíte está em 266 testes verdes, com 0
avisos de build. Cada task tem um commit feat(T-NNN) e um docs(tasks): conclui
T-NNN com [x] e o hash no tasks.md.

Onda 2 — em andamento (marcadas "em andamento" no tasks.md):

- T-012 apura os dias de viagem.
- T-014 aplica o limite de hospedagem.

Quando as duas chegarem, integro e libero a T-015 (o motor, sequencial).
Depois vêm T-016 e T-018, e por fim T-017 e T-019.

- Status no tasks.md: só eu o edito, não os agentes. A regra 3 do próprio
  arquivo proíbe task paralela de editá-lo, e isso evita conflito de merge. O
  status fica sempre atualizado: "em andamento" ao lançar, [x] com hash ao
  integrar.
- Notas que registrei: T-004, T-005 e T-011 receberam uma Nota com as
  interpretações que os agentes tiveram de fazer. As principais:
  - competencia é aceita como qualquer texto.
  - id repetido é comparado de forma exata.
  - Valores saem como 60.0, como no exemplo da spec.
  - 0 noites e 2 diarias vale 1 diária.
- Contrato novo: antes de lançar, acrescentei CategoriasPolitica.Reconhecer em
  commit separado, anotado na T-002. T-008, T-013 e T-014 precisavam dele.
- Base antiga dos worktrees: vários worktrees nasceram de um commit antigo,
  sem esse contrato. Os agentes de T-008 e T-013 resolveram com git merge
  --ff-only main, e a integração por cherry-pick de um commit só ficou limpa.
  Nos agentes da onda 2 incluí esse passo desde o início.
- Sem decisão de spec: nenhum agente encontrou regra faltando, então não há
  decisão pendente nem entrada nova no DECISIONS.md.
- Pasta .claude/: ela aparece como não rastreada por causa dos worktrees. Não
  a commitei.

› Message from general-purpose
T-012 está pronta e commitada. Não encontrei dúvida de spec: RN-009, AMB-006,
AMB-007, AMB-009 e AMB-018 cobriram tudo.

- **Branch:** `worktree-agent-a0900eb1a1c6a1384`
- **Commit:** `ace00a7`, `feat(T-012): apura os dias de viagem a partir das
hospedagens (RN-009)`, com o trailer `Co-Authored-By`. Sem push e sem merge. O
  worktree está limpo.
- **Base:** `git merge --ff-only main` deu fast-forward até `5784931
docs(tasks): inicia onda 2 (T-012 e T-014)`. `CalendarioViagem.cs` e
  `ResolvedorDuplicatas.cs` existem.
- **Assinatura criada** em `src/Reembolso.Core/CalendarioViagem.cs`: `public
static IReadOnlySet<DateOnly>
ApurarDiasDeViagem(IReadOnlyList<DespesaNormalizada> despesas,
IReadOnlyDictionary<string, string> duplicatasMantidas, Periodo periodo)`.
  - `ExtrairDiarias` não foi alterado, e nenhum outro arquivo de código ou de
    spec foi tocado.
  - O método lança `ArgumentNullException` se algum argumento for nulo.
  - Conta só hospedagem com `ValorArredondado > 0`, com data dentro do período
    e que não seja chave de `duplicatasMantidas`.
  - Não exige nota fiscal.
  - Adiciona D..D+N, inclusive, e dias além de `fim` contam.
- **Testes:** 17 casos novos em
  `tests/Reembolso.Tests/CalendarioViagemDiasTests.cs`, contando cada linha de
  `[Theory]`.
  - Os 4 do Aceite estão com o nome exato: `RN009_DoCheckInAoCheckOut`,
    `RN009_HotelSemNota_ComprovaViagem`, `RN009_HotelForaDoPeriodo_NaoComprova`,
    `RN009_HotelDuplicado_SoOMantidoComprova`.
  - Os outros cobrem valor 0 e negativo, duas hospedagens que se unem,
    categoria não-hospedagem, lista vazia, check-in em 30/07 com 5 diárias (30/07
    a 04/08), check-in em `inicio` e em `fim`, e categoria com caixa e espaços.
  - O teste de duplicata monta o dicionário com
    `ResolvedorDuplicatas.Resolver`.
- **Mutações:** quebrei `<=` para `<` no laço de diárias, tirei o filtro de
  cópia, tirei o corte de `data > fim` e troquei `<= 0` por `< 0`. Cada uma fez
  os testes esperados falharem, e o código original foi restaurado.
- **Build / test / format:** `dotnet build` com 0 avisos e 0 erros. `dotnet
test` com 280 aprovados e 0 falhas (263 pré-existentes mais 17 novos). `dotnet
format --verify-no-changes` com saída 0.
- **Para a T-015:** chame `ApurarDiasDeViagem(normalizadas,
ResolvedorDuplicatas.Resolver(normalizadas), periodo)`.

● T-012 chegou. Integro agora e espero a T-014.

● Bash(integra() { t=$1; b=$2
        git cherry-pick $b >/dev/null || { echo "CONFLITO $t"; return 1; }…)
  ⎿  Updated specs\001-motor-reembolso\tasks.md +2 -4
      124    - **Nota:** `0 noites e 2 diarias` vale 1 (vale a primeira o
           corrência, e zero vira 1). A T-012 acrescenta o
      125      método de dias de viagem à mesma classe `CalendarioViagem`
            (parcial).
      126    - **Commit:** a558b06
      127 -- [ ] **T-012** — Apura os dias de viagem                     
      127 +- [x] **T-012** — Apura os dias de viagem                     
      128    - **Atende:** RN-009, AMB-006, AMB-007, AMB-009, AMB-018
      129    - **Depende de:** T-010, T-011 · **paralela com T-014**
      130    - **Aceite:** `RN009_DoCheckInAoCheckOut`; `RN009_HotelSemNo
           ta_ComprovaViagem`;
      131      `RN009_HotelForaDoPeriodo_NaoComprova`; `RN009_HotelDuplic
           ado_SoOMantidoComprova`
      132 -  - **Status:** em andamento (onda 2, agente em worktree própr
          -io)                                                           
      133 -  - **Commit:**                                               
      134 -                                                              
      132 +  - **Commit:** 295c666                                       
      133  - [x] **T-013** — Aplica o limite diário de alimentação e tran
           sporte, com ampliação em viagem
      134    - **Atende:** RN-010, AMB-001, AMB-002, AMB-003, AMB-008, AM
           B-017
      135    - **Depende de:** T-002 · **paralela** (recebe os dias de vi
           agem prontos)
  ⎿  Updated src\Reembolso.Core\CalendarioViagem.cs +41
      37          return diarias;
      38      }
      39 
      40 +    /// <summary>                                              
      41 +    /// Apura os dias de viagem (RN-009): para cada hospedagem 
         +com valor positivo, data dentro do período                     
      42 +    /// e que não seja cópia (RN-006), as datas de D até D+N in
         +clusive (check-in ao check-out), com N                         
      43 +    /// vindo de <see cref="ExtrairDiarias"/>. A falta de nota 
         +fiscal não impede a comprovação (AMB-009);                     
      44 +    /// o check-out pode passar de <c>fim</c> do período.      
      45 +    /// </summary>                                             
      46 +    /// <param name="despesas">Despesas normalizadas (RN-001 e 
         +RN-002).</param>                                               
      47 +    /// <param name="duplicatasMantidas">Resultado de <see cref
         +="ResolvedorDuplicatas.Resolver"/>: id da cópia → id da mantida
         +.</param>                                                      
      48 +    /// <param name="periodo">Período de apuração.</param>     
      49 +    public static IReadOnlySet<DateOnly> ApurarDiasDeViagem(   
      50 +        IReadOnlyList<DespesaNormalizada> despesas,            
      51 +        IReadOnlyDictionary<string, string> duplicatasMantidas,
      52 +        Periodo periodo)                                       
      53 +    {                                                          
      54 +        ArgumentNullException.ThrowIfNull(despesas);           
      55 +        ArgumentNullException.ThrowIfNull(duplicatasMantidas); 
      56 +        ArgumentNullException.ThrowIfNull(periodo);            
      57 +                                                               
      58 +        var dias = new HashSet<DateOnly>();                    
      59 +        foreach (var item in despesas)                         
      60 +        {                                                      
      61 +            var data = item.Despesa.Data;                      
      62 +            if (CategoriasPolitica.Reconhecer(item.CategoriaPad
         +ronizada) != CategoriaPolitica.Hospedagem                      
      63 +                || item.ValorArredondado <= 0                  
      64 +                || data < periodo.Inicio                       
      65 +                || data > periodo.Fim                          
      66 +                || duplicatasMantidas.ContainsKey(item.Despesa.
         +Id))                                                           
      67 +            {                                                  
      68 +                continue;                                      
      69 +            }                                                  
      70 +                                                               
      71 +            var diarias = ExtrairDiarias(item.Despesa.Descricao
         +, periodo);                                                    
      72 +            for (var deslocamento = 0; deslocamento <= diarias;
         + deslocamento++)                                               
      73 +            {                                                  
      74 +                dias.Add(data.AddDays(deslocamento));          
      75 +            }                                                  
      76 +        }                                                      
     … +7 lines (ctrl+o to expand)
  ⎿  Created tests\Reembolso.Tests\CalendarioViagemDiasTests.cs +147
        1 +using Reembolso.Core;                                         
        2 +using Reembolso.Core.Dominio;                                 
        3 +                                                              
        4 +namespace Reembolso.Tests;                                    
        5 +                                                              
        6 +public class CalendarioViagemDiasTests                        
        7 +{                                                             
        8 +    // Período de julho/2026, o mesmo do exemplo da spec (d-01
          +0 em 14/07).                                                  
        9 +    private static readonly Periodo Julho = new("2026-07", new
          + DateOnly(2026, 7, 1), new DateOnly(2026, 7, 31));            
       10 +                                                              
       11 +    private static DespesaNormalizada Item(                   
       12 +        string id,                                            
       13 +        int posicao,                                          
       14 +        DateOnly data,                                        
       15 +        string descricao,                                     
       16 +        decimal valor = 800.00m,                              
       17 +        bool nota = true,                                     
       18 +        string categoria = "hospedagem",                      
       19 +        string fornecedor = "Hotel Centro") =>                
       20 +        Normalizador.Normalizar(new Despesa(id, data, categori
          +a, descricao, fornecedor, valor, nota), posicao);             
       21 +                                                              
       22 +    private static IReadOnlySet<DateOnly> Apurar(params Despes
          +aNormalizada[] despesas) =>                                   
       23 +        CalendarioViagem.ApurarDiasDeViagem(despesas, Resolved
          +orDuplicatas.Resolver(despesas), Julho);                      
       24 +                                                              
       25 +    private static DateOnly Dia(int dia, int mes = 7, int ano 
          += 2026) => new(ano, mes, dia);                                
       26 +                                                              
       27 +    [Fact]                                                    
       28 +    public void RN009_DoCheckInAoCheckOut()                   
       29 +    {                                                         
       30 +        // Aceite da RN-009: d-010 (14/07, 2 diárias) → 14, 15
          + e 16/07; 17/07 não é dia de viagem.                          
       31 +        var dias = Apurar(Item("d-010", 0, Dia(14), "Hotel Rio
          + - 2 diarias"));                                              
       32 +                                                              
       33 +        Assert.Equal(new HashSet<DateOnly> { Dia(14), Dia(15),
          + Dia(16) }, dias);                                            
       34 +        Assert.DoesNotContain(Dia(17), dias);                 
       35 +    }                                                         
       36 +                                                              
       37 +    [Fact]                                                    
       38 +    public void RN009_HotelSemNota_ComprovaViagem()           
       39 +    {                                                         
       40 +        // d-013: hospedagem de R$ 690,00 sem nota fiscal (AMB
+-009).  
 … +107 lines (ctrl+o to expand)

● Agent "T-012 Dias de viagem" finished · 1m 18s

› Message from general-purpose
T-014 concluída: um commit, sem push e sem merge.

- **Branch:** `worktree-agent-af67b6d37624ccf28`
- **Commit:** `aeb0a3a` — `feat(T-014): aplica o limite de hospedagem por
diária`, com o trailer `Co-Authored-By`. A árvore está limpa.
- **Base:** o `git merge --ff-only main` funcionou. O histórico tem
  `docs(tasks): inicia onda 2 (T-012 e T-014)`, e `AplicadorLimites.cs` e
  `CalendarioViagem.cs` existiam.
- **Assinatura pública criada:** `public IReadOnlyList<DecisaoLimite>
AplicarHospedagem(IReadOnlyList<DespesaNormalizada> sobreviventes, Periodo
periodo)` em `AplicadorLimites`.
- **Comportamento:**
  - Considera só hospedagem e mantém a ordem recebida. As outras categorias
    são ignoradas.
  - O limite é `Politica.LimitePorDiariaHospedagem ×
CalendarioViagem.ExtrairDiarias(...)`, sem literal 250.
  - Valor dentro do limite dá `Aprovado`/`DentroDoLimite` e paga o valor.
    Valor acima dá `Parcial`/`LimiteExcedido` e paga o limite. Não há
    `LimiteEsgotado`.
  - Os textos vêm de `ModelosJustificativa.DentroDoLimiteHospedagem` e
    `LimiteExcedidoHospedagem`.
  - `AplicarDiarios` e `DecisaoLimite` ficaram intactos. Mudei só
    `AplicadorLimites.cs`, mais o arquivo de teste novo.
- **Testes novos:** 12 métodos, 15 casos contando as 4 linhas do `Theory`, em
  `tests/Reembolso.Tests/AplicadorLimitesHospedagemTests.cs`. A suíte passou de
  266 para 281.
  - Os cinco nomes do Aceite existem: `RN011_LimitePorDiaria`,
    `RN011_ViagemNaoAmplia`, `RN011_HospedagensNaoDividemLimite`,
    `RN011_LimiteAplicado_E250VezesDiarias` e
    `RN011_CheckInNoFimDoPeriodo_PagaDiariasInteiras`.
  - `d-010` (R$ 480,00, 2 diárias) paga 480,00 com `limite_aplicado` 500,00 e
    o texto da spec.
  - R$ 600,00 com 2 diárias paga 500,00 como parcial, com o texto do
    excedente.
  - Check-in em 30/07 com 5 diárias e R$ 1.250,00 fica aprovado, com limite
    1.250,00.
  - "99999999 noites" com R$ 300,00 vale 1 diária e paga 250,00 como parcial.
  - Sem indicação de diárias vale 1 diária.
  - Duas hospedagens no mesmo dia não dividem o limite.
  - `AplicarDiarios` com uma hospedagem e dias de viagem devolve vazio, e
    `AplicarHospedagem` continua pagando 500,00.
- **Mutação:** troquei `porDiaria * diarias` por `porDiaria`. 9 testes
  falharam. Desfiz a troca e voltou tudo ao verde.
- **Build, test e format:** `dotnet build` sem avisos e sem erros. `dotnet
test` passou com 281 de 281, 0 falhas. `dotnet format --verify-no-changes`
  saiu com código 0.
- **Dúvida de spec:** nenhuma. Um ponto de atenção para a T-015: o "período"
  que a RN-008 usa para limitar as diárias é o período inteiro (`inicio` a
  `fim`), não o que sobra depois do check-in. Por isso o caso "check-in 30/07
  com 5 diárias" só vale 5 se o período for o mês todo (01/07 a 31/07). O teste
  usa esse período, e a T-015 deve passar o `Periodo` da solicitação.

● Agent "T-014 Limite de hospedagem" finished · 1m 22s

● T-014 chegou. Integro e faço a T-015 (o motor, sequencial) eu mesmo, já que
depende de juntar todas as APIs que acabei de integrar.

● Bash(integra() { t=$1; b=$2
        git cherry-pick $b >/dev/null || { echo "CONFLITO $t"; return 1; }…)
  ⎿  Updated src\Reembolso.Core\AplicadorLimites.cs +39
       92 
       93          return decisoes;
       94      }
       95 +                                                              
       96 +    /// <summary>                                             
       97 +    /// RN-011: limite de hospedagem por despesa, igual a <see
          + cref="Politica.LimitePorDiariaHospedagem"/>                  
       98 +    /// vezes as diárias lidas da descrição (RN-008). Cada hos
          +pedagem tem limite próprio, sem dividir com                   
       99 +    /// outras, e a viagem não o amplia. Itens de outras categ
          +orias são ignorados aqui. Devolve uma                         
      100 +    /// decisão por hospedagem, na ordem recebida; o excedente
          + é cortado e nunca há limite esgotado.                        
      101 +    /// </summary>                                            
      102 +    public IReadOnlyList<DecisaoLimite> AplicarHospedagem(    
      103 +        IReadOnlyList<DespesaNormalizada> sobreviventes,      
      104 +        Periodo periodo)                                      
      105 +    {                                                         
      106 +        ArgumentNullException.ThrowIfNull(sobreviventes);     
      107 +        ArgumentNullException.ThrowIfNull(periodo);           
      108 +                                                              
      109 +        var decisoes = new List<DecisaoLimite>();             
      110 +                                                              
      111 +        foreach (var item in sobreviventes)                   
      112 +        {                                                     
      113 +            if (CategoriasPolitica.Reconhecer(item.CategoriaPa
          +dronizada) != CategoriaPolitica.Hospedagem)                   
      114 +            {                                                 
      115 +                continue;                                     
      116 +            }                                                 
      117 +                                                              
      118 +            var porDiaria = _politica.LimitePorDiariaHospedage
          +m;                                                            
      119 +            var diarias = CalendarioViagem.ExtrairDiarias(item
          +.Despesa.Descricao, periodo);                                 
      120 +            var limite = porDiaria * diarias;                 
      121 +            var valor = item.ValorArredondado;                
      122 +                                                              
      123 +            decisoes.Add(valor <= limite                      
      124 +                ? new DecisaoLimite(                          
      125 +                    item.Despesa.Id, Status.Aprovado, Motivo.D
          +entroDoLimite, valor, limite,                                 
      126 +                    ModelosJustificativa.DentroDoLimiteHospeda
          +gem(limite, diarias, porDiaria))                              
      127 +                : new DecisaoLimite(                          
      128 +                    item.Despesa.Id, Status.Parcial, Motivo.Li
          +miteExcedido, limite, limite,                                 
      129 +                    ModelosJustificativa.LimiteExcedidoHospeda
          +gem(limite, diarias, porDiaria, valor - limite)));            
      130 +        }                                                     
      131 +                                                              
     … +3 lines (ctrl+o to expand)
  ⎿  Created tests\Reembolso.Tests\AplicadorLimitesHospedagemTests.cs +189
        1 +using Reembolso.Core;                                         
        2 +using Reembolso.Core.Dominio;                                 
        3 +                                                              
        4 +namespace Reembolso.Tests;                                    
        5 +                                                              
        6 +public class AplicadorLimitesHospedagemTests                  
        7 +{                                                             
        8 +    private static readonly Periodo Julho = new("2025-07", new
          + DateOnly(2025, 7, 1), new DateOnly(2025, 7, 31));            
        9 +    private static readonly DateOnly CheckIn = new(2025, 7, 14
          +);                                                            
       10 +                                                              
       11 +    private static DespesaNormalizada Hospedagem(             
       12 +        string id, decimal valor, string descricao, DateOnly? 
          +data = null, int posicao = 0) =>                              
       13 +        new(                                                  
       14 +            new Despesa(id, data ?? CheckIn, "hospedagem", des
          +cricao, "Hotel", valor, true),                                
       15 +            "hospedagem",                                     
       16 +            valor,                                            
       17 +            posicao);                                         
       18 +                                                              
       19 +    private static IReadOnlyList<DecisaoLimite> Aplicar(      
       20 +        IReadOnlyList<DespesaNormalizada> itens, Periodo? peri
          +odo = null) =>                                                
       21 +        new AplicadorLimites(Politica.V3).AplicarHospedagem(it
          +ens, periodo ?? Julho);                                       
       22 +                                                              
       23 +    [Fact]                                                    
       24 +    public void RN011_LimitePorDiaria()                       
       25 +    {                                                         
       26 +        var d = Assert.Single(Aplicar([Hospedagem("d-010", 480
          +.00m, "Hotel Rio - 2 diarias")]));                            
       27 +                                                              
       28 +        Assert.Equal("d-010", d.Id);                          
       29 +        Assert.Equal(Status.Aprovado, d.Status);              
       30 +        Assert.Equal(Motivo.DentroDoLimite, d.Motivo);        
       31 +        Assert.Equal(480.00m, d.ValorReembolsavel);           
       32 +        Assert.Equal(500.00m, d.LimiteAplicado);              
       33 +        Assert.Equal(                                         
       34 +            "Limite de hospedagem é R$ 500,00 (2 diárias × R$
+250,00); valor dentro do limite.",  
 35 + d.Justificativa);  
 36 + }  
 37 +  
 38 + [Fact]  
 39 + public void RN011_LimitePorDiaria_ValorExatamenteNoLimiteE
+Aprovado()  
 40 + {  
 … +149 lines (ctrl+o to expand)
⎿  Updated specs\001-motor-reembolso\tasks.md +3 -4
136 - **Aceite:** `RN010_ValorNoLimite_Aprovado`; `RN010_VariosN
           oDia_ConsomeNaOrdem`;
137 `RN010_LimiteEsgotado_Recusa`; `RN010_EmViagem_Amplia50`;
`RN010_Sabado_MesmoLimite`
138 - **Commit:** 6bea380
139 -- [ ] **T-014** — Aplica o limite de hospedagem por diária  
 139 +- [x] **T-014** — Aplica o limite de hospedagem por diária  
 140 - **Atende:** RN-011, AMB-003, AMB-008, AMB-010, AMB-021
141 - **Depende de:** T-011, T-013 · **paralela com T-012**
142 - **Aceite:** `RN011_LimitePorDiaria`; `RN011_ViagemNaoAmpli
           a`;
143 `RN011_HospedagensNaoDividemLimite`; `RN011_LimiteAplicado
           _E250VezesDiarias`;
144 `RN011_CheckInNoFimDoPeriodo_PagaDiariasInteiras`
145 - - **Status:** em andamento (onda 2, agente em worktree própr
-io)  
 146 - - **Commit:**  
 147 -  
 145 + - **Commit:** 96a92ec  
 146 ## Fase 3 — Integração e casos de borda
147
148 - [ ] **T-015** — Motor: orquestra as regras na ordem da spec
e calcula o resumo
...
150 - **Depende de:** T-003, T-006 a T-014 · **sequencial**
151 - **Aceite:** `Motor_PrimeiraRegraQueRecusaDefineOMotivo`; `
           Motor_ResumoSomaSemDiferenca`;
152 `Motor_ItensNaOrdemDaEntrada`
153 + - **Status:** em andamento (integração, feita pelo coordenad
+or)  
 154 - **Commit:**
155
156 - [ ] **T-018** — Testa os casos de borda que envolvem mais de
uma regra

● Agora escrevo o motor e seus testes, usando o exemplo da spec para os valores
esperados.

● Write(src\Reembolso.Core\Motor.cs)
⎿  Wrote 121 lines to src\Reembolso.Core\Motor.cs
1 using Reembolso.Core.Dominio;
2 using Reembolso.Core.Regras;
3
4 namespace Reembolso.Core;
5
6 /// <summary>
7 /// Orquestra as regras na ordem da spec, seção 8: padroniza (RN
-001, RN-002), descarta cópias (RN-006),
8 /// apura os dias de viagem (RN-008, RN-009), aplica as regras e
liminatórias em sequência (RN-003 a RN-007)
… +113 lines (ctrl+o to expand)

● Write(tests\Reembolso.Tests\MotorTests.cs)
⎿  Wrote 139 lines to tests\Reembolso.Tests\MotorTests.cs
1 using Reembolso.Core;
2 using Reembolso.Core.Dominio;
3
4 namespace Reembolso.Tests;
5
6 public class MotorTests
7 {
8 private static readonly Periodo Julho = new("2026-07", new D
ateOnly(2026, 7, 1), new DateOnly(2026, 7, 31));
9
… +130 lines (ctrl+o to expand)

● Percebi um erro no meu teste: transporte sozinho não é categoria da política
(transporte_urbano é). Corrijo antes de rodar.

● Bash(sed -i 's/"transporte", 150m/"transporte urbano", 150m/; s/"transporte",
100.01m/"transporte urbano", 100.01m/' tests/Reembolso.Tests/MotorTests.cs
&& grep -n '…)
⎿  Updated tests\Reembolso.Tests\MotorTests.cs +3 -3
36 Despesa("c", "2026-07-05", "coworking", 150m, nota:
false),
37 Despesa("d", "2026-07-05", "coworking", 150m, nota:
false),
38 // a mantida (primeira, sem nota nenhuma) cai em no
ta; a cópia cai antes, em duplicata
39 - Despesa("e", "2026-07-06", "transporte", 150m, nota
-: false, fornecedor: "Taxi"),  
 40 - Despesa("f", "2026-07-06", "transporte", 150m, nota
-: false, fornecedor: "Taxi"));  
 39 + Despesa("e", "2026-07-06", "transporte urbano", 150
+m, nota: false, fornecedor: "Taxi"),  
 40 + Despesa("f", "2026-07-06", "transporte urbano", 150
+m, nota: false, fornecedor: "Taxi"));  
 41
42 var motivos = resultado.Itens.ToDictionary(item => item
.Id, item => item.Motivo);
43
...
52 [Fact]
53 public void Motor_PrimeiraRegraQueRecusaDefineOMotivo_ItemE
liminadoNaoTemLimiteAplicado()
54 {
55 - var resultado = Calcular(Despesa("d-004", "2026-07-03", - "transporte", 100.01m, nota: false));  
 55 + var resultado = Calcular(Despesa("d-004", "2026-07-03", + "transporte urbano", 100.01m, nota: false));  
 56
57 var item = Assert.Single(resultado.Itens);
58 Assert.Equal(Status.Recusado, item.Status);

● Os 302 testes passam, mas o dotnet format reprova a indentação do meu arquivo
de teste. Rodo o dotnet format para corrigir e confiro o resultado.

● Bash(dotnet format >/dev/null 2>&1; dotnet format --verify-no-changes; echo
format=$?; sed -n 26,42p tests/Reembolso.Tests/MotorTests.cs; git status
--short | grep -…)
⎿  Updated tests\Reembolso.Tests\MotorTests.cs +8 -8
27 [Fact]
28 public void Motor_PrimeiraRegraQueRecusaDefineOMotivo()
29 {
30 - var resultado = Calcular(  
 31 - // valor não positivo vem antes de fora do período
-e de categoria fora da política  
 32 - Despesa("a", "2026-04-15", "coworking", -10m),  
 33 - // fora do período vem antes de categoria fora da p
-olítica  
 34 - Despesa("b", "2026-04-15", "coworking", 89m),  
 35 - // categoria fora da política vem antes de duplicat
-a e de nota  
 30 + var resultado = Calcular(  
 31 + // valor não positivo vem antes de fora do período
+e de categoria fora da política  
 32 + Despesa("a", "2026-04-15", "coworking", -10m),  
 33 + // fora do período vem antes de categoria fora da p
+olítica  
 34 + Despesa("b", "2026-04-15", "coworking", 89m),  
 35 + // categoria fora da política vem antes de duplicat
+a e de nota  
 36 Despesa("c", "2026-07-05", "coworking", 150m, nota:
false),
37 - Despesa("d", "2026-07-05", "coworking", 150m, nota: - false),  
 38 - // a mantida (primeira, sem nota nenhuma) cai em no
-ta; a cópia cai antes, em duplicata  
 37 + Despesa("d", "2026-07-05", "coworking", 150m, nota: + false),  
 38 + // a mantida (primeira, sem nota nenhuma) cai em no
+ta; a cópia cai antes, em duplicata  
 39 Despesa("e", "2026-07-06", "transporte urbano", 150
m, nota: false, fornecedor: "Taxi"),
40 Despesa("f", "2026-07-06", "transporte urbano", 150
m, nota: false, fornecedor: "Taxi"));
41

● Formatação corrigida. Falta a mutação: troco a ordem de duas regras no motor
para provar que o teste de ordem pega o erro.

Ran 1 shell command (ctrl+o to expand)
● O primeiro dotnet test da mutação não imprimiu nada que meu grep reconhecesse.
Repito mostrando o resumo completo, para ter certeza de que o teste falhou.

Ran 1 shell command (ctrl+o to expand)

● A mutação derruba o teste de ordem e o código restaurado volta a 302 verdes.
Commito a T-015 e marco no tasks.md.

● Bash(git add src/Reembolso.Core/Motor.cs tests/Reembolso.Tests/MotorTests.cs
&& git commit -q -m "feat(T-015): motor orquestra as regras na ordem da
spec e calcula o…)
⎿  Updated specs\001-motor-reembolso\tasks.md +4 -4
145 - **Commit:** 96a92ec
146 ## Fase 3 — Integração e casos de borda
147
148 -- [ ] **T-015** — Motor: orquestra as regras na ordem da spec
-e calcula o resumo  
 148 +- [x] **T-015** — Motor: orquestra as regras na ordem da spec
+e calcula o resumo  
 149 - **Atende:** spec seções 4.2 e 8; RN-001 a RN-011
150 - **Depende de:** T-003, T-006 a T-014 · **sequencial**
151 - **Aceite:** `Motor_PrimeiraRegraQueRecusaDefineOMotivo`; `
           Motor_ResumoSomaSemDiferenca`;
152 `Motor_ItensNaOrdemDaEntrada`
153 - - **Status:** em andamento (integração, feita pelo coordenad
-or)  
 154 - - **Commit:**  
 155 -  
 153 + - **Commit:** 7bf7ed5  
 154 - [ ] **T-018** — Testa os casos de borda que envolvem mais de
uma regra
155 - **Atende:** spec seção 7; RN-001 a RN-012
156 - **Depende de:** T-015 · **paralela com T-016**
...
162 `RN006_TresCopias_UmaPagaDuasCitamAMesma`;
163 `RN004_RN011_HospedagemTerminaAposPeriodo_PagaInteira`;
164 `RN008_EscritasVariadasDeDiarias_2_3_1_1`
165 + - **Status:** em andamento (onda 4, agente em worktree própr
+io)  
 166 - **Commit:**
167
168 ## Fase 4 — Entrada, saída e CLI
...
189 - **Depende de:** T-004, T-005, T-015 · **paralela com T-018
**
190 - **Aceite:** `Cli_EntradaValida_GravaECodigo0`; `RN012_Entr
           adaInvalida_NaoGravaECodigo1`;
191 `Cli_UsoIncorreto_Codigo2`
192 + - **Status:** em andamento (onda 4, agente em worktree própr
+io)  
 193 - **Commit:**
194
195 - [ ] **T-017** — Teste de ponta a ponta com o arquivo de exem
plo

● Motor integrado (T-015 [x], 302 testes). Lanço a onda 4: T-016 (comando
calcular) e T-018 (casos de borda), em paralelo.

● 2 background agents launched (↓ to manage)
├ T-016 Comando calcular na CLI
└ T-018 Casos de borda multi-regra

● A T-015 está integrada ([x], 302 testes verdes, mutação na ordem das regras
pegou o erro). T-016 e T-018 estão rodando em paralelo. Quando chegarem,
integro e libero a onda 5, com T-017 (ponta a ponta) e T-019 (README e
CLAUDE.md).

› Message from general-purpose
T-016 concluída e commitada.

- **Branch:** `worktree-agent-a3c9ed717d9efd20b`
- **Commit:** `b9f5ed5` — `feat(T-016): comando calcular com códigos de saída
e gravação segura`, com o trailer pedido. Não houve push nem merge.
- **Worktree:** o `git merge --ff-only main` funcionou. `feat(T-015)` estava
  no histórico e `Motor.cs`, `LeitorSolicitacao.cs` e `EscritorResultado.cs`
  existiam.

**Arquivos**

- `src/Reembolso.Cli/Program.cs`: editado, agora só `return
ComandoCalcular.Executar(args, Console.Out, Console.Error);`.
- `src/Reembolso.Cli/ComandoCalcular.cs`: novo.
- `tests/Reembolso.Tests/ComandoCalcularTests.cs`: novo.
- Não toquei em `tasks.md`, `spec.md`, `plan.md`, no `Core`, em
  `LeitorSolicitacao` nem em `EscritorResultado`. O README e o `CLAUDE.md`
  também ficaram de fora.

**Assinaturas públicas**

- `public static class ComandoCalcular`
- `public static int Executar(string[] args, TextWriter saida, TextWriter
erro)`
- Constantes `Sucesso = 0`, `EntradaInvalida = 1` e `UsoIncorreto = 2`.

**Comportamento**

- **Argumentos:** leitura manual de `calcular --input <arq> --output <arq>`,
  em qualquer ordem. Sem pacote externo.
- **Código 2:** sem subcomando, subcomando diferente de `calcular`, falta
  `--input` ou `--output`, opção desconhecida, opção sem valor, ou opção
  repetida. A mensagem sai em `stderr` com a linha `Uso: ...`.
- **Código 1:** `SolicitacaoInvalidaException`, arquivo de entrada inexistente
  ou falha ao gravar. `stderr` cita o problema e nada é gravado em `--output`.
  Um `--output` que já existia continua com o conteúdo antigo.
- **Código 0:** resultado gravado, e `stdout` diz `Resultado gravado em
'...'`.
- **Gravação segura (DT-005):** o temporário fica na mesma pasta do destino
  (`.nome.<guid>.tmp`, aberto com `CreateNew`) e usa
  `EscritorResultado.Escrever`, em UTF-8 sem BOM. Depois do `Flush(true)` vem o
  `File.Move(overwrite: true)`. Se falhar, o `finally` apaga o temporário e o
  código é 1.
- **Determinismo:** não usei relógio nem cultura da máquina.

**Testes**

- **Quantidade:** 13 novos. A suíte foi de 302 para 315.
- **Nomes do Aceite:** `Cli_EntradaValida_GravaECodigo0`,
  `RN012_EntradaInvalida_NaoGravaECodigo1` e `Cli_UsoIncorreto_Codigo2`. O
  último cobre os 9 usos incorretos, e cada um confere que nenhum arquivo foi
  criado.
- **Extras:**
  - exemplo da spec com `total_reembolsavel` 815.43;
  - UTF-8 sem BOM;
  - ordem invertida dos parâmetros;
  - bytes idênticos em duas execuções;
  - saída pré-existente substituída no sucesso;
  - saída pré-existente intacta na entrada inválida;
  - JSON malformado;
  - entrada inexistente;
  - falha na gravação (`--output` é uma pasta) sem `.tmp` sobrando;
  - pasta de saída inexistente.
- **Mutações:** tirar o `finally` de limpeza do temporário derrubou
  `Cli_FalhaNaGravacao_Codigo1SemTemporarioSobrando`. Gravar o arquivo na
  entrada inválida derrubou 4 testes. As duas foram desfeitas.

**Verificação**

- `dotnet build`: 0 avisos, 0 erros.
- `dotnet test`: 315 aprovados, 0 falhas.
- `dotnet format --verify-no-changes`: ok.
- **Execução real:** `dotnet run --project src/Reembolso.Cli -- calcular
--input exemplos/despesas-exemplo.json --output <tmp fora do repo>` devolveu
  código 0. O resumo veio com `total_solicitado` 1861.84, `total_reembolsavel`
  **815.43** e `total_nao_reembolsavel` 1046.41. Apaguei o arquivo gerado e a
  árvore ficou limpa.

**Dúvidas de spec**

- A spec não diz o que fazer com opção repetida (`--input` duas vezes) nem com
  valor começando por `--`. Tratei os dois como uso incorreto (código 2).
- A falha de gravação também retorna 1, como você pediu. A spec seção 4 só
  nomeia 0 e 1 para entrada inválida, então vale conferir se o texto cobre esse
  caso.

● T-016 chegou. Integro e libero já a onda 5, porque T-017 e T-019 dependem só
da T-016. Antes confiro o README atual para briefar a T-019 direito.

● Bash(integra() { t=$1; b=$2
        git cherry-pick $b >/dev/null || { echo "CONFLITO $t"; return 1; }…)
  ⎿  Updated specs\001-motor-reembolso\tasks.md +7 -4
      184    - **Nota:** valores saem com 1 a 2 casas (`60.0`, `110.5`),
           como no exemplo da spec 4.2; a T-017 deve comparar
      185      números, não texto.
      186    - **Commit:** 37483b8
      187 -- [ ] **T-016** — Comando `calcular`, códigos de saída e grava
          -ção segura                                                    
      187 +- [x] **T-016** — Comando `calcular`, códigos de saída e grava
          +ção segura                                                    
      188    - **Atende:** spec seção 4; RN-012; plano DT-005
      189    - **Depende de:** T-004, T-005, T-015 · **paralela com T-018
           **
      190    - **Aceite:** `Cli_EntradaValida_GravaECodigo0`; `RN012_Entr
           adaInvalida_NaoGravaECodigo1`;
      191      `Cli_UsoIncorreto_Codigo2`
      192 -  - **Status:** em andamento (onda 4, agente em worktree própr
          -io)                                                           
      193 -  - **Commit:**                                               
      194 -                                                              
      192 +  - **Nota:** falha ao gravar o resultado (pasta inexistente, 
          +destino impedido) também sai com código 1; opção              
      193 +    repetida ou valor começando por `--` é uso incorreto (códi
          +go 2). A spec e o DT-005 não dizem isso; registrar no         
      194 +    README.                                                   
      195 +  - **Commit:** 4811531                                       
      196  - [ ] **T-017** — Teste de ponta a ponta com o arquivo de exem
           plo
      197    - **Atende:** spec seção 9
      198    - **Depende de:** T-016 · **paralela com T-019**
      199    - **Aceite:** `Exemplo_ItensETotais_ConformeSecao9` (14 iten
           s, reembolsável R$ 815,43, com `em_viagem` e
200 `limite_aplicado` de cada item); `Exemplo_Justificativas_D
           001eD002_TextoDaSpec` (seção 4.2);
201 `Exemplo_DuasExecucoes_MesmaSaida`. Esperados copiados da
spec, nunca da saída do sistema.
202 + - **Status:** em andamento (onda 5, agente em worktree própr
+io)  
 203 - **Commit:**
204
205 - [ ] **T-019** — README (como rodar e testar) e `CLAUDE.md` a
pontando para o `plan.md`
...
207 - **Depende de:** T-016 · **paralela com T-017**
208 - **Aceite:** seguir o README num clone limpo gera o resulta
do do exemplo; `CLAUDE.md` sem
209 campos `<...>`
210 + - **Status:** em andamento (onda 5, agente em worktree própr
+io)  
 211 - **Commit:**
212
213 ---
⎿  Created src\Reembolso.Cli\ComandoCalcular.cs +168
1 +using Reembolso.Core;  
 2 +using Reembolso.Core.Dominio;  
 3 +  
 4 +namespace Reembolso.Cli;  
 5 +  
 6 +/// <summary>  
 7 +/// Comando <c>calcular --input &lt;arquivo&gt; --output &lt;a
+rquivo&gt;</c> (spec seção 4, RN-012, DT-005).  
 8 +/// Códigos de saída: 0 sucesso; 1 entrada inválida/ilegível o
+u falha ao gravar; 2 uso incorreto.  
 9 +/// </summary>  
 10 +public static class ComandoCalcular  
 11 +{  
 12 + public const int Sucesso = 0;  
 13 + public const int EntradaInvalida = 1;  
 14 + public const int UsoIncorreto = 2;  
 15 +  
 16 + private const string Uso = "Uso: calcular --input <arquivo
+> --output <arquivo>";  
 17 +  
 18 + public static int Executar(string[] args, TextWriter saida
+, TextWriter erro)  
 19 + {  
 20 + ArgumentNullException.ThrowIfNull(args);  
 21 + ArgumentNullException.ThrowIfNull(saida);  
 22 + ArgumentNullException.ThrowIfNull(erro);  
 23 +  
 24 + if (!TentarLerArgumentos(args, out var entrada, out va
+r destino, out var problema))  
 25 + {  
 26 + erro.WriteLine($"Erro de uso: {problema}");       
       27 +            erro.WriteLine(Uso);                              
       28 +            return UsoIncorreto;                              
       29 +        }                                                     
       30 +                                                              
       31 +        Resultado resultado;                                  
       32 +        try                                                   
       33 +        {                                                     
       34 +            var solicitacao = LeitorSolicitacao.LerArquivo(ent
          +rada);                                                        
       35 +            resultado = new Motor(Politica.V3).Calcular(solici
          +tacao);                                                       
       36 +        }                                                     
       37 +        catch (SolicitacaoInvalidaException e)                
       38 +        {                                                     
       39 +            erro.WriteLine($"Solicitação inválida: {e.Message}
+");  
 40 + return EntradaInvalida;  
 … +128 lines (ctrl+o to expand)
⎿  Updated src\Reembolso.Cli\Program.cs +3 -2
1 -// O comando `calcular` é implementado na T-016.  
 2 -return 0;  
 1 +using Reembolso.Cli;  
 2 +  
 3 +return ComandoCalcular.Executar(args, Console.Out, Console.Error
+);  
 ⎿  Created tests\Reembolso.Tests\ComandoCalcularTests.cs +252
1 +using System.Text.Json;  
 2 +using Reembolso.Cli;  
 3 +  
 4 +namespace Reembolso.Tests;  
 5 +  
 6 +public sealed class ComandoCalcularTests : IDisposable  
 7 +{  
 8 + private const string EntradaMinima = """  
 9 + {  
 10 + "colaborador": { "id": "c-1", "nome": "Ana", "centro
+\_custo": "CC-1" },  
 11 + "periodo": { "competencia": "2026-07", "inicio": "20
+26-07-01", "fim": "2026-07-31" },  
 12 + "despesas": [
 13 + {
 14 + "id": "d-001", "data": "2026-07-03", "categoria"
+: "alimentacao",
 15 + "descricao": "Almoço", "fornecedor": "Cantina",
+"valor": 72.50, "tem_nota_fiscal": true
 16 + }
 17 + ]  
 18 + }  
 19 + """;  
 20 +  
 21 + private const string EntradaSemValor = """  
 22 + {  
 23 + "colaborador": { "id": "c-1", "nome": "Ana", "centro
+\_custo": "CC-1" },  
 24 + "periodo": { "competencia": "2026-07", "inicio": "20
+26-07-01", "fim": "2026-07-31" },  
 25 + "despesas": [
 26 + {
 27 + "id": "d-001", "data": "2026-07-03", "categoria"
+: "alimentacao",
 28 + "descricao": "Almoço", "fornecedor": "Cantina",
+"tem_nota_fiscal": true
 29 + }
 30 + ]  
 31 + }  
 32 + """;  
 33 +  
 34 + private readonly string \_pasta = Path.Combine(Path.GetTemp
+Path(), "reembolso-cli-" + Guid.NewGuid().ToString("N"));  
 35 +  
 36 + public ComandoCalcularTests() => Directory.CreateDirectory
+(\_pasta);  
 37 +  
 38 + public void Dispose() => Directory.Delete(\_pasta, recursiv
+e: true);  
 39 +  
 40 + private string Caminho(string nome) => Path.Combine(\_pasta
+, nome);  
 … +212 lines (ctrl+o to expand)

● Agent "T-016 Comando calcular na CLI" finished · 1m 35s

● O README atual é o do enunciado do desafio. Antes de briefar a T-019 vejo o
que o DESAFIO.md pede como entregável do README.

Searched for 1 pattern (ctrl+o to expand)

● O README do enunciado manda substituí-lo pelo do projeto, então a T-019 pode
trocá-lo. Lanço T-017 e T-019 em paralelo.

● 2 background agents launched (↓ to manage)
├ T-017 Teste ponta a ponta
└ T-019 README e CLAUDE.md

› Message from general-purpose
T-018 concluída. Não encontrei nenhum bug nem ambiguidade.

- Branch: `worktree-agent-a39d47f06b28c98c8`
- Commit: `e724900` — `test(T-018): casos de borda da seção 7 que envolvem
mais de uma regra`, com o trailer pedido.
- Arquivo novo: `c:\estudo\IA\sdd-desafio\.claude\worktrees\agent-a39d47f06b28
c98c8\tests\Reembolso.Tests\CasosDeBordaTests.cs`. Não toquei em `src/`,
  `tasks.md`, `spec.md`, `plan.md` nem no `Cli`.
- Antes de começar, o `git merge --ff-only main` funcionou. O `feat(T-015)`
  está no histórico e `Motor.cs` existe.
- Testes novos: 22. Os 13 nomes do Aceite estão todos, exatamente como no
  `tasks.md`. Os outros 9 são extras:
  - `RN007_100_00ExatoSemNota_SegueParaOLimite_E_100_01Recusa`
  - `RN010_ValorExatamenteNoLimite_Aprovado`
  - `RN010_VariosItensNoDia_ConsomemOLimiteNaOrdemDaEntrada`
  - `RN003_ValorZero_Ignorado`
  - `RN002_CategoriaComSeparador_AmbasViramTransporteUrbanoEDividemOLimite`
  - `RN006_PrimeiraCopiaSemNota_MantidaACopiaComNota`
  - `RN004_RN009_HospedagemAntesDoPeriodo_RecusadaENaoComprovaViagem`
  - `RN006_RN009_HospedagensDuplicadas_ViagemCobreSoDaMantida`
  - `RN012_FornecedorVazio_ProcessadaNormalmente`
- Os valores esperados vêm da spec (seções 4.3, 7, 8 e 9). Os testes conferem
  `status`, `motivo`, `valor_reembolsavel`, `limite_aplicado`, `em_viagem` e o
  texto exato da `justificativa`, além dos totais onde fazia sentido.
- Mutação: troquei `<=` por `<` em `RegraNotaFiscal.cs`, o piso de R$ 100,00.
  Dois testes falharam, `RN001_RN007_100_004_ViraCemENaoExige` e
  `RN007_100_00ExatoSemNota_...`. Restaurei com `git checkout src/`.
- Build: 0 avisos, 0 erros.
- Testes: suíte inteira verde, 324 aprovados e 0 falhas (os 22 novos estão
  incluídos).
- Format: `dotnet format --verify-no-changes` com código de saída 0.
- Estado do git: `git status` limpo. O git avisou que o LF vira CRLF no
  arquivo novo ao commitar, mas isso não afeta o conteúdo.
- Observação: a regra de `id` vazio ou repetido (RN-012) fica no leitor da
  CLI, não no `Motor`. Por isso não há teste dela aqui. Ela já é coberta pelos
  testes do `LeitorSolicitacao` (T-004).

● Agent "T-018 Casos de borda multi-regra" finished · 2m 3s

● Integro a T-018 (a T-017 e a T-019 ainda rodam).

● Bash(integra() { t=$1; b=$2
git cherry-pick $b >/dev/null || { echo "CONFLITO $t"; return 1; }…)
⎿  Updated specs\001-motor-reembolso\tasks.md +2 -4
151 - **Aceite:** `Motor_PrimeiraRegraQueRecusaDefineOMotivo`; `
           Motor_ResumoSomaSemDiferenca`;
152 `Motor_ItensNaOrdemDaEntrada`
153 - **Commit:** 7bf7ed5
154 -- [ ] **T-018** — Testa os casos de borda que envolvem mais de - uma regra  
 154 +- [x] **T-018** — Testa os casos de borda que envolvem mais de + uma regra  
 155 - **Atende:** spec seção 7; RN-001 a RN-012
156 - **Depende de:** T-015 · **paralela com T-016**
157 - **Aceite:** `RN001_RN007_100_004_ViraCemENaoExige`; `RN010
           _ItemRecusado_NaoConsomeLimite`;
...
162 `RN006_TresCopias_UmaPagaDuasCitamAMesma`;
163 `RN004_RN011_HospedagemTerminaAposPeriodo_PagaInteira`;
164 `RN008_EscritasVariadasDeDiarias_2_3_1_1`
165 - - **Status:** em andamento (onda 4, agente em worktree própr
-io)  
 166 - - **Commit:**  
 167 -  
 165 + - **Commit:** 661e9b0  
 166 ## Fase 4 — Entrada, saída e CLI
167
168 - [x] **T-004** — Lê e valida a solicitação
⎿  … +1 file changed
tests\Reembolso.Tests\CasosDeBordaTests.cs

● T-018 integrada (337 testes verdes). Falta só a onda 5 (T-017 e T-019).

› Message from general-purpose
T-017 concluída, sem divergência da spec.

- Branch: `worktree-agent-adc40f72198267746`
- Commit: `e1b3754` — `test(T-017): ponta a ponta do exemplo da spec (seção 9,
justificativas e determinismo)`, com o trailer Co-Authored-By. Sem push e sem
  merge.
- Arquivo criado: `c:\estudo\IA\sdd-desafio\.claude\worktrees\agent-adc40f7219
8267746\tests\Reembolso.Tests\ExemploPontaAPontaTests.cs`. Não toquei em
  `tasks.md`, `spec.md`, `plan.md` nem em `src/`.
- O `git merge --ff-only main` funcionou. O histórico tem `21f4eb8
docs(tasks): nota da T-016 e inicia onda 5`.

**Testes novos: 6.** A suíte foi de 315 para 321, todos verdes.

- Os três da task:
  - `Exemplo_ItensETotais_ConformeSecao9`: confere os 14 itens da tabela da
    seção 9 e os três totais. A tabela está escrita no teste como dados, com
    `nulo` virando `null`.
  - `Exemplo_Justificativas_D001eD002_TextoDaSpec`: confere os dois textos
    exatos da seção 4.2.
  - `Exemplo_DuasExecucoes_MesmaSaida`: duas execuções da CLI geram bytes
    idênticos.
- `Exemplo_JustificativasDeModelosSimples_ConformeSecao43` (extra): confere as
  justificativas de d-004, d-005, d-007, d-008, d-009 e d-013 contra os modelos
  da seção 4.3. Os campos desses modelos saem da tabela da seção 9 e da
  entrada.
- `Exemplo_TodoItemDaEntrada_AparecePreenchidoNaOrdemDaEntrada`: todo id da
  entrada aparece na saída, na mesma ordem. `status`, `motivo` e `justificativa`
  não são vazios.
- `Exemplo_TotalReembolsavel_ESomaExataDosItens`: `total_reembolsavel` é a
  soma exata dos itens, e os outros dois totais também fecham. O total
  solicitado exclui os itens `ignorado`.

Os testes rodam `ComandoCalcular.Executar` de verdade, com o exemplo
localizado pela `Reembolso.sln` e a saída em pasta temporária. Os números JSON
são comparados como `decimal`.

**Mutação:** troquei temporariamente o reembolsável esperado do d-014 para
59,99 e o texto do d-001 para "R$ 12,51". O teste do d-001 falhou com `Strings
  differ`. Não li a saída da falha do d-014. Depois restaurei os dois valores e
conferi com `grep`.

**Verificação final:**

- `dotnet build`: 0 avisos e 0 erros.
- `dotnet test`: 321 aprovados, 0 falhas.
- `dotnet format --verify-no-changes`: código 0.

**Divergências da spec:** nenhuma. O sistema bateu com a seção 9 e com a seção
4.2 na primeira execução.

● T-017 chegou. O agente não verificou a falha da mutação do d-014, então faço
minha própria mutação no código de produção depois de integrar.

● Bash(integra() { t=$1; b=$2
git cherry-pick $b >/dev/null || { echo "CONFLITO $t"; return 1; }…)
⎿  Updated specs\001-motor-reembolso\tasks.md +2 -4
⎿  Updated src\Reembolso.Core\Politica.cs +58 -58
⎿  Created tests\Reembolso.Tests\ExemploPontaAPontaTests.cs +211
⎿  (a git step in this command can move the working tree, so these may be
its changes, not edits) (ctrl+o to expand)

● Agent "T-017 Teste ponta a ponta" finished · 1m 11s

› Message from general-purpose
T-019 concluída: README.md e CLAUDE.md reescritos e commitados, e o Aceite
passou num clone limpo.

- **Branch:** `worktree-agent-a0db184a8e5bacf8b`. O fast-forward com a main
  funcionou: `21f4eb8` está no histórico e
  `src/Reembolso.Cli/ComandoCalcular.cs` existe.
- **Commit (único):** `404ea9b` — `docs(T-019): README com como rodar e testar
e CLAUDE.md preenchido`, com o trailer Co-Authored-By. Sem push e sem merge.
  Só `README.md` e `CLAUDE.md` mudaram.

**README.md** substitui o do enunciado (que segue em `DESAFIO.md`). Cobre tudo
o que a task pediu. Ele aponta para a spec seção 4 e para `Politica.V3` e não
repete regra de negócio.

Registrei nele a nota da T-016: falha ao gravar sai com código 1, e opção
repetida ou valor começando por `--` sai com código 2. A spec e o DT-005 não
dizem isso. Também acrescentei que a mensagem de erro vai para `stderr` e que
a gravação usa arquivo temporário, ambos vindos do DT-005 e do código.

**CLAUDE.md** não tem mais nenhum campo `<...>`. Mantive "O projeto", "Fonte
da verdade" (que já cita `plan.md`) e "Regras de trabalho". Removi as linhas
de instrução do template do cabeçalho. Em "Convenções de código" há um
ponteiro para o `plan.md` no início.

**Verificação** (no worktree antes do commit, e depois num clone limpo em
pasta temporária fora do repo, já apagada):

- `dotnet --version` deu 10.0.401.
- `dotnet build`: 0 avisos, 0 erros.
- `dotnet run --project src/Reembolso.Cli -- calcular --input
exemplos/despesas-exemplo.json --output resultado.json`: saiu com 0 e imprimiu
  "Resultado gravado em 'resultado.json'.".
- O `resultado.json` do clone tem 14 itens e resumo `total_solicitado`
  1861.84, `total_reembolsavel` 815.43, `total_nao_reembolsavel` 1046.41.
- `dotnet test`: 315 aprovados, 0 falhas.
- `dotnet test --filter "FullyQualifiedName~RN010"`: 16 aprovados.
- `dotnet format --verify-no-changes`: OK.
- `grep -n '<\.\.\.>' CLAUDE.md`: nada encontrado.
- Chamada sem `--output` sai com código 2 e a mensagem de uso, como o README
  diz.

**Dúvidas:** nenhuma. `resultado.json` não está no `.gitignore`, então quem
rodar o exemplo na raiz vai ver o arquivo como não rastreado. Não alterei o
`.gitignore` porque a task só permitia `README.md` e `CLAUDE.md`.

● Agent "T-019 README e CLAUDE.md" finished · 1m 16s

● A mutação (limite de alimentação 60→61) derrubou os dois testes de ponta a
ponta, e o código restaurado voltou a 343 verdes. Integro a T-019 e fecho a
tabela de cobertura.

● Bash(integra() { t=$1; b=$2
git cherry-pick $b >/dev/null || { echo "CONFLITO $t"; return 1; }…)
⎿  Updated CLAUDE.md +20 -10
1 # CLAUDE.md
2
3 > Este arquivo é lido pelo Claude Code no início de toda sessão.
É onde moram as
4 -> convenções que você não quer repetir em todo prompt.  
 5 -> Substitua os `<...>` e apague o que não usar. Mantenha curto — - CLAUDE.md longo  
 6 -> é CLAUDE.md ignorado.  
 4 +> convenções que você não quer repetir em todo prompt. Mantenha
+curto.  
 5
6 ## O projeto
7
...
32
33 ## Stack e comandos
34
37 -- Linguagem: `<...>`  
 38 -- Rodar: `<comando>`  
 39 -- Testes: `<comando>`  
 40 -- Lint/format: `<comando>`  
 35 +- Linguagem: C# sobre .NET 10, testes com xUnit (detalhes e mot
+ivos em `plan.md`, seção 1).  
 36 +- Rodar: `dotnet run --project src/Reembolso.Cli -- calcular --
         +input exemplos/despesas-exemplo.json --output resultado.json`  
 37 +- Testes: `dotnet test` (uma regra: `dotnet test --filter "Full
         +yQualifiedName~RN010"`)  
 38 +- Lint/format: `dotnet format --verify-no-changes`; avisos de c
+ompilação são erros (`TreatWarningsAsErrors`).  
 39
40 ## Convenções de código
41
44 -- `<nomenclatura, estrutura de pastas, tratamento de erro, o qu
         -e for relevante>`  
 45 -- Valores monetários: `<como são representados — decimal, centa
         -vos em inteiro, etc.>`  
 42 +A arquitetura e as decisões técnicas estão em `plan.md`; aqui s
+ó o que não se pode esquecer.  
 43 +  
 44 +- Nomes de domínio e de testes em português. Testes: `RNxxx_Des
         +cricao`, com o número da regra da spec.  
 45 +- `Reembolso.Core` é puro: sem JSON, arquivo, console, relógio
+nem cultura. `Reembolso.Cli` é fino  
 46 + (argumentos, JSON, gravação). A dependência é só `Cli → Core`
+.  
 47 +- Textos de justificativa só em `ModelosJustificativa`; um méto
+do por modelo da spec 4.3.  
 48 +- Política só em `Politica.V3`; nenhuma regra usa número litera
+l.  
 49 +- Regras eliminatórias implementam `IRegraEliminatoria`; a orde
+m das regras é definida só no `Motor`.  
 50 +- Erro de entrada: mensagem em `stderr` e código de saída 1; us
+o incorreto, 2 (`plan.md`, DT-005).  
 51 +- Valores monetários: `decimal`, arredondado com `Math.Round(v,
         + 2, MidpointRounding.AwayFromZero)` (RN-001).  
 52 + Nunca `double`.  
 53
54 ## Fora de escopo
55
… +5 lines (ctrl+o to expand)
⎿  Updated README.md +60 -70
1 -# Desafio Prático — Spec Driven Development  
 1 +# Motor de reembolso de despesas  
 2
3 -Aula bônus de SDD, fechando a trilha:  
 3 +CLI que lê um JSON de despesas corporativas de um colaborador
+e grava outro JSON com o valor  
 4 +reembolsável de cada item, o motivo e a justificativa da decis
+ão. A mesma entrada produz sempre a  
 5 +mesma saída. Construído com Spec Driven Development; o enuncia
+do do desafio está em [`DESAFIO.md`](DESAFIO.md).  
 6
5 -`AI Fluency` → `Claude 101` → `Claude Code 101` → `Building wi
          -th the Claude API` → `Claude Code in Action` → `Módulo SDD` → -**Desafio**  
 7 +## Pré-requisito  
 8
7 -**Individual · 2 dias · Claude Code**  
 9 +[.NET 10 SDK](https://dotnet.microsoft.com/download). Confira
+com `dotnet --version` (deve começar com `10.`).  
 10 +O código de produção não usa pacote externo.  
 11
9 ----  
 12 +## Como compilar  
 13
11 -## Comece por aqui  
 12 -  
 13 -1. **[`DESAFIO.md`](DESAFIO.md)** — o enunciado. Leia inteiro
-antes de escrever qualquer coisa.  
 14 -2. **[`RUBRICA.md`](RUBRICA.md)** — como você é avaliado. É pú
-blica de propósito; leia antes de começar.  
 15 -3. **[`exemplos/despesas-exemplo.json`](exemplos/despesas-exem
-plo.json)** — a entrada de referência. Não é decoração: percor
-ra item por item antes de escrever a spec.  
 16 -4. **[`FAQ.md`](FAQ.md)** — travou? Comece por aqui. **O instr
-utor está fora durante o desafio**, então o FAQ é o canal de s
-uporte.  
 17 -  
 18 ----  
 19 -  
 20 -## Como participar  
 14 +`bash                                                       
       15 +dotnet build                                                  
       16 +`  
 17
22 -**1. Faça um fork deste repositório.** Ele precisa ser público
-, ou você não conseguirá compartilhar depois.  
 18 +Avisos de compilação são tratados como erro (`TreatWarningsAsE
          +rrors`).  
 19
24 -**2. Clone o seu fork e prepare a estrutura de trabalho:**  
 20 +## Como rodar  
 21
22 ```bash
       27 -git clone https://github.com/<seu-usuario>/sdd-desafio.git    
     … +121 lines (ctrl+o to expand)
  ⎿  Updated specs\001-motor-reembolso\tasks.md +2 -4
      198      `limite_aplicado`de cada item);`Exemplo_Justificativas_D
001eD002_TextoDaSpec`(seção 4.2);
      199     `Exemplo_DuasExecucoes_MesmaSaida`. Esperados copiados da
           spec, nunca da saída do sistema.
      200    - **Commit:** 523fea6
      201 -- [ ] **T-019** — README (como rodar e testar) e `CLAUDE.md`a
          -pontando para o`plan.md`                                    
      201 +- [x] **T-019** — README (como rodar e testar) e`CLAUDE.md`a
          +pontando para o`plan.md`                                    
      202    - **Atende:** entregáveis do desafio; spec seção 9
      203    - **Depende de:** T-016 · **paralela com T-017**
      204    - **Aceite:** seguir o README num clone limpo gera o resulta
           do do exemplo;`CLAUDE.md`sem
      205      campos`<...>`
206 - - **Status:** em andamento (onda 5, agente em worktree própr
-io)  
 207 - - **Commit:**  
 208 -  
 206 + - **Commit:** 794537c  
 207 ---
208
209 ## Fase 5 — Envelope (criar no Dia 2)

● Todas as 19 tasks estão concluídas; atualizo a tabela de cobertura e removo os
worktrees e branches dos agentes, já integrados na main. · summary

● Bash(python - <<'EOF'
p='specs/001-motor-reembolso/tasks.md'…)
⎿  Updated specs\001-motor-reembolso\tasks.md +13 -13
218
219 | Regra | Ambiguidades | Task | Testado em | OK |
220 |---|---|---|---|---|
221 -| RN-001 | AMB-016 | T-003 | T-003, T-018 | [ ] |  
 222 -| RN-002 | AMB-014, AMB-020 | T-003 | T-003, T-018 | [ ] |  
 223 -| RN-003 | AMB-015 | T-006 | T-006, T-018 | [ ] |  
 224 -| RN-004 | AMB-013, AMB-021 | T-007 | T-007, T-018 | [ ] |  
 225 -| RN-005 | — | T-008 | T-008 | [ ] |  
 226 -| RN-006 | AMB-011, AMB-012 | T-010 | T-010, T-018 | [ ] |  
 227 -| RN-007 | AMB-004, AMB-005 | T-009 | T-009, T-018 | [ ] |  
 228 -| RN-008 | AMB-010, AMB-019, AMB-022 | T-011 | T-011, T-018 | -[ ] |  
 229 -| RN-009 | AMB-006, AMB-007, AMB-009, AMB-018 | T-012 | T-012, - T-018 | [ ] |  
 230 -| RN-010 | AMB-001, AMB-002, AMB-003, AMB-008, AMB-017 | T-013 - | T-013, T-018 | [ ] |  
 231 -| RN-011 | AMB-003, AMB-008, AMB-010, AMB-021 | T-014 | T-014, - T-018 | [ ] |  
 232 -| RN-012 | — | T-004 | T-004, T-016 | [ ] |  
 233 -| Spec 4.3 (justificativas) | — | T-002 | T-002, T-017 | [ ] |
221 +| RN-001 | AMB-016 | T-003 | T-003, T-018 | [x] |  
 222 +| RN-002 | AMB-014, AMB-020 | T-003 | T-003, T-018 | [x] |  
 223 +| RN-003 | AMB-015 | T-006 | T-006, T-018 | [x] |  
 224 +| RN-004 | AMB-013, AMB-021 | T-007 | T-007, T-018 | [x] |  
 225 +| RN-005 | — | T-008 | T-008 | [x] |  
 226 +| RN-006 | AMB-011, AMB-012 | T-010 | T-010, T-018 | [x] |  
 227 +| RN-007 | AMB-004, AMB-005 | T-009 | T-009, T-018 | [x] |  
 228 +| RN-008 | AMB-010, AMB-019, AMB-022 | T-011 | T-011, T-018 | +[x] |  
 229 +| RN-009 | AMB-006, AMB-007, AMB-009, AMB-018 | T-012 | T-012, + T-018 | [x] |  
 230 +| RN-010 | AMB-001, AMB-002, AMB-003, AMB-008, AMB-017 | T-013 + | T-013, T-018 | [x] |  
 231 +| RN-011 | AMB-003, AMB-008, AMB-010, AMB-021 | T-014 | T-014, + T-018 | [x] |  
 232 +| RN-012 | — | T-004 | T-004, T-016 | [x] |  
 233 +| Spec 4.3 (justificativas) | — | T-002 | T-002, T-017 | [x] |

● Limpeza feita. Faço uma última verificação completa na main e atualizo a
memória do projeto.

Ran 1 shell command, wrote 2 memories (ctrl+o to expand)
● Todas as 19 tasks (T-001 a T-019) estão concluídas e integradas na main. No
fim, dotnet build deu 0 avisos, dotnet test deu 343 testes verdes e dotnet
format ficou limpo. A CLI processa exemplos/despesas-exemplo.json com código
0, 14 itens e total reembolsável de R$ 815,43, como pede a seção 9 da spec.

Como rodou

┌──────┬──────────────────────────────────────────────────┬────────────┐
│ Onda │ Tasks │ Resultado │
├──────┼──────────────────────────────────────────────────┼────────────┤
│ 1 │ T-004 a T-011 e T-013, com 9 agentes em paralelo │ integradas │
├──────┼──────────────────────────────────────────────────┼────────────┤
│ 2 │ T-012 e T-014, em paralelo │ integradas │
├──────┼──────────────────────────────────────────────────┼────────────┤
│ 3 │ T-015, o motor, que fiz eu mesmo │ integrada │
├──────┼──────────────────────────────────────────────────┼────────────┤
│ 4 │ T-016 e T-018, em paralelo │ integradas │
├──────┼──────────────────────────────────────────────────┼────────────┤
│ 5 │ T-017 e T-019, em paralelo │ integradas │
└──────┴──────────────────────────────────────────────────┴────────────┘

- Integração: integrei uma task por vez, na ordem dos números, rodando dotnet
  test após cada uma. Cada task tem um commit feat(T-NNN) (ou test/docs) e um
  docs(tasks): conclui T-NNN com o hash.
- Status no tasks.md: só eu o edito, porque a regra 3 do próprio arquivo
  proíbe task paralela de fazê-lo, e isso evita conflito. Ele foi atualizado
  em cada passo: "em andamento" ao lançar, [x] com hash ao integrar. A tabela
  de cobertura está toda marcada.
- Notas no tasks.md: acrescentei Nota: nas T-002, T-004, T-005, T-011 e T-016.
  Elas registram as interpretações que a spec não cobria. Por exemplo,
  competencia aceita qualquer texto, falha ao gravar sai com código 1, e 0
  noites e 2 diarias vale 1 diária.
- Mutações: os agentes fizeram uma mutação por task. Eu fiz outras duas:
  trocar a ordem das regras no motor e mudar o limite de alimentação de 60
  para 61. Os testes pegaram as duas.

Pontos de atenção

- Contrato novo: antes de lançar a onda 1, acrescentei
  CategoriasPolitica.Reconhecer em commit separado, porque T-008, T-013 e
  T-014 precisavam dele. Está anotado na T-002.
- Base antiga dos worktrees: vários worktrees nasceram de um commit antigo.
  Isso foi contornado com git merge --ff-only main nos agentes e cherry-pick
  só do commit da task.
- Nenhuma decisão de spec nova: nenhum agente achou regra faltando, então não
  abri entrada no DECISIONS.md.
- Sem aprovação do usuário, ficam em aberto:
  - O resultado.json do exemplo não está no .gitignore.
  - Os critérios de aceite da seção 9 da spec continuam sem marcar.
- Limpeza: removi os worktrees e as branches dos agentes, já que o conteúdo
  está na main.

Faltam o envelope do Dia 2 (novas tasks a partir de T-020) e o
docs/RELATORIO.md. Atualizei a memória do projeto com isso. O export da sessão
em docs/sessions fica por sua conta, como de costume.

> <ide_opened_file>The user opened the file
> c:\estudo\IA\sdd-desafio\specs\001-motor-reembolso\spec.md in the IDE. This
> may or may not be related to the current task.</ide_opened_file>

> Analisando as politicas de reembolso, acredito que precisamos realizar uma
> alteração referente à T-011 (Rn-008) e acredito que o correto na verdade é
> retirar a leitura do "noites", mantendo os demais nomes (diaria, pernoite,
> diariamente) e é necessario adicionar uma validação para valores negativos e
> zero, pois não há como pagar por 0 diarias...preciso que atualize a
> @specs/001-motor-reembolso/spec.md , o @specs/001-motor-reembolso/plan.md e
> gere uma nova task de fix no @specs/001-motor-reembolso/tasks.md e já pode
> atualizar o @specs/001-motor-reembolso/DECISIONS.md
> ⎿  Read specs\001-motor-reembolso\spec.md (601 lines)
> ⎿  Read specs\001-motor-reembolso\plan.md (228 lines)
> ⎿  Read specs\001-motor-reembolso\tasks.md (233 lines)
> ⎿  Read specs\001-motor-reembolso\DECISIONS.md (111 lines)

● Antes de editar, preciso de duas definições suas, porque mudam a regra. Hoje a
RN-008 já faz 0 noites valer 1 diária, então "validar o zero" só faz sentido
se o resultado for outro. E -2 diarias hoje é lido como 2, porque o hífen não
conta como parte do número.

● Answered Claude's questions:
⎿  · Quando a descrição da hospedagem indica 0 diárias ou um número negativo
(ex.: `0 diarias`, `-2 diarias`), o que o sistema deve fazer? → Recusar só
essa despesa (Recommended)
· Você citou `diariamente` entre as palavras que ficam. Hoje `2
     diariamente` vale 1 diária, porque `diária` é só o início de uma palavra
maior e não é lida. Como fica? → Passa a valer como palavra

● Agora vou verificar tudo o que menciona noite em spec, plano, exemplos, código
e testes, para mapear o impacto antes de editar. A despesa com valor 0 ou
negativo passa a ser recusada com motivo novo, e diariamente entra como
palavra no lugar de noite. · summary

Searched for 1 pattern, ran 1 shell command (ctrl+o to expand)

● Encontrei um impacto: o exemplo do enunciado tem d-013 ("Airbnb 3 noites"), e
sem noite na leitura essa hospedagem vale só 1 diária, o que pode mudar os
dias de viagem. Vou conferir as datas. · summary

Ran 1 shell command (ctrl+o to expand)

● O exemplo continua igual, mas d-013 (check-in em 22/07) passa a valer 1 diária
e segue recusado por falta de nota e em viagem, pois 22/07 é o check-in.
Confirmo que nenhuma outra despesa cai nos dias 23 a 25/07 e começo as
edições. · summary

Ran 1 shell command (ctrl+o to expand)

● Nenhuma despesa cai entre 23 e 25/07, então os totais da seção 9 não mudam.
Vou criar um alinhador de tabelas markdown e conferir que ele não mexe nas
tabelas atuais antes de usá-lo. · summary

Ran 1 shell command (ctrl+o to expand)

● O alinhador não altera spec.md nem plan.md, então é seguro usá-lo ali. Agora
aplico as edições nos quatro arquivos, com cada substituição conferida para
ocorrer exatamente uma vez.

● Bash(cat > "C:/Users/Pedro/AppData/Local/Temp/claude/s/778348355192/scratchpad
/edita.py" <<'PYEOF'
import re,sys…)
⎿  Updated specs\001-motor-reembolso\spec.md +90 -60
1 # Spec — Motor de Cálculo de Reembolso
2
3 -**Versão:** 1.3 · **Status:** rascunho · **Última alteração:** 2
-026-12-17  
 3 +**Versão:** 1.4 · **Status:** rascunho · **Última alteração:** 2
+026-12-17  
 4
5 ---
6
...
90 | `CATEGORIA_NAO_REEMBOLSAVEL` | `recusado` | Categoria fora da
política |
91 | `FORA_DO_PERIODO` | `recusado` | Data fora do perí
odo |
92 | `VALOR_NAO_POSITIVO` | `ignorado` | Valor zero ou neg
ativo |
93 +| `DIARIAS_INVALIDAS` | `recusado` | Hospedagem com qu
+antidade de diárias zero ou negativa (RN-008) |  
 94
95 Exemplo (despesas `d-001` e `d-002` do arquivo de exemplo, apen
as):
96
...
168 | `LIMITE_EXCEDIDO` | hospedagem
| `Li
           mite de hospedagem é {limite} ({diarias} × R$ 250,00); exceden
           te de {excedente} cortado.` |
169 | `LIMITE_ESGOTADO` | alimentação, transporte
| `Li
           mite diário de {rotulo} é {limite_txt} e já foi consumido por
           {ids}.` |
170 | `SEM_NOTA_FISCAL` | todas
| `De
           spesa de {valor} excede R$ 100,00 e exige nota fiscal, que não
            foi informada.` |
171 +| `DIARIAS_INVALIDAS` | hospedagem  
 + | `Qu
          +antidade de diárias na descrição deve ser maior que zero; hosp
          +edagem recusada.` |  
 172 | `DUPLICATA` | todas
| `Du
           plicata de {id_mantida}: mesma data, categoria, fornecedor e v
           alor.` |
173 | `CATEGORIA_NAO_REEMBOLSAVEL` | todas
| `Ca
           tegoria '{categoria}' não é coberta pela política de reembolso
           .` |
174 | `FORA_DO_PERIODO` | todas
| `Da
           ta {data} fora do período de {inicio} a {fim}.`
|
...
246 ### RN-008 — Quantidade de diárias
247
248 **Regra:** numa despesa de hospedagem, a quantidade de diárias
é o número inteiro, em algarismos,
247 -seguido de uma destas palavras inteiras: `diária`, `noite` ou -`pernoite`, no singular ou no plural  
 248 -(ignorando maiúsculas e acentos). Os espaços entre o número e
-a palavra são opcionais. O número  
 249 -não pode fazer parte de uma palavra nem de um número decimal,
-e a palavra não pode ser o início de  
 250 -outra maior. Havendo mais de uma ocorrência válida, vale a pri
-meira. Sem ocorrência, com número  
 251 -zero ou com número maior que a quantidade de dias do período (
-de `inicio` a `fim`, inclusive), é 1.  
 252 -**Origem:** política do RH, item 3 (AMB-010, AMB-019, AMB-022)
249 +seguido de uma destas palavras inteiras: `diária` ou `pernoite
          +`, no singular ou no plural, ou  
 250 +`diariamente` (ignorando maiúsculas e acentos). `noite` não é
+lida. Os espaços entre o número e a  
 251 +palavra são opcionais. O número não pode fazer parte de uma pa
+lavra nem de um número decimal, e a  
 252 +palavra não pode continuar em outra letra. O número pode vir c
+om sinal de menos colado a ele  
 253 +(`-2`), desde que o sinal não esteja colado à palavra anterior
+: `Hotel -2 diarias` é negativo;  
 254 +`Hotel-2 diarias` e `Hotel - 2 diarias` não. Havendo mais de u
+ma ocorrência válida, vale a primeira.  
 255 +Sem ocorrência, ou com número maior que a quantidade de dias d
+o período (de `inicio` a `fim`,  
 256 +inclusive), é 1. Com número zero ou negativo a quantidade é in
+válida: a hospedagem é recusada  
 257 +(`DIARIAS_INVALIDAS`, seção 8), não comprova viagem (RN-009) e + não chega ao limite (RN-011).  
 258 +**Origem:** política do RH, item 3 (AMB-010, AMB-019, AMB-022, + AMB-023)  
 … +169 lines (ctrl+o to expand)
⎿  Updated specs\001-motor-reembolso\plan.md +44 -24
1 # Plano Técnico — Motor de Cálculo de Reembolso
2
3 -**Versão:** 1.1 · **Baseado na spec:** 1.2  
 3 +**Versão:** 1.2 · **Baseado na spec:** 1.4  
 4
5 > Este arquivo define o COMO. Regra de negócio nova não entra aq
ui: vai para a `spec.md`.
6
...
46 Reembolso.Tests/
47 ``       48 
      49 -| Peça                          | Faz                          
         -                                                               
         -      | Regras          |                                      
      50 -| ----------------------------- | -----------------------------
         ----------------------------------------------------------------
         ------ | --------------- |                                      
      51 -| `LeitorSolicitacao` (Cli)     | Lê o JSON, valida e monta a `
         -Solicitacao`                                                   
         -      | RN-012          |                                      
      52 -| `Normalizador` (Core)         | Arredonda valores e padroniza
         - categorias; gera também a chave padronizada do fornecedor     
         -      | RN-001, RN-002  |                                      
      53 -| `CalendarioViagem` (Core)     | Extrai diárias (padrão da seç
         -ão 4.1) e apura os dias de viagem, ignorando cópias            
         -      | RN-008, RN-009  |                                      
      54 -| `ResolvedorDuplicatas` (Core) | Indica, para cada cópia, qual
         - despesa foi mantida; compara categoria e fornecedor já padroni
         -zados | RN-006          |                                      
      55 -| Regras eliminatórias (Core)   | Valor, período, categoria, du
         -plicata, nota                                                  
         -      | RN-003 a RN-007 |                                      
      56 -| `AplicadorLimites` (Core)     | Consome o limite diário e o d
         -e hospedagem                                                   
         -      | RN-010, RN-011  |                                      
      57 -| `ModelosJustificativa` (Core) | Um método por modelo da spec 
         -4.3; formata dinheiro e datas                                  
         -      | spec 4.3        |                                      
      58 -| `Motor` (Core)                | Orquestra a ordem da seção 8 
         -da spec e soma os totais                                       
         -      | —               |                                      
      59 -| `EscritorResultado` (Cli)     | Serializa o resultado        
         -                                                               
         -      | spec 4.2        |                                      
      49 +| Peça                          | Faz                          
         +                                                               
         +                 | Regras          |                           
      50 +| ----------------------------- | -----------------------------
         +---------------------------------------------------------------
         +---------------- | --------------- |                           
      51 +| `LeitorSolicitacao` (Cli)     | Lê o JSON, valida e monta a `
         +Solicitacao`                                                   
         +                 | RN-012          |                           
      52 +| `Normalizador` (Core)         | Arredonda valores e padroniza
         + categorias; gera também a chave padronizada do fornecedor     
         +                 | RN-001, RN-002  |                           
      53 +| `CalendarioViagem` (Core)     | Extrai diárias (padrão da seç
         +ão 4.1; `null` se zero ou negativa) e apura os dias de viagem, 
         +ignorando cópias | RN-008, RN-009  |                           
      54 +| `ResolvedorDuplicatas` (Core) | Indica, para cada cópia, qual
         + despesa foi mantida; compara categoria e fornecedor já padroni
         +zados            | RN-006          |                           
      55 +| Regras eliminatórias (Core)   | Valor, período, categoria, du
         +plicata, nota, diárias                                         
         +                 | RN-003 a RN-008 |                           
      56 +| `AplicadorLimites` (Core)     | Consome o limite diário e o d
         +e hospedagem                                                   
         +                 | RN-010, RN-011  |                           
      57 +| `ModelosJustificativa` (Core) | Um método por modelo da spec 
         +4.3; formata dinheiro e datas                                  
         +                 | spec 4.3        |                           
      58 +| `Motor` (Core)                | Orquestra a ordem da seção 8 
         +da spec e soma os totais                                       
         +                 | —               |                           
      59 +| `EscritorResultado` (Cli)     | Serializa o resultado        
         +                                                               
         +                 | spec 4.2        |                           
      60 
      61  **Fronteiras:** `Reembolso.Core` não referencia JSON, arquivo,
          console, relógio nem cultura do
      62  sistema. A dependência é só `Cli → Core`, garantida pela referê
          ncia entre projetos. Uma mudança
     ...
      116  (sem acentos, minúsculas), usando a primeira ocorrência (`Rege
           x.Match`):
      117 
      118  ``
119 -(?<![\p{L}\p{N}])(?<![0-9][.,])([0-9]+)\s*(?:diarias?|noites?|
-pernoites?)(?![\p{L}\p{N}])  
 119 +(?:(?<![\p{L}\p{N}])(?<sinal>-))?(?<![\p{L}\p{N}])(?<![0-9][., +])(?<numero>[0-9]+)\s*(?:diarias?|diariamente|pernoites?)(?![
          +p{L}\p{N}])  
 … +65 lines (ctrl+o to expand)

● Confiro o diff da spec para garantir que só mudou o que devia e que as tabelas
ficaram alinhadas.

Ran 1 shell command (ctrl+o to expand)

● O diff está como esperado. Duas linhas ficaram longas demais (RN-009 e
AMB-010), então reflowo antes de seguir para tasks e DECISIONS.

● Bash(python - <<'EOF'
p='specs/001-motor-reembolso/spec.md'…)
⎿  Updated specs\001-motor-reembolso\spec.md +4 -3
285
286 **Regra:** uma hospedagem com data D e N diárias torna dias de
viagem as datas de D até D+N,
287 inclusive (check-in ao check-out). Só comprova viagem a hosped
agem com valor positivo, data
288 -dentro do período e quantidade de diárias válida (RN-008); a f
-alta de nota fiscal impede o pagamento, mas não a comprovação. - Entre  
 289 -hospedagens duplicadas, só a mantida (RN-006) comprova viagem, - com a quantidade de diárias dela.  
 288 +dentro do período e quantidade de diárias válida (RN-008); a f
+alta de nota fiscal impede o  
 289 +pagamento, mas não a comprovação. Entre hospedagens duplicadas
+, só a mantida (RN-006) comprova viagem, com a quantidade de d
+iárias dela.  
 290 **Origem:** política do RH, item 6 (AMB-006, AMB-007, AMB-009,
AMB-018, AMB-023)
291 **Aceite:** `d-010` (14/07, 2 diárias) torna 14, 15 e 16/07 di
as de viagem; 17/07 não é.
292
...
401
402 **Texto original do RH:** "Hospedagem tem limite de R$ 250 por
diária."
403 **O que não está claro:** a entrada não informa quantas diária
s há num lançamento.
404 -**Decisão:** lê da descrição; sem indicação, 1. O que conta co
-mo indicação está em AMB-022; zero e negativo, em AMB-023.  
 404 +**Decisão:** lê da descrição; sem indicação, 1. O que conta co
+mo indicação está em AMB-022;  
 405 +zero e negativo, em AMB-023.  
 406 **Justificativa:** evita cortar quem agrupou diárias e declaro
u isso.
407 **Regra afetada:** RN-008, RN-011 · _Decidida_
408

● Falta quebrar a última linha longa da RN-009. Depois escrevo a T-020 no
tasks.md e a D-004 no DECISIONS.md.

● Bash(python - <<'EOF'
p='specs/001-motor-reembolso/spec.md'…)
⎿  Updated specs\001-motor-reembolso\spec.md +2 -1
286 **Regra:** uma hospedagem com data D e N diárias torna dias de
viagem as datas de D até D+N,
287 inclusive (check-in ao check-out). Só comprova viagem a hosped
agem com valor positivo, data
288 dentro do período e quantidade de diárias válida (RN-008); a f
alta de nota fiscal impede o
289 -pagamento, mas não a comprovação. Entre hospedagens duplicadas
-, só a mantida (RN-006) comprova viagem, com a quantidade de d
-iárias dela.  
 289 +pagamento, mas não a comprovação. Entre hospedagens duplicadas
+, só a mantida (RN-006) comprova  
 290 +viagem, com a quantidade de diárias dela.  
 291 **Origem:** política do RH, item 6 (AMB-006, AMB-007, AMB-009,
AMB-018, AMB-023)
292 **Aceite:** `d-010` (14/07, 2 diárias) torna 14, 15 e 16/07 di
as de viagem; 17/07 não é.
293

● Os dois arquivos são CRLF e o script preserva isso; vou escrever a T-020, a
cobertura e a D-004, deixando o critério do sinal de menos marcado como "a
revisar", já que não foi aprovado. · summary

● Bash(cat > "C:/Users/Pedro/AppData/Local/Temp/claude/s/778348355192/scratchpad
/edita2.py" <<'PYEOF'
import re,sys…)
⎿  Updated specs\001-motor-reembolso\spec.md +3 -1
531 **Justificativa:** não há como pagar por zero diárias, e supor
1 pagaria até R$ 250,00 por uma
532 descrição que se contradiz. Rejeitar a solicitação inteira (RN
-012) puniria as outras despesas
533 por um erro de descrição.
534 -**Regra afetada:** RN-008, RN-009 · _Decidida_  
 534 +**Regra afetada:** RN-008, RN-009 · _Decidida_ (zero e negativ
+o recusam a despesa); o critério do  
 535 +sinal de menos (colado ao número, não a uma palavra) é _A revi
+sar_: foi proposto pelo agente para  
 536 +não quebrar `Hotel Rio - 2 diarias`  
 537
538 ---
539
⎿  Updated specs\001-motor-reembolso\tasks.md +43 -7
1 # Tasks — Motor de Cálculo de Reembolso
2
3 -**Versão:** 1.2 · **Baseado na spec:** 1.3 e no plano 1.1  
 3 +**Versão:** 1.3 · **Baseado na spec:** 1.4 e no plano 1.2  
 4
5 > Cada task vira **um commit**, com o código e os testes dela. U
ma task só está concluída quando
6 > os testes do **Aceite** passam e a suíte inteira continua pass
ando.
...
9 (T-002, spec 4.3); nenhuma task escreve frase própria.
10
11 **Formato do commit:** `feat(T-003): <descrição>` · `test(T-018
          ): <descrição>` ·
12 -`docs(T-019): <descrição>`. Marcação e hash neste arquivo: `doc
         -s(tasks): conclui T-003`.  
 12 +`docs(T-019): <descrição>` · `fix(T-020): <descrição>`. Marcaçã
+o e hash neste arquivo: `docs(tasks): conclui T-003`.  
 13
14 ---
15
...
23 | 3 | T-015 | **Sequencial** (integração) | ondas 1 e 2 integra
das |
24 | 4 | T-016 e T-018 | **Paralelo** entre si | T-015 (T-016 tamb
ém usa T-004 e T-005) |
25 | 5 | T-017 e T-019 | **Paralelo** entre si | T-016 integrada |
26 +| 6 | T-020 | **Sequencial** (correção da RN-008, spec 1.4) | o
+ndas 1 a 5 integradas |  
 27
28 ```
      29  T-001 → T-002 ─┬─ T-003
     ...
      42  - **T-014** altera o mesmo componente de limites que a T-013 e
          usa a contagem da T-011.
      43  - **T-015** junta todas as regras na ordem da seção 8 da spec.
      44  - **T-017** e **T-019** precisam da linha de comando funcionand
          o.
      45 +- **T-020** muda de uma vez contratos e código das T-002, T-005
         +, T-011, T-012, T-014 e T-015                                  
      46 +  (`ExtrairDiarias`passa de`int`para`int?`); não há como di
         +vidir sem deixar a suíte vermelha.                             
      47 
      48  **Regras para a execução em paralelo**
      49 
     ...
      207    - **Aceite:** seguir o README num clone limpo gera o resulta
           do do exemplo; `CLAUDE.md`sem
      208      campos`<...>`      209    - **Commit:** 794537c
      210 +## Fase 5 — Correções                                         
      211 +                                                              
      212 +- [ ] **T-020** — Fix RN-008:`noite`deixa de ser lida,`diar
+iamente`passa a ser lida e hospedagem com                    
      213 +  diárias zero ou negativas é recusada                        
      214 +  - **Atende:** RN-008, RN-009; spec 4.2, 4.3 e 8; AMB-022, AM
          +B-023; D-004; plano 4.1 e DT-008                              
      215 +  - **Depende de:** T-011, T-012, T-014, T-015, T-018 · **sequ
          +encial**                                                      
      216 +  - **Altera:**`CalendarioViagem.ExtrairDiarias`(expressão n
          +ova do plano 4.1; devolve`int?`, `null`=                    
     … +48 lines (ctrl+o to expand)
  ⎿  Updated specs\001-motor-reembolso\DECISIONS.md +45
      10 
      11  ---
      12 
      13 +## D-004 — Diárias: sai "noite", entra "diariamente" e zero ou 
         +negativo é recusado (spec 1.3 → 1.4) ·`2026-12-17`           
      14 +                                                               
      15 +**Gatilho:** com as T-001 a T-019 concluídas, o autor releu a p
         +olítica do RH e pediu duas mudanças na                         
      16 +RN-008: tirar`noite`das palavras lidas e validar zero e negat
         +ivo, "pois não há como pagar por 0                             
      17 +diárias". Antes de editar, o Claude levantou que a spec 1.3 já 
         +tratava o zero como 1 (então "validar"                         
      18 +só mudava algo se a saída fosse outra), que`-2 diarias`era li
         +do como 2 e que`diariamente` era                              
      19 +rejeitado de propósito. O autor escolheu recusar só a despesa, 
         +com motivo novo, e aceitar                                     
      20 +`diariamente`como palavra.                                    
      21 +                                                               
      22 +**O que mudou na spec:**                                       
      23 +                                                               
      24 +| Regra                      | De                              
         +                                 | Para                        
         +                                                               
         +                                          |                    
      25 +| -------------------------- | --------------------------------
         +-------------------------------- | ----------------------------
         +---------------------------------------------------------------
         +----------------------------------------- |                    
      26 +| RN-008, AMB-022            | Palavras`diária`, `noite`e`pe
+rnoite`; `2 diariamente`valia 1 | Palavras`diária`, `pernoite +`e`diariamente`; `noite` não é lida (`3 noites`vale 1);`2 d
+iariamente`vale 2                        |                    
      27 +| RN-008, AMB-023 (**nova**) | Zero valia 1 diária;`-2 diarias +`era lido como 2                | Zero ou negativo (sinal`-`
         +colado ao número, não a uma palavra anterior) torna a quantidad
         +e inválida: só essa hospedagem é recusada |                    
      28 +| Seções 4.2 e 4.3           | 8 motivos                       
         +                                 | 9:`DIARIAS*INVALIDAS` (`rec
+usado`), modelo `Quantidade de diárias na descrição deve ser ma
+ior que zero; hospedagem recusada.`       |                    
      29 +| Seção 8                    | 6 regras eliminatórias          
         +                                 | 7: quantidade de diárias inv
         +álida entre a nota e o limite                                  
         +                                          |                    
      30 +| RN-009                     | Comprova viagem: valor positivo 
         +e data no período                | Também: quantidade de diária
         +s válida                                                       
         +                                          |                    
      31 +| Seção 7                    | —                               
         +                                 | 2 casos de borda novos; 3 aj
         +ustados (`noites`→`diarias`ou`pernoites`)                  
         +                                          |                    
      32 +| Seção 10                   | —                               
         +                                 | Pergunta ao RH sobre descriç
         +ões com `N noites`                                            
         +                                          |                    
      33 +                                                               
      34 +**Por quê:** pagar por zero diárias não faz sentido, e supor 1 
         +pagaria até R$ 250,00 por uma                                  
      35 +descrição que se contradiz. Rejeitar a solicitação inteira (RN-
         +012) derrubaria as outras despesas                             
      36 +por um erro de descrição; por isso só a hospedagem é recusada, 
         +e depois da nota, para que o`motivo`                         
      37 +siga a ordem da seção 8. A lista de palavras é decisão do autor
         +.                                                              
      38 +                                                               
      39 +**Ponto ainda a revisar:** o critério do sinal de menos foi pro
         +posto pelo Claude, não escolhido pelo                          
      40 +autor. O sinal só conta colado ao número e não a uma palavra an
         +terior, para que`Hotel Rio - 2 diarias`                      
      41 +(exemplo da própria spec) e`Hotel-2 diarias` continuem valendo + 2. Está como \_A revisar* na AMB-023.  
 42 +  
 43 +**O que isso invalidou:** código e testes da T-011 (`ExtrairDia
         +rias`: nova expressão e retorno `int?`;  
 44 +30 casos usam "noites"), T-012 e T-014 (fixtures e tratamento d
+e `null`), T-015 (regra nova na  
 45 +lista do `Motor`), T-002 (`Motivo` e modelo de justificativa),
+T-005 (mapeamento do motivo) e T-018  
 46 +(fixtures com "noites"). Os totais da seção 9 **não** mudam: `d
         +-013` ("Airbnb 3 noites", 22/07) passa a  
 47 +valer 1 diária, continua recusado por falta de nota e `em_viage
         +m` (22/07 é o check-in), e nenhuma  
 48 +outra despesa cai em 23 a 25/07. O arquivo `exemplos/despesas-e
         +xemplo.json` não é alterado.  
 49 +  
 … +11 lines (ctrl+o to expand)

● Confiro a região onde inseri a Fase 5 para garantir que os separadores ficaram
certos.

Searched for 1 pattern (ctrl+o to expand)

● Encontrei dois defeitos no tasks.md: falta o separador --- antes da Fase 5, e
o meu script de conclusão tinha apagado as linhas em branco entre as tasks,
erro meu. Vou corrigir os dois. · summary

● Bash(python - <<'EOF'
import re…)
⎿  Updated specs\001-motor-reembolso\tasks.md +18
92 - **Depende de:** T-002 · **paralela**
93 - **Aceite:** `RN003_ValorNegativo_Ignorado`; `RN003_ValorZe
           ro_Ignorado`
94 - **Commit:** e92d9eb
95 +  
 96 - [x] **T-007** — Recusa despesa fora do período
97 - **Atende:** RN-004, AMB-013, AMB-021
98 - **Depende de:** T-002 · **paralela**
99 - **Aceite:** `RN004_DatasLimite_Aceitas`; `RN004_ForaDoPeri
           odo_Recusada`;
100 `RN004_Hospedagem_ValeACheckIn` (check-in em 30/07 passa;
antes de `inicio` recusa)
101 - **Commit:** 561c00e
102 +  
 103 - [x] **T-008** — Recusa categoria fora da política
104 - **Atende:** RN-005
105 - **Depende de:** T-002 · **paralela**
106 - **Aceite:** `RN005_Coworking_Recusado`; `RN005_CategoriasD
           aPolitica_Passam`
107 - **Commit:** 4867656
108 +  
 109 - [x] **T-009** — Exige nota fiscal acima de R$ 100,00
110 - **Atende:** RN-007, AMB-004, AMB-005
111 - **Depende de:** T-002 · **paralela**
112 - **Aceite:** `RN007_SemNota_100_00_NaoExige`; `RN007_SemNot
           a_100_01_Recusa`;
113 `RN007_EmViagem_NaoMudaOPiso`
114 - **Commit:** ebb41e8
115 +  
 116 - [x] **T-010** — Resolve duplicatas e indica a despesa mantid
a
117 - **Atende:** RN-006, AMB-011, AMB-012
118 - **Depende de:** T-002 · **paralela**
...
121 `RN006_CategoriaEFornecedor_ComparadosPadronizados` (`ALIM
           ENTACAO` × `alimentacao`;
122 `Bistro Central` × `bistro-central`); `RN006_TresCopias_Ma
           ntemUma`
123 - **Commit:** 383c17a
124 +  
 125 - [x] **T-011** — Extrai a quantidade de diárias da descrição
126 - **Atende:** RN-008, AMB-010, AMB-019, AMB-022; plano 4.1 e
DT-006
127 - **Depende de:** T-002 · **paralela**
...
132 - **Nota:** `0 noites e 2 diarias` vale 1 (vale a primeira o
corrência, e zero vira 1). A T-012 acrescenta o
133 método de dias de viagem à mesma classe `CalendarioViagem`
(parcial).
134 - **Commit:** a558b06
135 +  
 136 - [x] **T-012** — Apura os dias de viagem
137 - **Atende:** RN-009, AMB-006, AMB-007, AMB-009, AMB-018
… +73 lines (ctrl+o to expand)

● Documentos prontos. Faço uma última checagem de consistência: as menções
restantes a noite nos documentos devem ser só as intencionais.

Ran 1 shell command (ctrl+o to expand)
● As menções restantes a noite são só as intencionais. Atualizo a memória do
projeto com o novo estado.

Ran 1 shell command, wrote 2 memories (ctrl+o to expand)

● Atualizei spec, plano, tasks e DECISIONS conforme você decidiu. Não toquei no
código e não fiz commit. O código ainda segue a spec 1.3 até a T-020 ser
executada.

O que você decidiu

- Zero ou negativo: só a despesa de hospedagem é recusada, com o motivo novo
  DIARIAS_INVALIDAS. A solicitação segue normalmente.
- diariamente: passa a valer como palavra, então 2 diariamente vale 2 diárias.
  Isso inverte a spec 1.3, que o rejeitava de propósito.
- noite: deixa de ser lida. 3 noites vale 1 diária.

O que mudou nos arquivos

- spec.md (specs/001-motor-reembolso/spec.md) (1.4):
  - RN-008 reescrita, com a tabela de exemplos passando de 15 para 20 linhas.
  - AMB-022 revista e AMB-023 nova.
  - Novo motivo DIARIAS_INVALIDAS na seção 4.2, com modelo de justificativa na
    4.3.
  - A seção 8 ganhou um passo 6: diárias inválidas entre a nota e o limite.
    Antes, 0 noites valia 1 diária.
  - A RN-009 agora exige quantidade de diárias válida para comprovar viagem.
  - Dois casos de borda novos, três ajustados, e uma pergunta ao RH na seção
    10 sobre "noites".
- plan.md (specs/001-motor-reembolso/plan.md) (1.2): nova expressão regular na
  seção 4.1 e DT-008 (regra eliminatória RegraDiariasValidas; ExtrairDiarias
  passa a devolver int?).
- tasks.md (specs/001-motor-reembolso/tasks.md) (1.3):
  - A T-020 ficou numa nova "Fase 5 — Correções", sequencial. Ela altera de
    uma vez a T-002, a T-005, a T-011, a T-012, a T-014 e a T-015, por causa
    da mudança de assinatura.
  - A fase do envelope virou Fase 6, e as novas tasks dele começam em T-021.
  - RN-008, RN-009 e a spec 4.3 voltaram a [ ] na tabela de cobertura.
- DECISIONS.md (specs/001-motor-reembolso/DECISIONS.md): entrada D-004, com
  tabela de mudanças e o que foi invalidado.

Pontos que merecem sua atenção

1. O critério do sinal de menos é proposta minha. O sinal só conta se estiver
   colado ao número e não a uma palavra anterior. Assim Hotel -2 diarias é
   negativo, enquanto Hotel Rio - 2 diarias e Hotel-2 diarias continuam
   valendo 2. Sem isso, o próprio exemplo da spec seria recusado. Marquei como
   A revisar na AMB-023 e na D-004. Se preferir outro critério, mudam a
   expressão e três linhas da tabela.
2. O exemplo do enunciado não muda de resultado. d-013 ("Airbnb 3 noites",
   22/07) passa a valer 1 diária e continua recusado por falta de nota e em
   viagem. Nenhuma outra despesa cai em 23 a 25/07. Os totais da seção 9 e o
   R$ 815,43 ficam iguais, e não alterei exemplos/despesas-exemplo.json.
3. Efeito colateral na T-018: fixtures com "noites" nos testes das T-011,
   T-012, T-014 e T-018 vão precisar de ajuste. Isso está no escopo da T-020.
   O teste RN008_EscritasVariadasDeDiarias_2_3_1_1 passa a se chamar
   ...\_2_3_1_2_1.
4. Defeito antigo corrigido: no tasks.md, o script que usei para marcar as
   tasks como concluídas tinha apagado as linhas em branco entre elas.
   Restaurei.

Os arquivos estão prontos para commit, por exemplo docs(spec): spec 1.4 —
diárias: sai "noite", entra "diariamente", zero/negativo recusa (D-004). Posso
commitar e executar a T-020 em seguida, se quiser.
