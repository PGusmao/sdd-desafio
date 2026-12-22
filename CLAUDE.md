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
- Rodar: `dotnet run --project src/Reembolso.Cli -- calcular --input exemplos/despesas-exemplo.json --politica exemplos/politica-padrao.json --cambio Envelope-02/cambio.json --output resultado.json`
- Testes: `dotnet test` (uma regra: `dotnet test --filter "FullyQualifiedName~RN010"`)
- Lint/format: `dotnet format --verify-no-changes`; avisos de compilação são erros (`TreatWarningsAsErrors`).

## Convenções de código

A arquitetura e as decisões técnicas estão em `plan.md`; aqui só o que não se pode esquecer.

- Nomes de domínio e de testes em português. Testes: `RNxxx_Descricao`, com o número da regra da spec.
- `Reembolso.Core` é puro: sem JSON, arquivo, console, relógio nem cultura. `Reembolso.Cli` é fino
  (argumentos, JSON, gravação). A dependência é só `Cli → Core`.
- Textos de justificativa só em `ModelosJustificativa`; um método por modelo da spec 4.3.
- A política vem só do arquivo `--politica` (e o câmbio de `--cambio`); não há política no código. Regras consultam a
  `PoliticaAplicada` (RN-013); nenhuma usa número literal. Categorias são texto padronizado (`CategoriasPolitica` só
  nomeia `hospedagem`); não há enum de categoria.
- Regras eliminatórias implementam `IRegraEliminatoria`; a ordem das regras é definida só no `Motor`.
- Erro de entrada: mensagem em `stderr` e código de saída 1; uso incorreto, 2 (`plan.md`, DT-005).
- Valores monetários: `decimal`, arredondado com `Math.Round(v, 2, MidpointRounding.AwayFromZero)` (RN-001).
  Nunca `double`.

## Fora de escopo

Copiado da spec, seção 3. O sistema:

- Não efetua pagamento nem se integra a folha, banco ou contabilidade.
- Não tem fluxo de aprovação humana, contestação ou revisão manual: todo item sai decidido.
- Não valida a nota fiscal em si (autenticidade, valor, emitente); confia no indicador informado.
- Não guarda histórico: não detecta duplicata entre execuções ou entre períodos diferentes.
- Não processa mais de um colaborador por solicitação.
- Não busca taxas de câmbio: converte só com a tabela informada (RN-014); os limites são sempre em reais.
- Não abate estornos do total a pagar (ver AMB-015).
- Não diferencia limites por cargo ou cidade; por centro de custo, sim (RN-013).
- Não considera calendário de fins de semana e feriados; a taxa de um dia sem cotação vem da última cotação anterior da tabela (RN-014), sem consultar calendário.
- Não tem a fila de aprovação de itens acima de R$ 500 (item C do envelope; D-008).
