# Log de Decisões e Mudanças de Spec

> Uma entrada **toda vez** que a spec mudar. Este arquivo é a prova de que a spec
> foi tratada como artefato vivo e não como cerimônia de abertura.
>
> Spec que não muda em dois dias é spec que ninguém consultou. Mudança não é
> demérito — mudança não registrada é.

Ordem cronológica inversa: a mais recente primeiro.

---

## D-005 — Diárias: `noite` volta, vale a maior ocorrência válida e a mantida de hospedagem é a de diárias válidas (spec 1.4 → 1.5) · `2026-12-17`

**Gatilho:** com a T-020 ainda por fazer, o autor revisou o exemplo `d-013` ("Airbnb 3 noites") e viu
que `noite` não devia ter saído da lista de palavras: a falha real da spec 1.4 era tratar
`0 diarias e 2 pernoites` como inválida só porque a primeira ocorrência é zero. O Claude levantou nove
lacunas ao redor dessa regra (zero e negativo, número absurdo ao lado de um válido, número que estoura
`int`, duplicata de hospedagem com diárias inválidas, entre outras); o autor aprovou as propostas dos
itens 1, 2 e 4, decidiu o 3 (sem ocorrência vale 1; só diárias declaradas e inválidas recusam) e o 5
(juntar as duas cópias na que tem diárias válidas, com a nota da outra), aceitou o risco do item 7 e
dispensou o 6 (sinal de menos Unicode).

**O que mudou na spec:**

| Regra                              | De                                                                                 | Para                                                                                                                                                                       |
| ---------------------------------- | ---------------------------------------------------------------------------------- | -------------------------------------------------------------------------------------------------------------------------------------------------------------------------- |
| RN-008, AMB-022                    | Palavras `diária`, `pernoite` e `diariamente`; `noite` não é lida; vale a primeira | Também `noite(s)`; valem todas as ocorrências entre 1 e os dias do período, e vale a **maior**                                                                             |
| RN-008, AMB-019, AMB-023           | Zero ou negativo na primeira ocorrência recusa; número absurdo vale 1              | Zero, negativo e absurdo são descartados; recusa só se há ocorrências e nenhuma vale; sem ocorrência continua valendo 1                                                    |
| RN-006, RN-007, AMB-024 (**nova**) | A mantida é a primeira com nota, sem olhar a descrição                             | Na hospedagem, a primeira com diárias válidas (preferindo a que tem nota); a mantida herda a nota de qualquer cópia do grupo                                               |
| Seções 4.2 e 4.3                   | `DIARIAS_INVALIDAS`: zero ou negativa; modelo "deve ser maior que zero"            | Só diárias inválidas; modelo `Quantidade de diárias inválida na descrição; hospedagem recusada.`                                                                           |
| Seção 7                            | 2 casos de diárias; "4 noites" valia 1; `99999999 diarias` pagava 1 diária         | `4 noites` vale 4; `99999999 diarias` recusa; 5 casos novos (sem quantidade, zero ao lado de válida, maior, absurdo ao lado de válida, cópia com nota e diárias inválidas) |
| Seção 8                            | —                                                                                  | A quantidade de diárias é lida antes de escolher a mantida                                                                                                                 |
| Seção 10                           | Pergunta sobre `N noites`                                                          | Três perguntas: várias quantidades, descrição sem diárias, cópias mescladas                                                                                                |

**Por quê:** zero ao lado de uma quantidade válida é um dado parcialmente bom, e recusar a hospedagem
inteira pune quem declarou as diárias. Pela mesma razão o número absurdo é descartado antes de
escolher a maior; do contrário `99999999 diarias e 2 pernoites` perderia o 2. Sem ocorrência
nenhuma a descrição não declarou nada contraditório, e vale 1, como na 1.3. Já a escolha da mantida
pela nota deixava a RN-008 recusar o único registro que tinha nota, ficando a cópia válida como
duplicata: nada seria pago por uma despesa que existe nos dois lançamentos. A mesclagem só vale para
cópias pela RN-006; juntar hospedagens que diferem em valor contradiria a pergunta da seção 10 sobre
duas hospedagens na mesma noite.

**O que isso invalidou:** código e testes da T-011 (`ExtrairDiarias`: todas as ocorrências, `noite`,
`int?`), T-010 (`ResolvedorDuplicatas` passa a ler as diárias e a informar a nota herdada), T-009
(`RegraNotaFiscal`), T-012 e T-014 (fixtures e `null`), T-015 (regra nova na lista do `Motor`), T-002
(`Motivo` e modelo), T-005 (mapeamento) e T-018 (casos de borda). Os totais da seção 9 **não**
mudam: `d-013` volta a valer 3 diárias (como na spec 1.3), continua recusado por falta de nota e
`em_viagem` (22 a 25/07, sem outra despesa nessas datas). O código atual ainda segue a spec 1.3.

**Confirmado depois, no mesmo dia:** (1) o critério do sinal de menos, que era _A revisar_ desde a
D-004: `-` colado ao número é negativo, e `-2` difere de `- 2`; a AMB-023 passou a _Decidida_. (2) O
texto do modelo de `DIARIAS_INVALIDAS`: o autor aprovou a proposta `Quantidade de diárias não
identificada ou inválida na descrição`, mas ela supunha recusar a descrição sem diárias; com a
decisão de que ela vale 1, "não identificada" ficaria errada, então o texto passou a `Quantidade de
diárias inválida na descrição; hospedagem recusada.`, e o autor manteve essa redação.

**Risco aceito:** com "vale a maior", um número solto seguido de `noite` (ex.:
`dia 22 noite, 2 diarias`) vale 22 até o teto dos dias do período (plano, seção 7).

**Tasks afetadas:** T-020, reescrita para a spec 1.5 (ainda não executada, então não há task nova); a
tabela de cobertura volta RN-006 e RN-007 a `[ ]` junto com RN-008, RN-009 e a spec 4.3.

**Custo:** 4 arquivos de documentação (`spec.md`, `plan.md`, `tasks.md`, `DECISIONS.md`) e, na T-020,
cerca de 12 arquivos de código e teste (T-009, T-010 e `RegraNotaFiscal` entram além dos da D-004).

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
