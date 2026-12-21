# CLAUDE.md

> Este arquivo é lido pelo Claude Code no início de toda sessão. É onde moram as
> convenções que você não quer repetir em todo prompt. Mantenha curto.

## O projeto

Motor de cálculo de reembolso de despesas corporativas. CLI que lê um JSON de
despesas e emite um JSON com o valor reembolsável e a justificativa de cada item.

## Fonte da verdade

`specs/001-motor-reembolso/spec.md` define **o que** o sistema faz.
`specs/001-motor-reembolso/plan.md` define **como**.
`specs/001-motor-reembolso/tasks.md` define **em que ordem**.

Quando o código e a spec discordarem, a spec está certa e o código é o bug —
a menos que a spec esteja errada, e nesse caso corrigimos a spec primeiro e
registramos em `DECISIONS.md`.

**Antes de implementar qualquer coisa, leia a task correspondente em `tasks.md`.**
Se o que eu pedi não está coberto por nenhuma task, me avise em vez de implementar.

## Regras de trabalho

- Toda regra de negócio vive na spec, não no chat e não em comentário de código.
- Se eu te explicar uma regra que não está na spec, **pare e me diga isso** antes
  de escrever código. Isso é um bug de spec.
- Todo commit referencia uma task: `feat(T-003): <descrição>`.
  Mudanças de documentação: `docs(spec):`, `docs(plan):`, `docs(tasks):`.
- Nenhuma regra de negócio entra sem teste.

## Stack e comandos

- Linguagem: C# sobre .NET 10, testes com xUnit (detalhes e motivos em `plan.md`, seção 1).
- Rodar: `dotnet run --project src/Reembolso.Cli -- calcular --input exemplos/despesas-exemplo.json --output resultado.json`
- Testes: `dotnet test` (uma regra: `dotnet test --filter "FullyQualifiedName~RN010"`)
- Lint/format: `dotnet format --verify-no-changes`; avisos de compilação são erros (`TreatWarningsAsErrors`).

## Convenções de código

A arquitetura e as decisões técnicas estão em `plan.md`; aqui só o que não se pode esquecer.

- Nomes de domínio e de testes em português. Testes: `RNxxx_Descricao`, com o número da regra da spec.
- `Reembolso.Core` é puro: sem JSON, arquivo, console, relógio nem cultura. `Reembolso.Cli` é fino
  (argumentos, JSON, gravação). A dependência é só `Cli → Core`.
- Textos de justificativa só em `ModelosJustificativa`; um método por modelo da spec 4.3.
- Política só em `Politica.V3`; nenhuma regra usa número literal.
- Regras eliminatórias implementam `IRegraEliminatoria`; a ordem das regras é definida só no `Motor`.
- Erro de entrada: mensagem em `stderr` e código de saída 1; uso incorreto, 2 (`plan.md`, DT-005).
- Valores monetários: `decimal`, arredondado com `Math.Round(v, 2, MidpointRounding.AwayFromZero)` (RN-001).
  Nunca `double`.

## Fora de escopo

Não implemente (spec, seção 3): pagamento ou integração com folha/banco/contabilidade; fluxo de aprovação
humana ou revisão manual; validação da nota fiscal em si; histórico entre execuções; mais de um colaborador
por solicitação; busca de taxas de câmbio (só se converte com o arquivo `--cambio`); abatimento de estornos do
total; limites por cargo ou cidade (por centro de custo, sim); calendário de fins de semana e feriados; fila de
aprovação de itens acima de R$ 500 (D-008).
