# Log de Decisões e Mudanças de Spec

> Uma entrada **toda vez** que a spec mudar. Este arquivo é a prova de que a spec
> foi tratada como artefato vivo e não como cerimônia de abertura.
>
> Spec que não muda em dois dias é spec que ninguém consultou. Mudança não é
> demérito — mudança não registrada é.

Ordem cronológica inversa: a mais recente primeiro.

---

## D-001 — Três buracos encontrados no planejamento (spec 1.0 → 1.1) · `2026-12-16`

**Gatilho:** ao escrever o `plan.md`, o Claude apontou três situações que a spec 1.0 não decidia
ou decidia mal. Aceitei as três propostas.

**O que mudou na spec:**

| Regra | De | Para |
|---|---|---|
| RN-009 (AMB-018) | Toda hospedagem válida comprovava viagem, inclusive uma cópia recusada | Entre duplicadas, só a mantida comprova |
| RN-008 (AMB-019) | Qualquer número de diárias era aceito | Número maior que os dias do período vale 1 |
| RN-012 | Não dizia se texto vazio era válido | `id` vazio é inválido; os demais textos podem ser vazios |

Também mudaram as seções 7 (quatro casos de borda novos) e 8 (dias de viagem apurados depois de
descartar as cópias).

**Por quê:** uma cópia recusada podia ampliar limites; um número absurdo na descrição quebraria o
cálculo das datas e inflaria o limite de hospedagem; e a validação de texto vazio ficaria decidida
só no código.

**O que isso invalidou:** nenhum código nem teste (ainda não existem). No `plan.md`, o cálculo dos
dias de viagem passa a depender do resultado das duplicatas. Os valores esperados da seção 9 da
spec não mudam.

**Tasks afetadas:** nenhuma; o `tasks.md` ainda não foi escrito e já nasce sobre a spec 1.1.

**Custo:** 3 arquivos (`spec.md`, `plan.md`, `DECISIONS.md`).
