> /clear

> <ide_opened_file>The user opened the file
> c:\estudo\IA\sdd-desafio\specs\001-motor-reembolso\plan.md in the IDE. This
> may or may not be related to the current task.</ide_opened_file>

> Baseado no @DESAFIO.md , preciso que me ajude a implementar um SPEC (
> @specs/001-motor-reembolso/spec.md) ja foi iniciado o levantamento.
> toda definição técnica deve ser colocada apenas no
> @specs/001-motor-reembolso/plan.md
> ⎿  Read DESAFIO.md (216 lines)
> ⎿  Read specs\001-motor-reembolso\spec.md (104 lines)
> ⎿  Read specs\001-motor-reembolso\plan.md (69 lines)

● Vou ler o exemplo de entrada, a rubrica e o restante do repositório antes de
escrever.

Ran 1 shell command (ctrl+o to expand)

● Encontrei mais de oito ambiguidades na política; vou perguntar as que mais
afetam o resultado e propor respostas para as demais na spec. · summary

● Answered Claude's questions:
⎿  · A política amplia os limites em 50% para quem está "em viagem", mas a
entrada não tem esse campo. Como o sistema decide que houve viagem? → Há
hospedagem na data (Recomendado)
· Há lançamentos como "Hotel Rio - 2 diarias" (R$ 480) e "Airbnb 3 noites"
(R$ 690), mas nenhum campo com a quantidade de diárias. Como aplicar o
limite de R$ 250 por diária? → Ler da descrição (Recomendado)
· Nota fiscal é obrigatória "acima de R$ 100" (R$ 100,00 exatos dispensa;
R$ 100,01 exige). O que fazer com um item acima disso e sem nota? → Recusar
o item (Recomendado)
· d-006 e d-007 são iguais (mesmo dia, categoria, fornecedor e valor: R$
54,90). O que é duplicata e como tratar? → Paga 1, recusa as cópias
(Recomendado)

● Answered Claude's questions:
⎿  · Você decidiu que há viagem quando uma hospedagem cobre a data. Para uma
hospedagem datada em 14/07 com 2 diárias, quais dias recebem o limite
ampliado? → 14, 15 e 16 (Recomendado)
· Em viagem, quais limites sobem 50%? Atenção: a própria hospedagem é o que
prova a viagem. → Só alimentação e transporte
· d-009 é um estorno de R$ -45,00 em transporte no dia 11/07. O que fazer
com valores negativos? → Ignorar e sinalizar
· d-011 vale R$ 33,333 (três casas decimais). Como tratar? → Arredondar na
entrada (Recomendado)

● Com as oito respostas, escrevo a spec agora, só com o quê e o porquê. Nas
decisões que você não tomou, marco a minha proposta como a revisar.

● Write(specs\001-motor-reembolso\spec.md)
⎿  Added 375 lines, removed 44 lines
1 # Spec — Motor de Cálculo de Reembolso
2
3 -**Versão:** 1.0 · **Status:** rascunho · **Última alteração:** - `<data>`  
 3 +**Versão:** 1.0 · **Status:** rascunho · **Última alteração:** + 2026-12-16  
 4
5 -> **Regra de ouro deste arquivo:** ele descreve o QUÊ e o PORQ
-UÊ. Nenhuma linha  
 6 -> aqui pode citar linguagem, biblioteca, classe, função ou est
-rutura de pasta.  
 7 -> Se apareceu solução, o lugar dela é o `plan.md`.  
 8 ->  
 9 -> **Teste de aceitação da própria spec:** uma pessoa que nunca - viu o projeto  
 10 -> consegue, lendo só este arquivo, verificar se o sistema está - correto?  
 11 -  
 5 ---
6
7 ## 1. Problema
8
9 Atualmente o time financeiro valida manualmente em planilhas c
ada solicitação de reembolso.
17 -O processo é feito item a item, analisando se os itens estão d
-e políticas de reembolso.  
 10 +O processo é feito item a item, analisando se os itens estão d
+e acordo com a política de reembolso.  
 11 O processo demanda bastante tempo e está sujeito a falha human
a, acarretando possíveis erros na aprovação ou rejeição.
12
13 ## 2. Objetivo
14
22 -O processo de solicitação de reembolso passa a ser validado au
-tomaticamente de acordo com as políticas de reembolso.  
 15 +A solicitação de reembolso passa a ser validada automaticament
+e: dadas as despesas de um  
 16 +colaborador num período, o sistema decide quanto é reembolsáve
+l em cada item e justifica  
 17 +cada decisão. A mesma entrada produz sempre a mesma saída.  
 18
19 ## 3. Fora de escopo
20
26 -<Lista explícita. Este bloco vale ponto: ele impede o agente d
-e inventar feature  
 27 -e impede você de mover a trave depois.>  
 21 +O sistema:  
 22
29 -- Não faz `<...>`  
 30 -- Não faz `<...>`  
 23 +- Não efetua pagamento nem se integra a folha, banco ou contab
+ilidade.  
 24 +- Não tem fluxo de aprovação humana, contestação ou revisão ma
+nual: todo item sai decidido.  
 25 +- Não valida a nota fiscal em si (autenticidade, valor, emiten
+te); confia no indicador informado.  
 26 +- Não guarda histórico: não detecta duplicata entre execuções
+ou entre períodos diferentes.  
 27 +- Não processa mais de um colaborador por solicitação.  
 28 +- Não converte moedas; todos os valores são em reais.  
 29 +- Não abate estornos do total a pagar (ver AMB-015).  
 30 +- Não diferencia limites por cargo, centro de custo ou cidade.
31 +- Não considera calendário de fins de semana e feriados.  
 32
33 ## 4. Entrada e saída
34
34 -**Entrada:** conforme `exemplos/despesas-exemplo.json`. Campos - e significado:  
 35 +A solicitação é um arquivo no formato de `exemplos/despesas-ex
          +emplo.json`; o resultado é um  
 36 +arquivo JSON. O sistema é acionado por linha de comando:  
 37
38 +`                                                           
       39 +<comando> calcular --input despesas.json --output resultado.js
          +on                                                            
       40 +`  
 41 +  
 42 +### 4.1 Entrada  
 43 +  
 44 | Campo | Tipo | Significado | Obrigatório |
45 | ----- | ---- | ----------- | ----------- |
38 -| | | | |  
 46 +| `colaborador.id` | texto | Identificador do colaborador | si
+m |  
 47 +| `colaborador.nome` | texto | Nome do colaborador | sim |  
 48 +| `colaborador.centro_custo` | texto | Centro de custo (inform
+ativo) | sim |  
 49 +| `periodo.competencia` | texto `AAAA-MM` | Rótulo da competên
+cia (informativo) | sim |  
 50 +| `periodo.inicio` | data `AAAA-MM-DD` | Primeiro dia aceito | + sim |  
 51 +| `periodo.fim` | data `AAAA-MM-DD` | Último dia aceito | sim
+|  
 52 +| `despesas` | lista | Despesas lançadas; pode ser vazia | sim + |  
 53 +| `despesas[].id` | texto | Identificador, único na solicitaçã
+o | sim |  
 54 +| `despesas[].data` | data `AAAA-MM-DD` | Data da despesa; na
+hospedagem, o check-in | sim |  
 55 +| `despesas[].categoria` | texto | Categoria declarada | sim |
56 +| `despesas[].descricao` | texto | Descrição livre; na hospeda
+gem, informa a quantidade de diárias | sim |  
 57 +| `despesas[].fornecedor` | texto | Fornecedor | sim |  
 58 +| `despesas[].valor` | número | Valor em reais | sim |  
 59 +| `despesas[].tem_nota_fiscal` | verdadeiro/falso | Há nota fi
+scal | sim |  
 60
40 -**Saída:** definida por mim. Estrutura e significado de cada c
-ampo:  
 61 +Campos não listados são ignorados.  
 62
63 +### 4.2 Saída  
 64 +  
 65 | Campo | Tipo | Significado |
66 | ----- | ---- | ----------- |
44 -| | | |  
 67 +| `colaborador`, `periodo` | objeto | Copiados da entrada |  
 68 +| `resumo.total_solicitado` | número | Soma dos valores (arred
+ondados) dos itens não `ignorado` |  
 69 +| `resumo.total_reembolsavel` | número | Soma de `valor_reembo
          +lsavel` |  
 70 +| `resumo.total_nao_reembolsavel` | número | `total_solicitado
          +` − `total_reembolsavel` |  
 71 +| `itens` | lista | Um resultado por despesa, na ordem da entr
+ada |  
 72 +| `itens[].id`, `data`, `categoria` | texto | Identificam a de
+spesa; `categoria` já padronizada (RN-002) |  
 73 +| `itens[].valor_solicitado` | número | Valor arredondado (RN-
+001) |  
 74 +| `itens[].valor_reembolsavel` | número | Quanto será reembols
+ado |  
 75 +| `itens[].status` | texto | `aprovado`, `parcial`, `recusado` + ou `ignorado` |  
 76 +| `itens[].motivo` | texto | Código do motivo (tabela abaixo)
+|  
 77 +| `itens[].justificativa` | texto | Frase em português com a r
+azão e os números usados |  
 78 +| `itens[].em_viagem` | verdadeiro/falso | A data do item é di
+a de viagem (RN-009) |  
 79 +| `itens[].limite_aplicado` | número ou nulo | Limite usado; n
+ulo se o item não chegou à fase de limite |  
 80
46 -<Cole um exemplo de saída para uma entrada pequena. Vale mais
-que três parágrafos.>  
 81 +Valores monetários têm no máximo duas casas decimais.  
 82
