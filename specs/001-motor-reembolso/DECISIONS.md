# Log de Decisões e Mudanças de Spec

> Uma entrada **toda vez** que a spec mudar. Este arquivo é a prova de que a spec
> foi tratada como artefato vivo e não como cerimônia de abertura.
>
> Spec que não muda em dois dias é spec que ninguém consultou. Mudança não é
> demérito — mudança não registrada é.

Ordem cronológica inversa: a mais recente primeiro.

---

## D-002 — Sete lacunas encontradas na revisão contra o exemplo (spec 1.1 → 1.2) · `2026-12-17`

**Gatilho:** antes de implementar, pedi ao Claude para cruzar o `despesas-exemplo.json`, a política
do RH e as AMBs. Ele apontou sete cenários que a spec 1.1 deixava para o código decidir (G1 a G7).
Aceitei as sete, com os ajustes abaixo. No mesmo passo revisei as 19 AMBs que estavam *A revisar*:
todas confirmadas sem mudança de conteúdo e agora marcadas *Decidida*.

**O que mudou na spec:**

| Regra | De | Para |
|---|---|---|
| RN-002 (AMB-020, **nova**) | Ignorava caixa, acento e espaços nas pontas; `transporte urbano` era categoria fora da política | Espaços e caracteres que não são letra nem dígito, no meio do texto, viram `_`; `transporteurbano` continua fora da política. O padrão exato fica no `plan.md` (4.1) |
| RN-004, RN-011 (AMB-021, **nova**) | Hospedagem com check-in no período e diárias além de `fim` não estava registrada | Vale a data do check-in: paga as diárias inteiras. Registrada como caso de borda e pergunta ao RH |
| RN-008 (AMB-022, **nova**) | "Número imediatamente antes de diaria(s) ou noite(s)" | Número inteiro, espaços opcionais, palavra inteira `diária`, `noite` ou `pernoite`; decimal, número colado em letra e palavra maior não valem. Tabela de 15 exemplos |
| RN-006 (AMB-011) | Fornecedor comparado só sem caixa e espaços nas pontas; categoria sem padronizar | Categoria e fornecedor comparados já padronizados (RN-002) |
| RN-011, seção 4.2 | `limite_aplicado` da hospedagem não definido | R$ 250,00 × diárias (`d-010` → 500,00) |
| Seção 9 | Só `status`, `motivo` e valores | Duas colunas novas: `em_viagem` e `limite_aplicado` (`d-010`, `d-011` e `d-013` em viagem) |
| Seção 4.3 (**nova**) | `justificativa` livre, com um exemplo | Um modelo de texto exato por `motivo`; a justificativa do `d-002` passou a citar a categoria |

Também mudaram a seção 7 (oito casos de borda novos), a seção 10 (duas perguntas ao RH) e os
critérios da seção 9 (justificativa idêntica ao modelo). Os três casos de borda que não vieram
das G1 a G7 (`R$ 0,004`, `categoria: ""` e três cópias) decorrem de regras já decididas e só
estavam sem registro.

**Por quê:** com a spec 1.1, duas execuções corretas poderiam divergir: uma recusaria
`Transporte-Urbano`, outra aceitaria; `2diarias` ou `3 pernoites` dependeriam de como cada um
escrevesse a leitura; e o teste que compara o texto da justificativa (plano, DT-004) não tinha
texto de referência. Cada uma dessas decisões estava só no chat, o que a regra 2 do desafio proíbe.

**O que isso invalidou:** nenhum código nem teste (ainda não existem). No `plan.md` entram a seção
4.1 (padrões de texto), o componente `ModelosJustificativa` e as decisões DT-006 e DT-007. Os
totais da seção 9 não mudam (R$ 815,43).

**Tasks afetadas:** T-002 (modelos de justificativa e formatação de data), T-003 (separadores),
T-007 (check-in), T-010 (chave padronizada), T-011 (pernoite, espaços, palavra inteira), T-014
(`limite_aplicado`), T-017 (novas colunas) e T-018 (casos de borda novos); tabela de cobertura
atualizada. Nenhuma task nova.

**Custo:** 4 arquivos (`spec.md`, `plan.md`, `tasks.md`, `DECISIONS.md`).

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
