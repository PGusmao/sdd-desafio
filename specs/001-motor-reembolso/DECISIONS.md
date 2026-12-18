# Log de Decisões e Mudanças de Spec

> Uma entrada **toda vez** que a spec mudar. Este arquivo é a prova de que a spec
> foi tratada como artefato vivo e não como cerimônia de abertura.
>
> Spec que não muda em dois dias é spec que ninguém consultou. Mudança não é
> demérito — mudança não registrada é.

Ordem cronológica inversa: a mais recente primeiro.

---

## D-004 — Diárias: sai "noite", entra "diariamente" e zero ou negativo é recusado (spec 1.3 → 1.4) · `2026-12-17`

**Gatilho:** com as T-001 a T-019 concluídas, o autor releu a política do RH e pediu duas mudanças na
RN-008: tirar `noite` das palavras lidas e validar zero e negativo, "pois não há como pagar por 0
diárias". Antes de editar, o Claude levantou que a spec 1.3 já tratava o zero como 1 (então "validar"
só mudava algo se a saída fosse outra), que `-2 diarias` era lido como 2 e que `diariamente` era
rejeitado de propósito. O autor escolheu recusar só a despesa, com motivo novo, e aceitar
`diariamente` como palavra.

**O que mudou na spec:**

| Regra                      | De                                                               | Para                                                                                                                                 |
| -------------------------- | ---------------------------------------------------------------- | ------------------------------------------------------------------------------------------------------------------------------------ |
| RN-008, AMB-022            | Palavras `diária`, `noite` e `pernoite`; `2 diariamente` valia 1 | Palavras `diária`, `pernoite` e `diariamente`; `noite` não é lida (`3 noites` vale 1); `2 diariamente` vale 2                        |
| RN-008, AMB-023 (**nova**) | Zero valia 1 diária; `-2 diarias` era lido como 2                | Zero ou negativo (sinal `-` colado ao número, não a uma palavra anterior) torna a quantidade inválida: só essa hospedagem é recusada |
| Seções 4.2 e 4.3           | 8 motivos                                                        | 9: `DIARIAS_INVALIDAS` (`recusado`), modelo `Quantidade de diárias na descrição deve ser maior que zero; hospedagem recusada.`       |
| Seção 8                    | 6 regras eliminatórias                                           | 7: quantidade de diárias inválida entre a nota e o limite                                                                            |
| RN-009                     | Comprova viagem: valor positivo e data no período                | Também: quantidade de diárias válida                                                                                                 |
| Seção 7                    | —                                                                | 2 casos de borda novos; 3 ajustados (`noites` → `diarias` ou `pernoites`)                                                            |
| Seção 10                   | —                                                                | Pergunta ao RH sobre descrições com `N noites`                                                                                       |

**Por quê:** pagar por zero diárias não faz sentido, e supor 1 pagaria até R$ 250,00 por uma
descrição que se contradiz. Rejeitar a solicitação inteira (RN-012) derrubaria as outras despesas
por um erro de descrição; por isso só a hospedagem é recusada, e depois da nota, para que o `motivo`
siga a ordem da seção 8. A lista de palavras é decisão do autor.

**Ponto ainda a revisar:** o critério do sinal de menos foi proposto pelo Claude, não escolhido pelo
autor. O sinal só conta colado ao número e não a uma palavra anterior, para que `Hotel Rio - 2 diarias`
(exemplo da própria spec) e `Hotel-2 diarias` continuem valendo 2. Está como _A revisar_ na AMB-023.

**O que isso invalidou:** código e testes da T-011 (`ExtrairDiarias`: nova expressão e retorno `int?`;
30 casos usam "noites"), T-012 e T-014 (fixtures e tratamento de `null`), T-015 (regra nova na
lista do `Motor`), T-002 (`Motivo` e modelo de justificativa), T-005 (mapeamento do motivo) e T-018
(fixtures com "noites"). Os totais da seção 9 **não** mudam: `d-013` ("Airbnb 3 noites", 22/07) passa a
valer 1 diária, continua recusado por falta de nota e `em_viagem` (22/07 é o check-in), e nenhuma
outra despesa cai em 23 a 25/07. O arquivo `exemplos/despesas-exemplo.json` não é alterado.

**Tasks afetadas:** T-020 (nova, correção) e a tabela de cobertura (RN-008, RN-009 e spec 4.3 voltam
a `[ ]` até a T-020). O código atual segue a spec 1.3 até a T-020 ser integrada.

**Custo:** 4 arquivos de documentação (`spec.md`, `plan.md`, `tasks.md`, `DECISIONS.md`) e, na T-020,
cerca de 10 arquivos de código e teste.

---

## D-003 — Ponto médio do arredondamento (spec 1.2 → 1.3) · `2026-12-17`

**Gatilho:** ao implementar a T-003, o Claude testou o código trocando o modo de arredondamento e
só um caso quebrou. O exemplo da RN-001 (`33.335` → `33,34`) dá o mesmo resultado em "metade para
cima" e em "metade para o centavo par", porque o dígito anterior é ímpar; quem distingue é
`0.005`. Além disso, "metade para cima" não dizia o que acontece com negativos, e o código
(e o `plan.md`) já arredondava afastando-se de zero. Era regra decidida no código, não na spec.
Aceitei as duas correções.

**O que mudou na spec:**

| Regra | De | Para |
|---|---|---|
| RN-001, AMB-016 | "Metade para cima"; sem dizer nada sobre negativos | O meio centavo vai para o centavo de maior módulo, também nos negativos |
| RN-001 (aceite) | `33.333` → 33,33 e `33.335` → 33,34 | Também `0.005` → 0,01 e `-45.005` → −45,01 |

**Por quê:** a regra só estava testada por um exemplo que aceita duas implementações. O efeito dos
negativos é pequeno: só aparece no `valor_solicitado` de um item `ignorado` (RN-003), que não entra
nos totais. Mas a spec é quem decide, e não o código.

**O que isso invalidou:** nada. O código da T-003 já se comportava assim; só faltava o teste do
caso negativo (`-45.005`), acrescentado no commit `test(T-003)` desta mudança. O `plan.md` já
dizia `AwayFromZero`.

**Tasks afetadas:** T-003 (aceite com os dois casos novos). Nenhuma outra.

**Custo:** 4 arquivos (`spec.md`, `DECISIONS.md`, `tasks.md` e o teste da T-003).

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