83 +| `motivo` | `status` | Quando |  
 84 +| -------- | -------- | ------ |  
 85 +| `DENTRO_DO_LIMITE` | `aprovado` | Pago integralmente |  
 86 +| `LIMITE_EXCEDIDO` | `parcial` | Pago só o que cabia no limit
+e |  
 87 +| `LIMITE_ESGOTADO` | `recusado` | O limite do dia já foi cons
+umido por itens anteriores |  
 88 +| `SEM_NOTA_FISCAL` | `recusado` | Exigia nota e não tem |  
 89 +| `DUPLICATA` | `recusado` | Cópia de outra despesa; a justifi
+cativa cita o `id` da mantida |  
 90 +| `CATEGORIA_NAO_REEMBOLSAVEL` | `recusado` | Categoria fora d
+a política |  
 91 +| `FORA_DO_PERIODO` | `recusado` | Data fora do período |  
 92 +| `VALOR_NAO_POSITIVO` | `ignorado` | Valor zero ou negativo |
93 +  
 94 +Exemplo (despesas `d-001` e `d-002` do arquivo de exemplo, ape
+nas):  
 95 +  
 96 +`json                                                       
       97 +{                                                             
       98 +  "colaborador": { "id": "c-0417", "nome": "Marina Volpi", "ce
          +ntro_custo": "CC-ENG-PLATAFORMA" },                           
       99 +  "periodo": { "competencia": "2026-07", "inicio": "2026-07-01
          +", "fim": "2026-07-31" },                                     
      100 +  "resumo": {                                                 
      101 +    "total_solicitado": 110.50,                               
      102 +    "total_reembolsavel": 60.00,                              
      103 +    "total_nao_reembolsavel": 50.50                           
      104 +  },                                                          
      105 +  "itens": [                                                  
      106 +    {                                                         
      107 +      "id": "d-001", "data": "2026-07-03", "categoria": "alime
          +ntacao",                                                      
      108 +      "valor_solicitado": 72.50, "valor_reembolsavel": 60.00, 
      109 +      "status": "parcial", "motivo": "LIMITE_EXCEDIDO",       
      110 +      "justificativa": "Limite diário de alimentação é R$ 60,0
          +0; excedente de R$ 12,50 cortado.",                           
      111 +      "em_viagem": false, "limite_aplicado": 60.00            
      112 +    },                                                        
      113 +    {                                                         
      114 +      "id": "d-002", "data": "2026-07-03", "categoria": "alime
          +ntacao",                                                      
      115 +      "valor_solicitado": 38.00, "valor_reembolsavel": 0.00,  
      116 +      "status": "recusado", "motivo": "LIMITE_ESGOTADO",      
      117 +      "justificativa": "Limite diário de R$ 60,00 já consumido
          + por d-001.",                                                 
      118 +      "em_viagem": false, "limite_aplicado": 60.00            
      119 +    }                                                         
      120 +  ]                                                           
      121 +}                                                             
      122 +`  
 123 +  
 124 ## 5. Regras de negócio
125
50 -Cada regra recebe um ID (`RN-001`, ...). As tasks vão referenc
-iar esses IDs.  
 126 +### RN-001 — Arredondamento  
 127
52 -### RN-001 — <nome da regra>  
 128 +**Regra:** todo valor é arredondado para centavos (metade para + cima) antes de qualquer outra regra.  
 129 +**Origem:** não previsto na política (AMB-016)  
 130 +**Aceite:** `33.333` vira R$ 33,33; `33.335` vira R$ 33,34.  
 131
54 -**Regra:** <enunciado sem ambiguidade>  
 55 -**Origem:** política do RH, item `<n>`  
 56 -**Aceite:** <como verificar que está implementada — normalment
-e um caso concreto com números>  
 132 +### RN-002 — Padronização de categoria  
 133
58 -### RN-002 — ...  
 134 +**Regra:** a categoria é comparada ignorando maiúsculas/minúsc
+ulas, acentos e espaços nas pontas.  
 135 +As categorias da política são `alimentacao`, `transporte_urban
          +o` e `hospedagem`.  
 136 +**Origem:** política do RH, itens 1–3 e 9 (AMB-014)  
 137 +**Aceite:** `ALIMENTACAO` e `Alimentação` são tratadas como `a
          +limentacao`.  
 138
139 +### RN-003 — Valor não positivo  
 140 +  
 141 +**Regra:** despesa com valor zero ou negativo é `ignorado`, pa
+ga R$ 0,00, não altera totais nem  
 142 +o reembolso de outros itens.  
 143 +**Origem:** não previsto na política (AMB-015)  
 144 +**Aceite:** `d-009` (R$ −45,00) sai `ignorado` e os totais são + iguais aos de uma entrada sem ela.  
 145 +  
 146 +### RN-004 — Período de competência  
 147 +  
 148 +**Regra:** só é reembolsável a despesa com `inicio` ≤ `data` ≤ + `fim`.  
 149 +**Origem:** política do RH, item 7 (AMB-013)  
 150 +**Aceite:** `d-008` (15/04) é recusada; `d-014` (31/07) é acei
+ta no período.  
 151 +  
 152 +### RN-005 — Categoria fora da política  
 153 +  
 154 +**Regra:** categoria diferente das três da política é recusada + integralmente.  
 155 +**Origem:** política do RH, item 9  
 156 +**Aceite:** `d-005` (`coworking`, R$ 89,00) paga R$ 0,00.  
 157 +  
 158 +### RN-006 — Duplicatas  
 159 +  
 160 +**Regra:** são duplicatas as despesas com mesma data, categori
+a, fornecedor (ignorando  
 161 +maiúsculas/minúsculas e espaços nas pontas) e valor arredondad
+o. Mantém-se uma: a primeira na  
 162 +ordem da entrada que tenha nota fiscal ou, se nenhuma tiver, a + primeira. As demais são recusadas.  
 163 +A descrição não é comparada.  
 164 +**Origem:** política do RH, item 8 (AMB-011, AMB-012)  
 165 +**Aceite:** `d-006` é paga (R$ 54,90); `d-007` é recusada cita
+ndo `d-006`.  
 166 +  
 167 +### RN-007 — Nota fiscal  
 168 +  
 169 +**Regra:** despesa com valor **maior que** R$ 100,00 e sem not
+a fiscal é recusada integralmente.  
 170 +O valor considerado é o da despesa individual, não a soma do d
+ia. Os 50% de viagem não alteram  
 171 +este piso.  
 172 +**Origem:** política do RH, item 5 (AMB-004, AMB-005)  
 173 +**Aceite:** sem nota, R$ 100,00 (`d-003`) segue para o limite; + R$ 100,01 (`d-004`) paga R$ 0,00.  
 174 +  
 175 +### RN-008 — Quantidade de diárias  
 176 +  
 177 +**Regra:** numa despesa de hospedagem, a quantidade de diárias + é o número em algarismos escrito  
 178 +imediatamente antes de "diaria(s)" ou "noite(s)" na descrição
+(ignorando maiúsculas e acentos).  
 179 +Sem esse padrão, ou com número zero, é 1. Havendo mais de um,
+vale o primeiro.  
 180 +**Origem:** política do RH, item 3 (AMB-010)  
 181 +**Aceite:** "Hotel Rio - 2 diarias" → 2; "Airbnb 3 noites" → 3
+; "Hotel centro" → 1;  
 182 +"Duas noites" → 1.  
 183 +  
 184 +### RN-009 — Dias de viagem  
 185 +  
 186 +**Regra:** uma hospedagem com data D e N diárias torna dias de + viagem as datas de D até D+N,  
 187 +inclusive (check-in ao check-out). Só comprova viagem a hosped
+agem com valor positivo e data  
 188 +dentro do período; a falta de nota fiscal impede o pagamento,
+mas não a comprovação.  
 189 +**Origem:** política do RH, item 6 (AMB-006, AMB-007, AMB-009)
190 +**Aceite:** `d-010` (14/07, 2 diárias) torna 14, 15 e 16/07 di
+as de viagem; 17/07 não é.  
 191 +  
 192 +### RN-010 — Limites de alimentação e transporte  
 193 +  
 194 +**Regra:** o limite é por data e por categoria, somando todas
+as despesas daquele dia:  
 195 +alimentação R$ 60,00 (R$ 90,00 em viagem); transporte urbano R
+$ 80,00 (R$ 120,00 em viagem).  
 196 +O limite é consumido na ordem da entrada: paga-se cada item at
+é o que resta; o excedente é  
 197 +cortado. Itens recusados ou ignorados por outra regra não cons
+omem limite.  
 198 +**Origem:** política do RH, itens 1, 2, 4 e 6 (AMB-001, AMB-00
+2, AMB-003, AMB-008)  
 199 +**Aceite:** em 03/07, `d-001` (R$ 72,50) paga R$ 60,00 e `d-00
          +2` (R$ 38,00) paga R$ 0,00.  
 200 +  
 201 +### RN-011 — Limite de hospedagem  
 202 +  
 203 +**Regra:** cada despesa de hospedagem tem limite de R$ 250,00
+× quantidade de diárias (RN-008);  
 204 +o excedente é cortado. A viagem **não** amplia este limite. De
+spesas de hospedagem não dividem  
 205 +limite entre si.  
 206 +**Origem:** política do RH, itens 3 e 4 (AMB-003, AMB-008, AMB
+-010)  
 207 +**Aceite:** `d-010` (R$ 480,00, 2 diárias) paga R$ 480,00; R$
+600,00 com 2 diárias paga R$ 500,00.  
 208 +  
 209 +### RN-012 — Solicitação inválida  
 210 +  
 211 +**Regra:** se faltar campo obrigatório, houver tipo ou data in
+válidos, `inicio` posterior a  
 212 +`fim` ou `id` de despesa repetido, nada é calculado: o sistema + informa o problema, termina com  
 213 +falha e não grava o resultado.  
 214 +**Origem:** não previsto na política  
 215 +**Aceite:** entrada com uma despesa sem `valor` não gera resul
+tado e a mensagem cita o campo.  
 216 +  
 217 ---
218
219 ## 6. Ambiguidades identificadas e decisões
220
64 -> **Esta seção é o coração da spec e vale a maior parte dos 25 - pontos do critério 1.**  
 65 -> Uma ambiguidade que você resolveu no código sem registrar aq
-ui conta como  
 66 -> não resolvida.  
 221 +**Origem da decisão:** _Decidida_ = escolhida por mim; _A revi
+sar_ = proposta do agente ainda  
 222 +não confirmada.  
 223
68 -### AMB-001 — <o que a política deixou em aberto>  
 224 +### AMB-001 — Unidade do limite diário  
 225
70 -**Texto original do RH:** "<citação literal>"  
 71 -**O que não está claro:** <as duas ou mais leituras possíveis>
72 -**Decisão:** <o que o sistema faz>  
 73 -**Justificativa:** <por quê — uma linha; critério de negócio,
-não de conveniência técnica>  
 74 -**Regra afetada:** RN-00X  
 226 +**Texto original do RH:** "Alimentação tem limite de R$ 60 por + dia."  
 227 +**O que não está claro:** o limite vale por despesa ou pela so
+ma do dia?  
 228 +**Decisão:** pela soma das despesas da mesma categoria na mesm
+a data.  
 229 +**Justificativa:** o texto diz "por dia"; por despesa, fracion
+ar contornaria o limite.  
 230 +**Regra afetada:** RN-010 · _A revisar_  
 231
76 -### AMB-002 — ...  
 232 +### AMB-002 — Qual item sofre o corte  
 233
78 -<A política tem no mínimo oito. Se você achou menos, releia  
 79 -`exemplos/despesas-exemplo.json` — cada item daquele arquivo e
-xiste por um motivo.>  
 234 +**Texto original do RH:** "R$ 60 por dia"  
 235 +**O que não está claro:** com vários itens no dia, como distri
+buir o limite (ordem, proporção)?  
 236 +**Decisão:** consumo na ordem da entrada.  
 237 +**Justificativa:** o colaborador e o financeiro conseguem refa
+zer a conta linha a linha.  
 238 +**Regra afetada:** RN-010 · _A revisar_  
 239
240 +### AMB-003 — Reembolso parcial  
 241 +  
 242 +**Texto original do RH:** "Despesas acima do limite são reembo
+lsadas parcialmente."  
 243 +**O que não está claro:** paga o limite e corta o excedente, o
+u recusa o item?  
 244 +**Decisão:** paga até o limite e corta o excedente.  
 245 +**Justificativa:** é o sentido usual de "parcialmente".  
 246 +**Regra afetada:** RN-010, RN-011 · _A revisar_  
 247 +  
 248 +### AMB-004 — Fronteira da nota fiscal  
 249 +  
 250 +**Texto original do RH:** "Nota fiscal é obrigatória acima de
+R$ 100."  
 251 +**O que não está claro:** R$ 100,00 exatos exige nota?  
 252 +**Decisão:** não; exige somente a partir de R$ 100,01.  
 253 +**Justificativa:** "acima de" não inclui o próprio valor.  
 254 +**Regra afetada:** RN-007 · _Decidida_  
 255 +  
 256 +### AMB-005 — Efeito e unidade da falta de nota  
 257 +  
 258 +**Texto original do RH:** "Nota fiscal é obrigatória acima de
+R$ 100."  
 259 +**O que não está claro:** sem nota recusa o item ou paga até R
+$ 100? Avalia o item ou o total do dia?  
 260 +**Decisão:** recusa o item inteiro, avaliado individualmente.
261 +**Justificativa:** "obrigatória" é condição do reembolso, não
+um teto.  
 262 +**Regra afetada:** RN-007 · _Decidida_  
 263 +  
 264 +### AMB-006 — O que é estar em viagem  
 265 +  
 266 +**Texto original do RH:** "Colaborador em viagem tem limites a
+mpliados em 50%."  
 267 +**O que não está claro:** a entrada não tem indicação de viage
+m.  
 268 +**Decisão:** há viagem nas datas cobertas por uma hospedagem.
269 +**Justificativa:** hospedagem é a evidência verificável de des
+locamento presente nos dados.  
 270 +**Regra afetada:** RN-009 · _Decidida_  
 271 +  
 272 +### AMB-007 — Quais datas a hospedagem cobre  
 273 +  
 274 +**Texto original do RH:** "Colaborador em viagem"  
 275 +**O que não está claro:** o dia do check-out conta?  
 276 +**Decisão:** conta; do check-in ao check-out, inclusive.  
 277 +**Justificativa:** no dia da volta o colaborador ainda come e
+se desloca fora de casa.  
 278 +**Regra afetada:** RN-009 · _Decidida_  
 279 +  
 280 +### AMB-008 — Quais limites a viagem amplia  
 281 +  
 282 +**Texto original do RH:** "limites ampliados em 50%"  
 283 +**O que não está claro:** inclui o limite de hospedagem?  
 284 +**Decisão:** só alimentação e transporte urbano.  
 285 +**Justificativa:** senão a hospedagem ampliaria o próprio limi
+te e R$ 250 nunca valeria.  
 286 +**Regra afetada:** RN-010, RN-011 · _Decidida_  
 287 +  
 288 +### AMB-009 — Hospedagem não paga comprova viagem?  
 289 +  
 290 +**Texto original do RH:** "Colaborador em viagem"  
 291 +**O que não está claro:** uma hospedagem recusada (ex.: sem no
+ta, `d-013`) ainda indica viagem?  
 292 +**Decisão:** sim, se tiver valor positivo e data dentro do per
+íodo.  
 293 +**Justificativa:** a nota é requisito para pagar a hospedagem, + não para o deslocamento ter ocorrido.  
 294 +**Regra afetada:** RN-009 · _A revisar_  
 295 +  
 296 +### AMB-010 — Quantidade de diárias  
 297 +  
 298 +**Texto original do RH:** "Hospedagem tem limite de R$ 250 por + diária."  
 299 +**O que não está claro:** a entrada não informa quantas diária
+s há num lançamento.  
 300 +**Decisão:** lê da descrição; sem indicação, 1.  
 301 +**Justificativa:** evita cortar quem agrupou diárias e declaro
+u isso.  
 302 +**Regra afetada:** RN-008, RN-011 · _Decidida_  
 303 +  
 304 +### AMB-011 — O que é duplicata e como tratar  
 305 +  
 306 +**Texto original do RH:** "Duplicatas devem ser tratadas."  
 307 +**O que não está claro:** quais campos definem "igual" e o que + fazer com a cópia.  
 308 +**Decisão:** mesma data, categoria, fornecedor e valor; paga u
+ma e recusa as cópias.  
 309 +**Justificativa:** descrição redigitada de forma diferente não + deve gerar pagamento em dobro.  
 310 +**Regra afetada:** RN-006 · _Decidida_  
 311 +  
 312 +### AMB-012 — Qual cópia é mantida  
 313 +  
 314 +**Texto original do RH:** "Duplicatas devem ser tratadas."  
 315 +**O que não está claro:** e se só uma das cópias tiver nota fi
+scal?  
 316 +**Decisão:** mantém a primeira com nota; sem nenhuma, a primei
+ra.  
 317 +**Justificativa:** a ordem de lançamento não deve fazer o cola
+borador perder uma despesa comprovada.  
 318 +**Regra afetada:** RN-006 · _A revisar_  
 319 +  
 320 +### AMB-013 — Período de competência  
 321 +  
 322 +**Texto original do RH:** "Despesas devem ser lançadas dentro
+do período de competência."  
 323 +**O que não está claro:** vale a data da despesa ou a do lança
+mento? As datas-limite entram?  
 324 +**Decisão:** vale a data da despesa, entre `inicio` e `fim`, i
+nclusive.  
 325 +**Justificativa:** a entrada só informa a data da despesa.  
 326 +**Regra afetada:** RN-004 · _A revisar_  
 327 +  
 328 +### AMB-014 — Grafia da categoria  
 329 +  
 330 +**Texto original do RH:** "Categorias fora da política não são + reembolsáveis."  
 331 +**O que não está claro:** `ALIMENTACAO` (`d-014`) é uma catego
+ria diferente?  
 332 +**Decisão:** não; grafia (caixa, acento, espaços nas pontas) é + irrelevante.  
 333 +**Justificativa:** a despesa é a mesma; a diferença é de digit
+ação.  
 334 +**Regra afetada:** RN-002 · _A revisar_  
 335 +  
 336 +### AMB-015 — Estornos e valores não positivos  
 337 +  
 338 +**Texto original do RH:** a política não menciona estorno.  
 339 +**O que não está claro:** `d-009` abate do total, abate do dia + ou é ignorada?  
 340 +**Decisão:** ignorada e sinalizada, sem abatimento.  
 341 +**Justificativa:** a despesa estornada não está identificada,
+então não se desconta de outra.  
 342 +**Regra afetada:** RN-003 · _Decidida_  
 343 +  
 344 +### AMB-016 — Mais de duas casas decimais  
 345 +  
 346 +**Texto original do RH:** a política não menciona arredondamen
+to.  
 347 +**O que não está claro:** o que fazer com R$ 33,333 (`d-011`).
348 +**Decisão:** arredondar para centavos, metade para cima, antes + das regras.  
 349 +**Justificativa:** é a convenção comercial usual e não recusa
+despesa legítima.  
 350 +**Regra afetada:** RN-001 · _Decidida_  
 351 +  
 352 +### AMB-017 — Fim de semana  
 353 +  
 354 +**Texto original do RH:** a política não menciona dias úteis.
355 +**O que não está claro:** despesa de sábado (`d-012`) é reembo
+lsável?  
 356 +**Decisão:** sim, sem distinção de dia da semana.  
 357 +**Justificativa:** a política não restringe, e há trabalho em
+plantão.  
 358 +**Regra afetada:** RN-010 · _A revisar_  
 359 +  
 360 ---
361
362 ## 7. Casos de borda
363
364 | Caso | Entrada | Comportamento esperado | Regra |
365 | ---- | ------- | ---------------------- | ----- |
87 -| | | | |  
 366 +| Nota no limite exato | R$ 100,00 sem nota | Não exige nota;
+segue para o limite | RN-007 |  
 367 +| Nota 1 centavo acima | R$ 100,01 sem nota | `recusado`, `SEM
          +_NOTA_FISCAL` | RN-007 |  
 368 +| Arredondamento cruza a fronteira | R$ 100,004 sem nota | Vir
+a R$ 100,00; não exige nota | RN-001, RN-007 |  
 369 +| Valor exatamente no limite | alimentação R$ 60,00 | `aprovad
          +o` | RN-010 |  
 370 +| Vários itens no dia | R$ 40 + R$ 30 de alimentação | R$ 40 a
+provado; R$ 20 `parcial` | RN-010 |  
 371 +| Recusado não consome limite | item sem nota de R$ 100,01 ant
+es de item de R$ 50 (transporte) | O de R$ 50 é `aprovado` | R
+N-007, RN-010 |  
 372 +| Dia do check-out | alimentação R$ 90 em D+N | `aprovado` (em + viagem) | RN-009, RN-010 |  
 373 +| Hospedagem sem nota | `d-013` + alimentação no mesmo dia | H
+ospedagem recusada; alimentação com limite de R$ 90 | RN-007,
+RN-009 |  
 374 +| Hospedagem antes do período | check-in antes de `inicio`, di
+árias dentro dele | Recusada; não comprova viagem | RN-004, RN
+-009 |  
 375 +| Primeira cópia sem nota | cópia sem nota seguida de cópia co
+m nota | A com nota é mantida | RN-006 |  
 376 +| Valor zero | R$ 0,00 | `ignorado` | RN-003 |  
 377 +| Lista vazia | `despesas: []` | Totais R$ 0,00 e `itens` vazi
+o | RN-012 |  
 378 +| `id` repetido | dois itens com o mesmo `id` | Solicitação re
+jeitada | RN-012 |  
 379
380 ## 8. Ordem de aplicação das regras
381
91 -<Quando duas regras incidem sobre a mesma despesa, qual vale p
-rimeiro? A ordem  
 92 -muda o resultado. Declarar isso separa spec boa de spec média.
->  
 382 +Primeiro a solicitação inteira é validada (RN-012) e todos os
+valores e categorias são  
 383 +padronizados (RN-001, RN-002). Os dias de viagem são apurados
+a partir de todas as hospedagens  
 384 +(RN-008, RN-009), independentemente da posição delas na lista.
385
386 +Depois cada despesa passa, nesta ordem, pelas regras abaixo. A + primeira que a recusar ou  
 387 +ignorar encerra a avaliação e define o `motivo`:  
 388 +  
 389 +1. Valor não positivo (RN-003)  
 390 +2. Fora do período (RN-004)  
 391 +3. Categoria fora da política (RN-005)  
 392 +4. Duplicata (RN-006)  
 393 +5. Nota fiscal (RN-007)  
 394 +6. Limite (RN-010 ou RN-011)  
 395 +  
 396 ## 9. Critérios de aceite
397
398 O sistema está pronto quando:
399
98 -- [ ] <critério verificável, sem ler código>  
 99 -- [ ] <...>  
 400 +- [ ] Processar `exemplos/despesas-exemplo.json` produz o resu
+ltado da tabela abaixo.  
 401 +- [ ] Todo item da entrada aparece na saída com `status`, `mot
          +ivo` e `justificativa`.  
 402 +- [ ] `total_reembolsavel` é a soma exata dos itens, sem difer
+ença de centavos.  
 403 +- [ ] Cada caso da seção 7 tem o comportamento descrito.  
 404 +- [ ] Uma solicitação inválida não gera arquivo de resultado.
405 +- [ ] Executar duas vezes a mesma entrada gera o mesmo resulta
+do.  
 406
407 +| `id` | Solicitado | Reembolsável | `status` | `motivo` |  
 408 +| ---- | ---------: | -----------: | -------- | -------- |  
 409 +| d-001 | 72,50 | 60,00 | parcial | LIMITE_EXCEDIDO |  
 410 +| d-002 | 38,00 | 0,00 | recusado | LIMITE_ESGOTADO |  
 411 +| d-003 | 100,00 | 80,00 | parcial | LIMITE_EXCEDIDO |  
 412 +| d-004 | 100,01 | 0,00 | recusado | SEM_NOTA_FISCAL |  
 413 +| d-005 | 89,00 | 0,00 | recusado | CATEGORIA_NAO_REEMBOLSAVEL + |  
 414 +| d-006 | 54,90 | 54,90 | aprovado | DENTRO_DO_LIMITE |  
 415 +| d-007 | 54,90 | 0,00 | recusado | DUPLICATA |  
 416 +| d-008 | 41,00 | 0,00 | recusado | FORA_DO_PERIODO |  
 417 +| d-009 | −45,00 | 0,00 | ignorado | VALOR_NAO_POSITIVO |  
 418 +| d-010 | 480,00 | 480,00 | aprovado | DENTRO_DO_LIMITE |  
 419 +| d-011 | 33,33 | 33,33 | aprovado | DENTRO_DO_LIMITE |  
 420 +| d-012 | 47,20 | 47,20 | aprovado | DENTRO_DO_LIMITE |  
 421 +| d-013 | 690,00 | 0,00 | recusado | SEM_NOTA_FISCAL |  
 422 +| d-014 | 61,00 | 60,00 | parcial | LIMITE_EXCEDIDO |  
 423 +  
 424 +**Totais:** solicitado R$ 1.861,84 · reembolsável \*_R$ 815,43_
+\* · não reembolsável R$ 1.046,41.  
 425 +  
 426 ## 10. O que fica em aberto
427
103 -<Perguntas que você não conseguiu responder e a decisão provis
-ória que tomou.  
 104 -Honestidade aqui vale ponto — spec que finge não ter buraco é
-spec que esconde buraco.>  
 428 +| Pergunta para o RH | Decisão provisória |  
 429 +| ------------------ | ------------------ |  
 430 +| Uma viagem sem hospedagem lançada (bate e volta, hotel pago
+pela empresa) conta? | Não conta (RN-009). |  
 431 +| Hospedagem iniciada antes do período com diárias dentro dele
+? | Recusada por inteiro e não comprova viagem (RN-004, RN-009
+). |  
 432 +| Duas hospedagens diferentes para a mesma noite? | Cada uma t
+em seu próprio limite (RN-011). |  
 433 +| Duas refeições reais, iguais em valor e fornecedor, no mesmo + dia? | Tratadas como duplicata (RN-006). |  
 434 +| Fracionar uma despesa em várias de até R$ 100 para não apres
+entar nota? | Não é detectado; o limite diário ainda se aplica + a alimentação e transporte (RN-007). |  
 435 +| Refeição cobrada por hotel (`d-011`) é alimentação ou hosped
+agem? | Vale a categoria declarada. |

● Preenchi a spec.md (specs/001-motor-reembolso/spec.md) com 12 regras, 17
ambiguidades com decisão e justificativa, casos de borda, ordem das regras e o
formato de saída. Para o arquivo de exemplo, o total reembolsável esperado é
R$ 815,43, de R$ 1.861,84 solicitados. Calculei esse valor à mão, então vale
conferir a tabela da seção 9.

Revise estas, que são proposta minha e estão marcadas como "a revisar":

┌─────┬────────────────────────────────────────────────────────┐
│ AMB │ Proposta │
├─────┼────────────────────────────────────────────────────────┤
│ 001 │ O limite é sobre a soma do dia, não por despesa │
├─────┼────────────────────────────────────────────────────────┤
│ 002 │ O limite é consumido na ordem da entrada │
├─────┼────────────────────────────────────────────────────────┤
│ 003 │ Paga até o limite e corta o excedente │
├─────┼────────────────────────────────────────────────────────┤
│ 009 │ Hotel recusado por falta de nota ainda comprova viagem │
├─────┼────────────────────────────────────────────────────────┤
│ 012 │ Entre cópias, mantém a que tem nota │
├─────┼────────────────────────────────────────────────────────┤
│ 013 │ Vale a data da despesa, com início e fim inclusivos │
├─────┼────────────────────────────────────────────────────────┤
│ 014 │ Ignora maiúsculas e acentos na categoria │
├─────┼────────────────────────────────────────────────────────┤
│ 017 │ Fim de semana não muda nada │
└─────┴────────────────────────────────────────────────────────┘

Também propus sem perguntar:

- o formato de saída e os códigos de motivo (seção 4.2);
- a rejeição da solicitação inteira quando a entrada é inválida (RN-012);
- os itens de "fora de escopo" e as perguntas em aberto.

Não coloquei definição técnica na spec além da interface que o desafio fixa
(linha de comando e JSON). Não mexi no plan.md, e o CLAUDE.md ainda tem os
campos de stack em branco.

Próximos passos:

1. Ler a spec e ajustar o que não concordar.
2. Commitar esta primeira versão, para o relatório poder mostrar o antes e
   depois.
3. Rodar /export desta sessão para docs/sessions/.
4. Escrever o plan.md. Para isso, preciso saber qual linguagem você domina.

Quer que eu faça o commit da spec agora, com a mensagem docs(spec): primeira
versão das regras e ambiguidades?

> <ide_opened_file>The user opened the file
> c:\estudo\IA\sdd-desafio\specs\001-motor-reembolso\spec.md in the IDE. This
> may or may not be related to the current task.</ide_opened_file>

> escreva o plan.md

● Antes de escrever, vou ver o que está instalado na sua máquina, porque a
linguagem define o resto do plano.

Ran 1 shell command (ctrl+o to expand)

● Answered Claude's questions:
⎿  · Qual linguagem o plan.md deve adotar? Na sua máquina há Python 3.14, Node
22, .NET 10 e Go 1.24. Escolha a que você domina, porque você vai revisar
cada diff e defender a escolha no relatório. → .NET (C#)

● Write(specs\001-motor-reembolso\plan.md)
⎿  Added 124 lines, removed 31 lines
2
3 **Versão:** 1.0 · **Baseado na spec:** 1.0
4
5 -> Aqui mora o COMO. Este arquivo pode e deve falar de linguagem
-, biblioteca e  
 6 -> arquitetura. O que ele **não** pode é introduzir regra de neg
-ócio nova — se  
 7 -> apareceu uma, ela pertence à `spec.md`.  
 5 +> Este arquivo define o COMO. Regra de negócio nova não entra a
+qui: vai para a `spec.md`.  
 6
7 ---
8
...
10
11 | Escolha | O quê | Por quê | O que descartei e por quê |
12 |---|---|---|---|
15 -| Linguagem | | | |  
 16 -| Testes | | | |  
 17 -| Parsing/validação | | | |  
 18 -| Aritmética monetária | | | |  
 13 +| Linguagem | C# sobre .NET 10 | Tipo `decimal` nativo, tipage
+m forte e SDK já instalado | Python, Node e Go: não são a esco
+lha do autor; Node e Go ainda não têm decimal nativo |  
 14 +| Testes | xUnit | Padrão do ecossistema; `[Theory]` cobre fro
+nteiras com vários valores | MSTest e NUnit: sem vantagem para + este caso |  
 15 +| Parsing/validação | `System.Text.Json` (`JsonDocument`) com
+validação escrita à mão | Permite citar o campo exato no erro
+(RN-012) e lê número direto como `decimal` | Desserialização a
+utomática (mensagens genéricas); biblioteca de validação (depe
+ndência a mais) |  
 16 +| Aritmética monetária | `decimal`, `Math.Round(v, 2, Midpoint
          +Rounding.AwayFromZero)` | Exato em base 10 | `double` (erro de + ponto flutuante em dinheiro); centavos inteiros (conversão se
+m ganho havendo `decimal`) |  
 17 +| Linha de comando | Leitura manual dos argumentos | É um únic
+o comando com dois parâmetros | `System.CommandLine`: dependên
+cia desproporcional |  
 18
20 -<A linha de aritmética monetária não é decoração. Ponto flutua
-nte em dinheiro é  
 21 -a fonte de bug mais previsível deste projeto.>  
 19 +O código de produção não usa pacote externo; só o projeto de t
+estes.  
 20
21 +### Comandos  
 22 +  
 23 +| Ação | Comando |  
 24 +|---|---|  
 25 +| Compilar | `dotnet build` |  
 26 +| Rodar | `dotnet run --project src/Reembolso.Cli -- calcular 
          +--input exemplos/despesas-exemplo.json --output resultado.json
          +` |  
 27 +| Testar | `dotnet test` |  
 28 +| Testar uma regra | `dotnet test --filter "FullyQualifiedName
          +~RN010"` |  
 29 +| Formatar (verificação) | `dotnet format --verify-no-changes` + |  
 30 +  
 31 ## 2. Arquitetura
32
25 -<Diagrama em blocos ou lista. Quais são as peças, o que cada u
-ma faz, como  
 26 -conversam. Uma tela, não uma tese.>  
 33 +`                                                           
       34 +arquivo JSON → Leitor/Validador → Motor → Escritor → arquivo J
          +SON                                                           
       35 +                  (Cli)           (Core)    (Cli)             
       36 +                                    ↑                         
       37 +                                 Política                     
       38 +`  
 39
40 `        29 -entrada JSON → <...> → <...> → saída JSON                     
       41 +Reembolso.sln                                                 
       42 +src/                                                          
       43 +  Reembolso.Core/        # regra de negócio pura              
       44 +  Reembolso.Cli/         # argumentos, arquivos, JSON         
       45 +tests/                                                        
       46 +  Reembolso.Tests/                                            
       47  `
48
32 -**Fronteiras:** <o que é núcleo de regra de negócio puro e o q
-ue é I/O. Onde  
 33 -essa linha está desenhada determina o quanto o sistema vai res
-istir a mudança  
 34 -de requisito.>  
 49 +| Peça | Faz | Regras |  
 50 +|---|---|---|  
 51 +| `LeitorSolicitacao` (Cli) | Lê o JSON, valida e monta a `Sol
          +icitacao` | RN-012 |  
 52 +| `Normalizador` (Core) | Arredonda valores e padroniza catego
+rias | RN-001, RN-002 |  
 53 +| `CalendarioViagem` (Core) | Extrai diárias e apura os dias d
+e viagem | RN-008, RN-009 |  
 54 +| `ResolvedorDuplicatas` (Core) | Indica, para cada cópia, qua
+l despesa foi mantida | RN-006 |  
 55 +| Regras eliminatórias (Core) | Valor, período, categoria, dup
+licata, nota | RN-003 a RN-007 |  
 56 +| `AplicadorLimites` (Core) | Consome o limite diário e o de h
+ospedagem | RN-010, RN-011 |  
 57 +| `Motor` (Core) | Orquestra a ordem da seção 8 da spec e soma + os totais | — |  
 58 +| `EscritorResultado` (Cli) | Serializa o resultado | spec 4.2 + |  
 59
60 +**Fronteiras:** `Reembolso.Core` não referencia JSON, arquivo, + console, relógio nem cultura do  
 61 +sistema. A dependência é só `Cli → Core`, garantida pela refer
+ência entre projetos. Uma mudança  
 62 +de política deve tocar apenas o `Core`; uma mudança de formato
+, apenas o `Cli`.  
 63 +  
 64 ## 3. Modelo de dados
65
38 -<Estruturas internas. Como uma despesa é representada, como um - resultado de  
 39 -avaliação é representado, o que carrega a justificativa.>  
 66 +Todos os tipos são `record` imutáveis.  
 67
68 +| Tipo | Campos principais |  
 69 +|---|---|  
 70 +| `Solicitacao` | `Colaborador`, `Periodo`, `IReadOnlyList<Des
          +pesa>` |  
 71 +| `Periodo` | `Competencia`, `Inicio`, `Fim` (`DateOnly`) |  
 72 +| `Despesa` | `Id`, `Data`, `Categoria` (texto declarado), `De
          +scricao`, `Fornecedor`, `Valor`, `TemNotaFiscal` |  
 73 +| `DespesaNormalizada` | a `Despesa`, `CategoriaPadronizada`, +`ValorArredondado`, posição na entrada |  
 74 +| `ResultadoItem` | `Id`, `Data`, `Categoria`, `ValorSolicitad
          +o`, `ValorReembolsavel`, `Status`, `Motivo`, `Justificativa`, +`EmViagem`, `LimiteAplicado` (`decimal?`) |  
 75 +| `Resultado` | `Colaborador`, `Periodo`, `Resumo`, `IReadOnly
          +List<ResultadoItem>` |  
 76 +  
 77 +- `Status` e `Motivo` são `enum`; o texto da saída é definido
+no `EscritorResultado`.  
 78 +- A categoria padronizada continua sendo texto, porque a saída + precisa mostrar também as que  
 79 + estão fora da política (ex.: `coworking`).  
 80 +- A `Justificativa` é montada no `Core`, por quem decidiu, poi
+s é quem tem os números.  
 81 +  
 82 ## 4. Como a política é representada
83
43 -<Os limites vivem onde? Constantes no código, arquivo de confi
-guração, tabela?  
 44 -Esta decisão é a que mais barato ou mais caro vai custar se a
-política mudar.>  
 84 +Um único objeto `Politica`, entregue ao `Motor` por parâmetro:
85
86 +| Propriedade | Valor v3 |  
 87 +|---|---|  
 88 +| Limite diário por categoria | alimentação 60; transporte urb
+ano 80 |  
 89 +| Limite por diária de hospedagem | 250 |  
 90 +| Piso de nota fiscal (estritamente acima) | 100 |  
 91 +| Fator de viagem | 1,5 |  
 92 +| Categorias ampliadas em viagem | alimentação, transporte urb
+ano |  
 93 +  
 94 +`Politica.V3` é a única fonte desses números no código. Nenhum
+a regra usa valor literal.  
 95 +  
 96 ## 5. Decisões técnicas
97
48 -### DT-001 — <decisão>  
 98 +### DT-001 — Dois projetos, sem arquitetura em camadas complet
+a  
 99
50 -**Contexto:** <o que forçou a escolha>  
 51 -**Decisão:** <o que foi decidido>  
 52 -**Alternativa descartada:** <e por quê>  
 53 -**Consequência:** <o que isso torna fácil e o que torna difíci
-l>  
 100 +**Contexto:** o domínio é pequeno, mas vai receber uma mudança + de requisito no dia 2.  
 101 +**Decisão:** `Core` puro e `Cli` fino.  
 102 +**Alternativa descartada:** Clean Architecture com camadas de
+aplicação e infraestrutura, CQRS e  
 103 +mediador — não há banco, API nem casos de uso múltiplos. Proje
+to único — a fronteira ficaria só  
 104 +na disciplina.  
 105 +**Consequência:** testar regra não exige arquivo; uma integraç
+ão nova pediria outro projeto.  
 106
55 -### DT-002 — ...  
 107 +### DT-002 — Política como dado em código  
 108
109 +**Contexto:** os limites são o que mais provavelmente muda.  
 110 +**Decisão:** objeto `Politica` tipado e injetado.  
 111 +**Alternativa descartada:** arquivo de configuração externo —
+nenhum requisito pede, e criaria um  
 112 +segundo lugar para a política divergir da spec.  
 113 +**Consequência:** mudar um número é uma linha; mudar sem recom
+pilar não é possível.  
 114 +  
 115 +### DT-003 — Regras em sequência explícita  
 116 +  
 117 +**Contexto:** a ordem das regras muda o resultado (spec, seção + 8).  
 118 +**Decisão:** lista ordenada de regras eliminatórias; a primeir
+a que se aplica encerra o item.  
 119 +Duplicatas e dias de viagem são calculados antes, pois depende
+m da lista inteira. O limite roda  
 120 +por último, percorrendo os sobreviventes na ordem da entrada.
121 +**Alternativa descartada:** motor de regras genérico ou descob
+erta por reflexão — esconde a ordem.  
 122 +**Consequência:** a ordem é lida num só lugar; regra nova entr
+a na posição escolhida.  
 123 +  
 124 +### DT-004 — Saída determinística  
 125 +  
 126 +**Contexto:** a spec exige o mesmo resultado para a mesma entr
+ada.  
 127 +**Decisão:** nada de data/hora atual; textos com formato numér
+ico `pt-BR` definido no código, sem  
 128 +depender da cultura da máquina; itens sempre na ordem da entra
+da; saída em UTF-8 com os acentos  
 129 +legíveis.  
 130 +**Alternativa descartada:** usar a cultura corrente — mudaria
+o texto de uma máquina para outra.  
 131 +**Consequência:** testes podem comparar o texto exato.  
 132 +  
 133 +### DT-005 — Erros e códigos de saída  
 134 +  
 135 +**Contexto:** RN-012 proíbe resultado para entrada inválida.  
 136 +**Decisão:** validar tudo antes de calcular; mensagem em `stde
          +rr`; código `0` sucesso, `1`  
 137 +entrada inválida ou ilegível, `2` uso incorreto. O resultado é + gravado em arquivo temporário e  
 138 +renomeado.  
 139 +**Alternativa descartada:** gravar um JSON de erro no `--outpu
          +t` — a spec diz que não se grava.  
 140 +**Consequência:** nunca sobra resultado pela metade; um `--out
          +put` anterior não é tocado.  
 141 +  
 142 ## 6. Estratégia de testes
143
59 -- **Nível:** <unitário, integração, ponta a ponta — e a propor
-ção entre eles>  
 60 -- **Cada `RN-NNN` da spec tem teste?** <como você garante isso
->  
 61 -- **Casos de borda da seção 7 da spec:** <cobertos como>  
 62 -- **Nomenclatura:** <como o nome do teste remete ao requisito
-— isso é o que  
 63 - fecha a rastreabilidade na correção>  
 144 +- **Nível:** maioria unitária sobre o `Core` (uma classe por r
+egra); poucos testes de leitura e  
 145 + validação; um teste de ponta a ponta executando a CLI.  
 146 +- **Cada `RN-NNN` tem teste?** Toda RN tem pelo menos um teste + com o caso do campo **Aceite**,  
 147 + registrado na tabela de cobertura do `tasks.md`.  
 148 +- **Casos de borda (seção 7 da spec):** um teste para cada lin
+ha da tabela.  
 149 +- **Critério geral:** `despesas-exemplo.json` é comparado, ite
+m a item e nos totais, com a tabela  
 150 + da seção 9 da spec (total reembolsável R$ 815,43). Os valore
+s esperados vêm da spec, nunca de  
 151 + uma execução do próprio sistema.  
 152 +- **Nomenclatura:** `RN007_SemNota_100e01_Recusa`, `RN010_Item
          +Recusado_NaoConsomeLimite`. O  
 153 + prefixo liga o teste à regra; as `AMB` chegam ao teste pela
+"Regra afetada".  
 154
155 ## 7. Riscos
156
157 | Risco | Probabilidade | O que faço se acontecer |
158 |---|---|---|
69 -| | | |  
 159 +| Mudança do dia 2 não cabe no modelo (ex.: campo novo ou regr
+a entre despesas) | Média | Spec e `DECISIONS.md` primeiro; aj
+ustar o tipo ou incluir um pré-cálculo como o de viagem |  
 160 +| Descrição de diárias fora do padrão previsto | Média | Vale
+1 diária (RN-008); se o padrão mudar, muda na spec antes |  
 161 +| Ambiente de correção sem .NET 10 | Baixa | README declara o
+pré-requisito e a versão |  
 162 +| Decisão "a revisar" da spec ser alterada | Média | Cada uma
+está isolada numa regra; ajustar teste e regra correspondente
+|

● Escrevi o plan.md (specs/001-motor-reembolso/plan.md) em .NET 10. A regra de
negócio fica num projeto puro (Core), a leitura e escrita de arquivos num
projeto separado (Cli), e os limites da política num único objeto. Só os
testes usam pacote externo (xUnit). Nada foi compilado ainda, porque não há
código.

Não usei Clean Architecture com CQRS: para uma CLI sem banco nem API, seria
estrutura demais (DT-001). Se você preferir assim mesmo, eu ajusto.

Ao planejar, achei buracos na spec. Não os resolvi no plano, porque são regras
de negócio:

┌─────────────────────────────────────────────────┬───────────────────────┐
│ Buraco │ Minha proposta │
├─────────────────────────────────────────────────┼───────────────────────┤
│ Duas hospedagens duplicadas, com descrições "2 │ Só a cópia mantida │
│ diarias" e "5 noites": a cópia recusada ainda │ comprova viagem │
│ estende a viagem, pelo texto atual da RN-009 │ │
├─────────────────────────────────────────────────┼───────────────────────┤
│ Quantidade absurda de diárias ("99999999 │ Acima do número de │
│ noites") não tem tratamento e quebraria o │ dias do período, vale │
│ cálculo das datas │ 1 │
├─────────────────────────────────────────────────┼───────────────────────┤
│ Campo de texto obrigatório vazio, como │ id vazio é inválido; │
│ fornecedor: "", é válido ou não? │ os demais textos │
│ │ podem ser vazios │
└─────────────────────────────────────────────────┴───────────────────────┘

Essa é a situação para uma entrada no DECISIONS.md: a spec muda primeiro,
depois vêm as tasks.

O CLAUDE.md continua com os campos de stack em branco. Como você pediu
definições técnicas só no plan.md, sugiro que ele apenas aponte para lá. O
próximo passo é o tasks.md.

Posso aplicar as três propostas na spec e registrar a mudança no DECISIONS.md?

> <ide_opened_file>The user opened the file
> c:\estudo\IA\sdd-desafio\specs\001-motor-reembolso\DECISIONS.md in the IDE.
> This may or may not be related to the current task.</ide_opened_file>

> aplique as três propostas na spec e registre no DECISIONS.md

Read 1 file, ran 1 shell command (ctrl+o to expand)

● Apliquei as três propostas: a spec.md (specs/001-motor-reembolso/spec.md)
passou para a versão 1.1 e a mudança está registrada como D-001 no
DECISIONS.md (specs/001-motor-reembolso/DECISIONS.md).

- Cópia de hospedagem: só a despesa mantida comprova viagem (RN-009, AMB-018).
- Diárias absurdas: um número maior que os dias do período vale 1 (RN-008,
  AMB-019).
- Texto vazio: id vazio rejeita a solicitação; os demais textos podem ser
  vazios (RN-012).

Também incluí quatro casos de borda, ajustei a ordem de apuração da viagem
(seção 8) e atualizei o plan.md para apontar para a spec 1.1. Os valores
esperados do exemplo não mudam.

Sobre o histórico: nada disso foi commitado, e a versão 1.0 não está no git. O
antes e depois ficou registrado só no D-001. Para o git log mostrar a
evolução daqui em diante, faça o commit antes da próxima mudança. Vi que você
já exportou a sessão em docs/sessions/; ela pode entrar no mesmo commit.

O próximo passo é o tasks.md.

Quer que eu faça o commit agora (spec, plano, log de decisões e sessão
exportada), como docs(spec): regras, ambiguidades e plano técnico (spec 1.1)?

> <ide_opened_file>The user opened the file
> c:\estudo\IA\sdd-desafio\docs\sessions\03-definicao-plan-melhoria-spec.md in
> the IDE. This may or may not be related to the current
> task.</ide_opened_file>

> faz o commit e o push

● Antes de enviar, vou conferir o remoto e o conteúdo das sessões exportadas,
porque o push as publica.

Ran 2 shell commands (ctrl+o to expand)
● Fiz o commit e o push para a main, e a branch está sincronizada com o GitHub:

┌────────────────────────┬────────────────────────┐
│ Commit │ Conteúdo │
├────────────────────────┼────────────────────────┤
│ 95b0674 docs(spec) │ spec.md e DECISIONS.md │
├────────────────────────┼────────────────────────┤
│ acb97ce docs(plan) │ plan.md │
├────────────────────────┼────────────────────────┤
│ b911f5f docs(sessions) │ as sessões 02 e 03 │
└────────────────────────┴────────────────────────┘

O push levou também o 1040953 (estrutura inicial), que só existia na sua
máquina.

O repositório é público, então as sessões exportadas estão visíveis para
qualquer pessoa. Numa busca por e-mail, senhas e chaves não encontrei nada
sensível, mas não li os arquivos inteiros.

O próximo passo é o tasks.md. Com ele pronto, a implementação pode começar.

> escreva o tasks.md, quero que defina quais tasks podem ser paralelizadas e
> quais devem ser executadas separadamente

Read 1 file (ctrl+o to expand)

● Write(specs\001-motor-reembolso\tasks.md)
⎿  Added 190 lines, removed 30 lines
1 # Tasks — Motor de Cálculo de Reembolso
2
3 -> Cada task é pequena o bastante para virar **um commit**. Se
-você não consegue  
 4 -> descrever o critério de aceite como "o teste X passa", a tas
-k está grande demais.  
 5 ->  
 6 -> Marque `[x]` conforme conclui — ao longo do caminho, não tud
-o no fim. O histórico  
 7 -> de quando cada task foi marcada é lido na correção.  
 3 +**Versão:** 1.0 · **Baseado na spec:** 1.1 e no plano 1.0  
 4
9 -**Formato do commit:** `feat(T-003): <descrição>` · `test(T-00
          -3): <descrição>`  
 5 +> Cada task vira **um commit**, com o código e os testes dela. + Uma task só está concluída quando  
 6 +> os testes do **Aceite** passam e a suíte inteira continua pa
+ssando.  
 7
8 +**Formato do commit:** `feat(T-003): <descrição>` · `test(T-01
          +8): <descrição>` ·  
 9 +`docs(T-019): <descrição>`. Marcação e hash neste arquivo: `do
          +cs(tasks): conclui T-003`.  
 10 +  
 11 ---
12
13 -## Fase 1 — Fundação  
 13 +## Ordem de execução e paralelismo  
 14
15 -- [ ] **T-001** — <o que faz>  
 16 - - **Atende:** RN-001  
 17 - - **Aceite:** <o teste que precisa passar>  
 18 - - **Commit:** `<hash preenchido depois>`  
 15 +| Onda | Tasks | Como executar | Só começa quando |  
 16 +|---|---|---|---|  
 17 +| 0 | T-001, depois T-002 | **Sequencial** | — |  
 18 +| 1 | T-003 a T-011 e T-013 | **Paralelo** | T-002 integrada |
19 +| 2 | T-012 e T-014 | **Paralelo** entre si | T-012: T-010 e T
+-011 · T-014: T-011 e T-013 |  
 20 +| 3 | T-015 | **Sequencial** (integração) | ondas 1 e 2 integr
+adas |  
 21 +| 4 | T-016 e T-018 | **Paralelo** entre si | T-015 (T-016 tam
+bém usa T-004 e T-005) |  
 22 +| 5 | T-017 e T-019 | **Paralelo** entre si | T-016 integrada
+|  
 23
20 -- [ ] **T-002** — <...>  
 21 - - **Atende:**  
 22 - - **Aceite:**  
 24 +`                                                           
       25 +T-001 → T-002 ─┬─ T-003                                       
       26 +               ├─ T-004 ───────────────────────┐              
       27 +               ├─ T-005 ───────────────────────┤              
       28 +               ├─ T-006 · T-007 · T-008 · T-009 ┐             
       29 +               ├─ T-010 ─┬─ T-012 ─────────────┼→ T-015 ─┬─ T-
          +016 ─┬─ T-017                                                 
       30 +               ├─ T-011 ─┤                     │         │    
          +     └─ T-019                                                 
       31 +               └─ T-013 ─┴─ T-014 ─────────────┘         └─ T-
          +018                                                           
       32 +`  
 33 +  
 34 +**Por que algumas não podem ser paralelas**  
 35 +  
 36 +- **T-001 e T-002** criam os projetos, os tipos e os contratos + que todas as outras usam.  
 37 +- **T-012** precisa saber quais cópias foram descartadas (T-01
+0) e quantas diárias há (T-011).  
 38 +- **T-014** altera o mesmo componente de limites que a T-013 e + usa a contagem da T-011.  
 39 +- **T-015** junta todas as regras na ordem da seção 8 da spec.
40 +- **T-017** e **T-019** precisam da linha de comando funcionan
+do.  
 41 +  
 42 +**Regras para a execução em paralelo**  
 43 +  
 44 +1. Cada task roda em seu próprio _worktree_ e cria arquivos pr
+óprios, inclusive o de teste.  
 45 +2. Task paralela não altera os contratos da T-002. Se precisar
+, para; o contrato muda em commit  
 46 + separado antes de as demais continuarem.  
 47 +3. Task paralela não edita este arquivo. Quem integra marca `[
          +x]` e o hash.  
 48 +4. Integração uma a uma, na ordem dos números, rodando `dotnet
          + test` após cada uma.  
 49 +5. Faltou regra na spec: a task para, a spec é corrigida e o `
          +DECISIONS.md` registra.  
 50 +  
 51 +---  
 52 +  
 53 +## Fase 1 — Fundação (onda 0)  
 54 +  
 55 +- [ ] **T-001** — Cria a solução com `Reembolso.Core`, `Reembo
          +lso.Cli` e `Reembolso.Tests`  
 56 + - **Atende:** base para todas as RN (plano DT-001)  
 57 + - **Depende de:** —  
 58 + - **Aceite:** `dotnet build` sem avisos; `dotnet test` execu
+ta um teste de fumaça; `Core` não  
 59 + referencia `Cli`  
 60 - **Commit:**
61
62 +- [ ] **T-002** — Define tipos, `enum`s de status e motivo, `P
          +olitica.V3`, contrato das regras  
 63 + eliminatórias e formatação de dinheiro das justificativas  
 64 + - **Atende:** spec 4.1 e 4.2; RN-003 a RN-011 (contratos); p
+lano seções 3 e 4  
 65 + - **Depende de:** T-001  
 66 + - **Aceite:** `Politica_V3_TemOsValoresDaPolitica`; `Formato
          +_Dinheiro_IndependeDaCultura`  
 67 + - **Commit:**  
 68 +  
 69 ## Fase 2 — Regras de negócio
70
27 -- [ ] **T-00N** — <...>  
 28 - - **Atende:** RN-00X, AMB-00Y  
 29 - - **Aceite:**  
 71 +- [ ] **T-003** — Arredonda valores e padroniza categorias  
 72 + - **Atende:** RN-001, RN-002, AMB-014, AMB-016  
 73 + - **Depende de:** T-002 · **paralela**  
 74 + - **Aceite:** `RN001_Arredonda_MetadeParaCima` (33,333 → 33,
+33; 33,335 → 33,34);  
 75 + `RN002_Categoria_IgnoraCaixaAcentoEspaco`  
 76 - **Commit:**
77
32 -## Fase 3 — Casos de borda  
 78 +- [ ] **T-006** — Ignora valor zero ou negativo  
 79 + - **Atende:** RN-003, AMB-015  
 80 + - **Depende de:** T-002 · **paralela**  
 81 + - **Aceite:** `RN003_ValorNegativo_Ignorado`; `RN003_ValorZe
          +ro_Ignorado`  
 82 + - **Commit:**  
 83
34 -- [ ] **T-00N** — <...>  
 84 +- [ ] **T-007** — Recusa despesa fora do período  
 85 + - **Atende:** RN-004, AMB-013  
 86 + - **Depende de:** T-002 · **paralela**  
 87 + - **Aceite:** `RN004_DatasLimite_Aceitas`; `RN004_ForaDoPeri
          +odo_Recusada`  
 88 + - **Commit:**  
 89
36 -## Fase 4 — Saída e CLI  
 90 +- [ ] **T-008** — Recusa categoria fora da política  
 91 + - **Atende:** RN-005  
 92 + - **Depende de:** T-002 · **paralela**  
 93 + - **Aceite:** `RN005_Coworking_Recusado`; `RN005_CategoriasD
          +aPolitica_Passam`  
 94 + - **Commit:**  
 95
38 -- [ ] **T-00N** — <...>  
 96 +- [ ] **T-009** — Exige nota fiscal acima de R$ 100,00  
 97 + - **Atende:** RN-007, AMB-004, AMB-005  
 98 + - **Depende de:** T-002 · **paralela**  
 99 + - **Aceite:** `RN007_SemNota_100_00_NaoExige`; `RN007_SemNot
          +a_100_01_Recusa`;  
 100 + `RN007_EmViagem_NaoMudaOPiso`  
 101 + - **Commit:**  
 102
103 +- [ ] **T-010** — Resolve duplicatas e indica a despesa mantid
+a  
 104 + - **Atende:** RN-006, AMB-011, AMB-012  
 105 + - **Depende de:** T-002 · **paralela**  
 106 + - **Aceite:** `RN006_Copia_RecusadaCitandoAMantida`; `RN006_
          +MantemAPrimeiraComNota`;  
 107 + `RN006_DescricaoDiferente_ContinuaDuplicata`  
 108 + - **Commit:**  
 109 +  
 110 +- [ ] **T-011** — Extrai a quantidade de diárias da descrição
111 + - **Atende:** RN-008, AMB-010, AMB-019  
 112 + - **Depende de:** T-002 · **paralela**  
 113 + - **Aceite:** `RN008_LeDiariasENoites`; `RN008_SemPadraoOuZe
          +ro_Vale1`;  
 114 + `RN008_AcimaDosDiasDoPeriodo_Vale1`  
 115 + - **Commit:**  
 116 +  
 117 +- [ ] **T-012** — Apura os dias de viagem  
 118 + - **Atende:** RN-009, AMB-006, AMB-007, AMB-009, AMB-018  
 119 + - **Depende de:** T-010, T-011 · **paralela com T-014**  
 120 + - **Aceite:** `RN009_DoCheckInAoCheckOut`; `RN009_HotelSemNo
          +ta_ComprovaViagem`;  
 121 + `RN009_HotelForaDoPeriodo_NaoComprova`; `RN009_HotelDuplic
          +ado_SoOMantidoComprova`  
 122 + - **Commit:**  
 123 +  
 124 +- [ ] **T-013** — Aplica o limite diário de alimentação e tran
+sporte, com ampliação em viagem  
 125 + - **Atende:** RN-010, AMB-001, AMB-002, AMB-003, AMB-008, AM
+B-017  
 126 + - **Depende de:** T-002 · **paralela** (recebe os dias de vi
+agem prontos)  
 127 + - **Aceite:** `RN010_ValorNoLimite_Aprovado`; `RN010_VariosN
          +oDia_ConsomeNaOrdem`;  
 128 + `RN010_LimiteEsgotado_Recusa`; `RN010_EmViagem_Amplia50`; +`RN010_Sabado_MesmoLimite`  
 129 + - **Commit:**  
 130 +  
 131 +- [ ] **T-014** — Aplica o limite de hospedagem por diária  
 132 + - **Atende:** RN-011, AMB-003, AMB-008, AMB-010  
 133 + - **Depende de:** T-011, T-013 · **paralela com T-012**  
 134 + - **Aceite:** `RN011_LimitePorDiaria`; `RN011_ViagemNaoAmpli
          +a`;  
 135 + `RN011_HospedagensNaoDividemLimite`  
 136 + - **Commit:**  
 137 +  
 138 +## Fase 3 — Integração e casos de borda  
 139 +  
 140 +- [ ] **T-015** — Motor: orquestra as regras na ordem da spec
+e calcula o resumo  
 141 + - **Atende:** spec seções 4.2 e 8; RN-001 a RN-011  
 142 + - **Depende de:** T-003, T-006 a T-014 · **sequencial**  
 143 + - **Aceite:** `Motor_PrimeiraRegraQueRecusaDefineOMotivo`; `
          +Motor_ResumoSomaSemDiferenca`;  
 144 + `Motor_ItensNaOrdemDaEntrada`  
 145 + - **Commit:**  
 146 +  
 147 +- [ ] **T-018** — Testa os casos de borda que envolvem mais de + uma regra  
 148 + - **Atende:** spec seção 7; RN-001, RN-007 a RN-012  
 149 + - **Depende de:** T-015 · **paralela com T-016**  
 150 + - **Aceite:** `RN001_RN007_100_004_ViraCemENaoExige`; `RN010
          +_ItemRecusado_NaoConsomeLimite`;  
 151 + `RN009_RN010_DiaDoCheckOut_Ampliado`; `RN007_RN009_HotelSe
          +mNota_AmpliaAlimentacao`;  
 152 + `RN008_RN011_DiariasAbsurdas_PagaUmaDiaria`; `Motor_ListaV
          +azia_TotaisZero`  
 153 + - **Commit:**  
 154 +  
 155 +## Fase 4 — Entrada, saída e CLI  
 156 +  
 157 +- [ ] **T-004** — Lê e valida a solicitação  
 158 + - **Atende:** RN-012, spec 4.1  
 159 + - **Depende de:** T-002 · **paralela**  
 160 + - **Aceite:** `RN012_CampoAusente_CitaOCampo`; `RN012_TipoOu
          +DataInvalidos_Rejeita`;  
 161 + `RN012_InicioDepoisDoFim_Rejeita`; `RN012_IdVazio_Rejeita`
+; `RN012_IdRepetido_Rejeita`;  
 162 + `RN012_FornecedorVazio_Aceita`; `RN012_ListaVazia_Aceita`
163 + - **Commit:**  
 164 +  
 165 +- [ ] **T-005** — Escreve o resultado em JSON  
 166 + - **Atende:** spec 4.2; plano DT-004  
 167 + - **Depende de:** T-002 · **paralela**  
 168 + - **Aceite:** `Saida_TemTodosOsCamposDaSpec`; `Saida_StatusE
          +Motivo_ComoNaSpec`;  
 169 + `Saida_AcentosLegiveis`  
 170 + - **Commit:**  
 171 +  
 172 +- [ ] **T-016** — Comando `calcular`, códigos de saída e grava
+ção segura  
 173 + - **Atende:** spec seção 4; RN-012; plano DT-005  
 174 + - **Depende de:** T-004, T-005, T-015 · **paralela com T-018 +**  
 175 + - **Aceite:** `Cli_EntradaValida_GravaECodigo0`; `RN012_Entr
          +adaInvalida_NaoGravaECodigo1`;  
 176 + `Cli_UsoIncorreto_Codigo2`  
 177 + - **Commit:**  
 178 +  
 179 +- [ ] **T-017** — Teste de ponta a ponta com o arquivo de exem
+plo  
 180 + - **Atende:** spec seção 9  
 181 + - **Depende de:** T-016 · **paralela com T-019**  
 182 + - **Aceite:** `Exemplo_ItensETotais_ConformeSecao9` (14 iten
+s, reembolsável R$ 815,43);  
 183 + `Exemplo_DuasExecucoes_MesmaSaida`. Esperados copiados da
+spec, nunca da saída do sistema.  
 184 + - **Commit:**  
 185 +  
 186 +- [ ] **T-019** — README (como rodar e testar) e `CLAUDE.md` a
+pontando para o `plan.md`  
 187 + - **Atende:** entregáveis do desafio; spec seção 9  
 188 + - **Depende de:** T-016 · **paralela com T-017**  
 189 + - **Aceite:** seguir o README num clone limpo gera o resulta
+do do exemplo; `CLAUDE.md` sem  
 190 + campos `<...>`  
 191 + - **Commit:**  
 192 +  
 193 ---
194
195 ## Fase 5 — Envelope (criar no Dia 2)
196
44 -<Novas tasks a partir da mudança de requisito. Numeração conti
-nua de onde parou —  
 45 -não reinicie e não renumere as antigas: a numeração é o eixo d
-a rastreabilidade.>  
 197 +As novas tasks começam em **T-020**. Não renumerar as anterior
+es.  
 198
199 ---
200
201 ## Cobertura
202
51 -Preencha ao fechar cada fase. É a sua própria checagem de rast
-reabilidade — e é  
 52 -exatamente a matriz que a correção vai montar.  
 203 +Atualizada ao concluir cada task. Os nomes dos testes estão no + **Aceite** de cada uma.  
 204
54 -| Regra da spec | Task | Teste |  
 55 -|---|---|---|  
 56 -| RN-001 | T-00X | `<nome do teste>` |  
 57 -| RN-002 | | |  
 58 -| AMB-001 | | |  
 205 +| Regra | Ambiguidades | Task | Testado em | OK |  
 206 +|---|---|---|---|---|  
 207 +| RN-001 | AMB-016 | T-003 | T-003, T-018 | [ ] |  
 208 +| RN-002 | AMB-014 | T-003 | T-003 | [ ] |  
 209 +| RN-003 | AMB-015 | T-006 | T-006 | [ ] |  
 210 +| RN-004 | AMB-013 | T-007 | T-007 | [ ] |  
 211 +| RN-005 | — | T-008 | T-008 | [ ] |  
 212 +| RN-006 | AMB-011, AMB-012 | T-010 | T-010 | [ ] |  
 213 +| RN-007 | AMB-004, AMB-005 | T-009 | T-009, T-018 | [ ] |  
 214 +| RN-008 | AMB-010, AMB-019 | T-011 | T-011, T-018 | [ ] |  
 215 +| RN-009 | AMB-006, AMB-007, AMB-009, AMB-018 | T-012 | T-012, + T-018 | [ ] |  
 216 +| RN-010 | AMB-001, AMB-002, AMB-003, AMB-008, AMB-017 | T-013 + | T-013, T-018 | [ ] |  
 217 +| RN-011 | AMB-003, AMB-008, AMB-010 | T-014 | T-014, T-018 | +[ ] |  
 218 +| RN-012 | — | T-004 | T-004, T-016 | [ ] |

● Escrevi o tasks.md (specs/001-motor-reembolso/tasks.md) com 19 tasks, cada uma
com as regras que atende, dependências e testes de aceite.

┌──────┬───────────────────────┬────────────────────┐
│ Onda │ Tasks │ Execução │
├──────┼───────────────────────┼────────────────────┤
│ 0 │ T-001 → T-002 │ sequencial │
├──────┼───────────────────────┼────────────────────┤
│ 1 │ T-003 a T-011 e T-013 │ até 10 em paralelo │
├──────┼───────────────────────┼────────────────────┤
│ 2 │ T-012 e T-014 │ em paralelo │
├──────┼───────────────────────┼────────────────────┤
│ 3 │ T-015 (motor) │ sequencial │
├──────┼───────────────────────┼────────────────────┤
│ 4 │ T-016 e T-018 │ em paralelo │
├──────┼───────────────────────┼────────────────────┤
│ 5 │ T-017 e T-019 │ em paralelo │
└──────┴───────────────────────┴────────────────────┘

O paralelismo depende da T-002, que define os tipos e contratos usados por
todas as outras. Revise bem essa entrega antes de disparar a onda 1: um
contrato errado se espalha por até dez tasks.

Também recomendo não rodar as dez de uma vez. Você precisa ler cada diff, e
isso pesa na seção de diligência do relatório. Três ou quatro por vez é um
ritmo mais fácil de revisar, cada uma em seu próprio worktree.

O tasks.md ainda não foi commitado. Ele deve entrar no git antes do primeiro
código, para o histórico mostrar a ordem spec → plano → tasks → código.

Quer que eu faça o commit e o push do tasks.md, como docs(tasks): tasks T-001
a T-019 com ondas de paralelismo?
