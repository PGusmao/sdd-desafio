> <ide_opened_file>The user opened the file
> c:\estudo\IA\sdd-desafio\specs\001-motor-reembolso\spec.md in the IDE. This
> may or may not be related to the current task.</ide_opened_file>

> revise o schema @exemplos/despesas-exemplo.json e as polticas do
> @DESAFIO.md, cruze com as Ambiguidades já encontradas e mapeei se ainda falta
> definir algum cenario para mapear antes de partir para a implementação
> ⎿  Read exemplos\despesas-exemplo.json (140 lines)
> ⎿  Read DESAFIO.md (216 lines)

● Vou ler a spec atual e os demais artefatos para cruzar com o exemplo e a
política.

Read 1 file, listed 1 directory (ctrl+o to expand)

● Revisei a spec 1.1, o DECISIONS.md, o plan.md e o tasks.md, e comparei tudo
com o exemplo e com a política. A spec está bem resolvida, mas sete cenários
ainda ficariam para o código decidir, o que quebra a regra 2 do desafio.
Também há 8 decisões que você ainda não confirmou.

O que já está fechado

- Exemplo: fiz as contas dos 14 itens de despesas-exemplo.json com as regras
  atuais. O resultado bate com a tabela da seção 9: solicitado R$ 1.861,84,
  reembolsável R$ 815,43, não reembolsável R$ 1.046,41.
- Política: os itens 1 a 9 do RH têm, cada um, pelo menos uma regra (RN) e uma
  ambiguidade (AMB) resolvida.
- Casos de borda: cada linha da seção 7 tem um teste nomeado em alguma task.

1. Decisões que ainda são do agente, não suas

Oito ambiguidades estão marcadas como A revisar: AMB-001, 002, 003, 009, 012,
013, 014 e 017. O relatório vai pedir que você defenda essas decisões.
Confirme ou mude cada uma antes da T-013 e da T-010, porque é ali que elas
viram código.

2. Cenários que a spec ainda não decide

#: G1
Cenário: Categoria escrita com separador diferente: transporte urbano ou
Transporte-Urbano
Por que é um problema: A RN-002 só ignora maiúsculas, acentos e espaços nas
pontas. Esses dois casos seriam recusados como fora da política, o que
contradiz a AMB-014 ("a diferença é de digitação").
Proposta (você decide): Tratar espaço e hífen internos como \_. A outra opção
é manter a regra estrita e registrar isso como decisão.
────────────────────────────────────────
#: G2
Cenário: Hospedagem que termina depois do período: check-in em 30/07, "5
diarias"
Por que é um problema: Hoje paga as 5 diárias (R$ 1.250), inclusive as
noites de agosto. Já a hospedagem que começa antes do período é recusada
inteira. Essa assimetria não está registrada em lugar nenhum.
Proposta (você decide): Manter, porque vale a data do check-in, e registrar
como AMB com um caso de borda. A outra opção é pagar só as diárias que
caem dentro do período.
────────────────────────────────────────
#: G3
Cenário: Valor de limite_aplicado na hospedagem
Por que é um problema: Não está claro se é R$ 250 ou R$ 250 × número de
diárias (para a d-010, 250 ou 500).
Proposta (você decide): 250 × diárias, que é o limite de fato usado.
────────────────────────────────────────
#: G4
Cenário: Valores esperados de em_viagem e limite_aplicado no exemplo
Por que é um problema: A tabela da seção 9 não tem essas colunas. O teste da
T-017 não consegue verificá-las sem copiar a saída do próprio sistema, o
que o plano proíbe.
Proposta (você decide): Incluir as duas colunas. Por exemplo: d-011 em
viagem, com limite de 90; d-010 em viagem, com limite de 500.
────────────────────────────────────────
#: G5
Cenário: Texto da justificativa
Por que é um problema: Só existe um modelo de frase, e o DT-004 diz que os
testes comparam o texto exato. Faltam modelos para pagamento parcial de
segundo item ("restavam R$ 20,00"), item em viagem, limite esgotado por
vários itens, duplicata e falta de nota.
Proposta (você decide): Ou um modelo por motivo na spec, ou a spec define só
o conteúdo mínimo obrigatório (motivo, limite, valor cortado, id citado) e
o teste verifica "contém".
────────────────────────────────────────
#: G6
Cenário: Chave de duplicata
Por que é um problema: A RN-006 não diz se compara a categoria padronizada,
ou seja, se ALIMENTACAO e alimentacao são cópias. Além disso, o fornecedor
ignora maiúsculas, mas não acentos, ao contrário da categoria.
Proposta (você decide): Comparar a categoria padronizada e normalizar o
fornecedor como a categoria.
────────────────────────────────────────
#: G7
Cenário: Leitura das diárias (RN-008)
Por que é um problema: "Imediatamente antes" não diz se aceita espaço
(2diarias / 2 diarias). "3 pernoites" contém "noites", e não está definido
se conta.
Proposta (você decide): Número, espaço opcional, palavra inteira diaria(s)
ou noite(s). "Pernoite" não conta, ou passa a contar, mas a escolha fica
escrita. Incluir esses exemplos no Aceite.

3. Casos de borda que faltam na seção 7

Estes já têm resposta pelas regras atuais. Só falta escrever e testar:

- R$ 0,004: vira R$ 0,00 e sai ignorado, porque a RN-001 roda antes da RN-003.
- categoria: "": é aceita pela RN-012 e sai recusado com
  CATEGORIA_NAO_REEMBOLSAVEL.
- Três cópias da mesma despesa: uma é paga e as outras duas citam o id dela.
- Duas hospedagens idênticas na mesma data (dois quartos, por exemplo): hoje
  viram duplicata. Vale juntar à pergunta aberta das "duas refeições reais" na
  seção 10.

Se você aprovar

A entrada D-002 no DECISIONS.md sobe a spec para a versão 1.2, com AMB-020 a
AMB-022 para G1, G2 e G7, e ajustes nas regras RN-002, 006, 008 e 011 e nas
seções 4.2, 7 e 9.

Tasks afetadas: T-003, T-005, T-010, T-011, T-014, T-017 e T-018. Nenhum
código existe ainda, então o custo é só de documentação.

Quais propostas de G1 a G7 você aceita, e o que muda? Com as suas decisões, eu
escrevo a spec 1.2 e a entrada D-002 no DECISIONS.md, e você revisa antes do
commit docs(spec).

> /model sonnet
> ⎿  Set model to claude-sonnet-5-5

> <ide_selection>The user selected the lines 56 to 56 from
> c:\estudo\IA\sdd-desafio\exemplos\despesas-exemplo.json:
> tem_nota_fiscal

This may or may not be related to the current task.</ide_selection>

> Eu revisei as AMBs que estavão como "_Revisar_" aplique o D-002 adicionando o
> AMB-02 à 022 e faça os ajustes nas regras necessarias.
> avaliei o levantamento e aceito às propostas, com resalvas:
> G1 - Tratar espaços e quaisquer caracteres especiais internos como \_
> (atribuir padrão de regex ao plan.md)
> G2 - Manter pois vale a data do check-in e faça o registro do AMB como case
> de borda
> G3 - Esta correto, o limite é de 250 x diarias
> G4 - Incluir as duas colunas
> G5 - Defina o modelo por motivo na spec, assim garante a padronização e
> rastreabilidade dos edge-cases
> G6 - De acordo
> G7 - Pernoite passa a contar e deve conter exemplos similares, e abordar os
> espaços opcionais, numeros e palavras inteiras.

Baseando nas definições acima, ajuste a spec 1.2 e dê entrada em D-002

● Primeiro vou conferir se você alterou a spec ao revisar as AMBs, para aplicar
o D-002 sobre o texto atual.

Searched for 1 pattern, ran 1 shell command (ctrl+o to expand)

● Você só reformatou o arquivo e marcou as 19 AMBs como Decidida; o conteúdo das
regras não mudou. Vou ler o texto atual das seções que vou editar.

Read 1 file (ctrl+o to expand)

● Confirmado: a única mudança sua na spec foi de formatação e as 19 AMBs agora
estão como Decidida. Antes de editar, vou ver se há um formatador disponível
para manter as tabelas alinhadas.

Ran 1 shell command · 1 failed (ctrl+o to expand)

● Prettier não está disponível no ambiente. Vou editar a spec primeiro e alinhar
as tabelas com um script depois, para o diff ficar limpo. · summary

● Update(specs\001-motor-reembolso\spec.md)
⎿  Added 1 line, removed 1 line
1 # Spec — Motor de Cálculo de Reembolso
2
3 -**Versão:** 1.1 · **Status:** rascunho · **Última alteração:** 2
-026-12-16  
 3 +**Versão:** 1.2 · **Status:** rascunho · **Última alteração:** 2
+026-12-17  
 4
5 ---
6

● Update(specs\001-motor-reembolso\spec.md)
⎿  Added 3 lines, removed 3 lines
74 | `itens[].valor_reembolsavel` | número | Quanto
será reembolsado |
75 | `itens[].status` | texto | `aprov
          ado`, `parcial`, `recusado` ou `ignorado` |
76 | `itens[].motivo` | texto | Código
do motivo (tabela abaixo) |
77 -| `itens[].justificativa` | texto | Frase
-em português com a razão e os números usados |  
 78 -| `itens[].em_viagem` | verdadeiro/falso | A data - do item é dia de viagem (RN-009) |  
 79 -| `itens[].limite_aplicado` | número ou nulo | Limite - usado; nulo se o item não chegou à fase de limite |  
 77 +| `itens[].justificativa` | texto | Frase
+montada pelo modelo do `motivo` (seção 4.3) |  
 78 +| `itens[].em_viagem` | verdadeiro/falso | A data + do item é dia de viagem (RN-009), seja qual for o `status` |  
 79 +| `itens[].limite_aplicado` | número ou nulo | Limite + usado: o do dia (alimentação, transporte) ou R$ 250,00 × diári
+as (hospedagem); nulo se o item não chegou à fase de limite |  
 80
81 Valores monetários têm no máximo duas casas decimais.
82

● Update(specs\001-motor-reembolso\spec.md)
⎿  Added 1 line, removed 1 line
131 "valor_reembolsavel": 0.0,
132 "status": "recusado",
133 "motivo": "LIMITE_ESGOTADO",
134 - "justificativa": "Limite diário de R$ 60,00 já consumido - por d-001.",  
 134 + "justificativa": "Limite diário de alimentação é R$ 60,0
+0 e já foi consumido por d-001.",  
 135 "em_viagem": false,
136 "limite_aplicado": 60.0
137 }

● Agora a seção 4.3 com os modelos de justificativa (G5), inserida antes das
regras de negócio.

● Update(specs\001-motor-reembolso\spec.md)
⎿  Added 37 lines
139 }
140 ```      141 
      142 +### 4.3 Modelos de justificativa                              
      143 +                                                              
      144 +A`justificativa`é sempre o modelo do`motivo`abaixo, com os
          + campos entre chaves preenchidos e                            
      145 +mais nenhum texto. O texto é exato: dois itens com o mesmo`mo
+tivo`e os mesmos números têm a                               
      146 +mesma justificativa.                                          
      147 +                                                              
      148 +| Campo           | Como é escrito                            
          +                                                              
          +               |                                              
      149 +| --------------- | ------------------------------------------
          +--------------------------------------------------------------
          +-------------- |                                              
      150 +|`{valor}`, `{limite}`, `{excedente}`, `{restante}`| Dinheir
          +o:`R$ 1.250,00`(ponto nos milhares, vírgula nos centavos, se
          +mpre duas casas); negativo:`-R$ 45,00`|                     
      151 +|`{excedente}`  |`valor_solicitado`−`valor_reembolsavel`
          +                                                              
          +               |                                              
      152 +|`{restante}`   | Limite do dia menos o que os itens anterio
          +res já consumiram                                             
          +               |                                              
      153 +|`{rotulo}`     |`alimentação`ou`transporte urbano`     
          +                                                              
          +               |                                              
      154 +|`{limite_txt}` |`{limite}`; em viagem, `{limite} (ampliado + em 50% por viagem)`                                         
          +               |                                              
      155 +|`{diarias}`    |`1 diária`ou`N diárias`(RN-008)        
          +                                                              
          +               |                                              
      156 +|`{ids}`        |`id`dos itens que consumiram o limite do 
          +dia, na ordem da entrada:`d-1`, `d-1 e d-2`, `d-1, d-2 e d-3`          +              |                                               
      157 +|`{id_mantida}` |`id`da despesa mantida entre as duplicata
          +s (RN-006)                                                    
          +               |                                              
      158 +|`{categoria}`  | Categoria já padronizada do item (RN-002) 
          +                                                              
          +               |                                              
      159 +|`{data}`, `{inicio}`, `{fim}`| Data no formato`dd/mm/aaaa`          +                                                              
          +               |                                              
      160 +                                                              
      161 +|`motivo`                    | Categoria                | Mo
          +delo                                                          
          +                                               |              
      162 +| ---------------------------- | ------------------------ | --
          +--------------------------------------------------------------
          +---------------------------------------------- |              
      163 +|`DENTRO_DO_LIMITE`          | alimentação, transporte  |`L
+imite diário de {rotulo} é {limite_txt}; valor dentro do limit
+e.`                                           |              
      164 +|`DENTRO_DO_LIMITE`          | hospedagem               |`L
+imite de hospedagem é {limite} ({diarias} × R$ 250,00); valor
+dentro do limite.`                            |              
      165 +|`LIMITE_EXCEDIDO`           | alimentação, transporte  |`L
+imite diário de {rotulo} é {limite_txt}; excedente de {exceden
+te} cortado.`                                 |              
      166 +|`LIMITE_EXCEDIDO`           | alimentação, transporte, quan
          +do itens anteriores do dia já consumiram parte do limite |`Li
+mite diário de {rotulo} é {limite_txt}; restavam {restante} ap
+ós {ids}; excedente de {excedente} cortado.`|                
      167 +|`LIMITE_EXCEDIDO`           | hospedagem               |`L
+imite de hospedagem é {limite} ({diarias} × R$ 250,00); excede
+nte de {excedente} cortado.`                  |              
      168 +|`LIMITE_ESGOTADO`           | alimentação, transporte  |`L
+imite diário de {rotulo} é {limite_txt} e já foi consumido por + {ids}.`                                      |              
      169 +|`SEM_NOTA_FISCAL`           | todas                    |`D
+espesa de {valor} excede R$ 100,00 e exige nota fiscal, que nã
+o foi informada.`                             |              
      170 +|`DUPLICATA`                 | todas                    |`D
+uplicata de {id_mantida}: mesma data, categoria, fornecedor e
+valor.`                                       |              
      171 +|`CATEGORIA_NAO_REEMBOLSAVEL`| todas                    |`C
+ategoria '{categoria}' não é coberta pela política de reembols
+o.`                                           |              
      172 +|`FORA_DO_PERIODO`           | todas                    |`D
+ata {data} fora do período de {inicio} a {fim}.`             
          +                                               |              
      173 +|`VALOR_NAO_POSITIVO`        | todas                    |`V
+alor de {valor} não é positivo; despesa ignorada.`           
          +                                               |              
      174 +                                                              
      175 +Exemplos:`Limite diário de alimentação é R$ 90,00 (ampliado e
+m 50% por viagem); valor dentro do limite.` ·                 
      176 +`Limite diário de alimentação é R$ 60,00; restavam R$ 20,00 ap
+ós d-020; excedente de R$ 10,00 cortado.` ·                   
      177 +`Limite de hospedagem é R$ 500,00 (2 diárias × R$ 250,00); val
+or dentro do limite.`  
 178 +  
 179 ## 5. Regras de negócio
180
181 ### RN-001 — Arredondamento

● Agora as regras RN-002, RN-004, RN-006, RN-008 e RN-011.

● Update(specs\001-motor-reembolso\spec.md)
⎿  Added 1 line, removed 1 line
153 | `{rotulo}` | `alimentação` ou `transporte urbano`

                          |
      154  | `{limite_txt}`  | `{limite}`; em viagem, `{limite} (ampliado
            em 50% por viagem)`
                          |
      155  | `{diarias}`     | `1 diária` ou `N diárias` (RN-008)

                          |
      156 -| `{ids}`         | `id` dos itens que consumiram o limite do
          -dia, na ordem da entrada: `d-1`, `d-1 e d-2`, `d-1, d-2 e d-3`
          -              |
      156 +| `{ids}`         | `id` dos itens que consumiram o limite do
          +dia, na ordem da entrada: `d-001`, `d-001 e d-002`, `d-001, d-
          +002 e d-003` |
      157  | `{id_mantida}`  | `id` da despesa mantida entre as duplicata
           s (RN-006)
                          |
      158  | `{categoria}`   | Categoria já padronizada do item (RN-002)

                          |
      159  | `{data}`, `{inicio}`, `{fim}` | Data no formato `dd/mm/aaaa`

                          |

● Update(specs\001-motor-reembolso\spec.md)
⎿  Added 10 lines, removed 4 lines
186
187 ### RN-002 — Padronização de categoria
188
189 -**Regra:** a categoria é comparada ignorando maiúsculas/minúsc
-ulas, acentos e espaços nas pontas.  
 190 -As categorias da política são `alimentacao`, `transporte_urban
          -o` e `hospedagem`.  
 191 -**Origem:** política do RH, itens 1–3 e 9 (AMB-014)  
 192 -**Aceite:** `ALIMENTACAO` e `Alimentação` são tratadas como `a
          -limentacao`.  
 189 +**Regra:** a categoria é padronizada: sem acentos e em minúscu
+las; qualquer sequência de espaços  
 190 +ou de caracteres que não sejam letra nem dígito (hífen, barra, + ponto, `_`, etc.) no meio do texto  
 191 +vira um único `_`; as sequências nas pontas são descartadas. A + categoria padronizada é a usada em  
 192 +todas as regras e na saída. Categoria sem nenhuma letra ou díg
+ito fica vazia e está fora da  
 193 +política. As categorias da política são `alimentacao`, `transp
          +orte_urbano` e `hospedagem`.  
 194 +A mesma padronização é usada para comparar fornecedores (RN-00
+6).  
 195 +**Origem:** política do RH, itens 1–3 e 9 (AMB-014, AMB-020)  
 196 +**Aceite:** `ALIMENTACAO` e `Alimentação` viram `alimentacao`; + `Transporte Urbano`,  
 197 +`transporte-urbano`, `transporte / urbano` e `TRANSPORTE__UR
          +BANO` viram `transporte_urbano`;  
 198 +`transporteurbano` não é categoria da política; `Café & Bar` v
+ira `cafe_bar`.  
 199
200 ### RN-003 — Valor não positivo
201

● Update(specs\001-motor-reembolso\spec.md)
⎿  Added 6 lines, removed 3 lines
206
207 ### RN-004 — Período de competência
208
209 -**Regra:** só é reembolsável a despesa com `inicio` ≤ `data` ≤ - `fim`.  
 210 -**Origem:** política do RH, item 7 (AMB-013)  
 211 -**Aceite:** `d-008` (15/04) é recusada; `d-014` (31/07) é acei
-ta no período.  
 209 +**Regra:** só é reembolsável a despesa com `inicio` ≤ `data` ≤ + `fim`. Na hospedagem, `data` é o  
 210 +check-in: com check-in dentro do período, todas as diárias são + avaliadas, inclusive as que passam  
 211 +de `fim`; com check-in antes de `inicio`, a despesa inteira é
+recusada.  
 212 +**Origem:** política do RH, item 7 (AMB-013, AMB-021)  
 213 +**Aceite:** `d-008` (15/04) é recusada; `d-014` (31/07) é acei
+ta no período; hospedagem com  
 214 +check-in em 30/07 e 5 diárias, num período que termina em 31/0
+7, é avaliada por inteiro.  
 215
216 ### RN-005 — Categoria fora da política
217

● Update(specs\001-motor-reembolso\spec.md)
⎿  Added 7 lines, removed 5 lines
221
222 ### RN-006 — Duplicatas
223
224 -**Regra:** são duplicatas as despesas com mesma data, categori
-a, fornecedor (ignorando  
 225 -maiúsculas/minúsculas e espaços nas pontas) e valor arredondad
-o. Mantém-se uma: a primeira na  
 226 -ordem da entrada que tenha nota fiscal ou, se nenhuma tiver, a - primeira. As demais são recusadas.  
 227 -A descrição não é comparada.  
 224 +**Regra:** são duplicatas as despesas com mesma data, mesma ca
+tegoria padronizada e mesmo  
 225 +fornecedor, ambos padronizados como na RN-002 (a comparação nã
+o altera o texto do fornecedor), e  
 226 +mesmo valor arredondado. Mantém-se uma: a primeira na ordem da + entrada que tenha nota fiscal ou,  
 227 +se nenhuma tiver, a primeira. As demais são recusadas. A descr
+ição não é comparada.  
 228 **Origem:** política do RH, item 8 (AMB-011, AMB-012)
229 -**Aceite:** `d-006` é paga (R$ 54,90); `d-007` é recusada cita
-ndo `d-006`.  
 229 +**Aceite:** `d-006` é paga (R$ 54,90); `d-007` é recusada cita
+ndo `d-006`; duas despesas iguais,  
 230 +uma com `ALIMENTACAO` e outra com `alimentacao`, ou com fornec
+edor `Bistro Central` e  
 231 +`bistro-central`, também são duplicatas.  
 232
233 ### RN-007 — Nota fiscal
234

● Update(specs\001-motor-reembolso\spec.md) ⎿  Added 26 lines, removed 7 lines
240
241 ### RN-008 — Quantidade de diárias
242
243 -**Regra:** numa despesa de hospedagem, a quantidade de diárias - é o número em algarismos escrito  
 244 -imediatamente antes de "diaria(s)" ou "noite(s)" na descrição
-(ignorando maiúsculas e acentos).  
 245 -Sem esse padrão, com número zero ou com número maior que a qua
-ntidade de dias do período  
 246 -(de `inicio` a `fim`, inclusive), é 1. Havendo mais de um, val
-e o primeiro.  
 247 -**Origem:** política do RH, item 3 (AMB-010, AMB-019)  
 248 -**Aceite:** "Hotel Rio - 2 diarias" → 2; "Airbnb 3 noites" → 3
-; "Hotel centro" → 1;  
 249 -"Duas noites" → 1; num período de 31 dias, "31 noites" → 31 e
-"99999999 noites" → 1.  
 243 +**Regra:** numa despesa de hospedagem, a quantidade de diárias + é o número inteiro, em algarismos,  
 244 +seguido de uma destas palavras inteiras: `diária`, `noite` ou +`pernoite`, no singular ou no plural  
 245 +(ignorando maiúsculas e acentos). Os espaços entre o número e
+a palavra são opcionais. O número  
 246 +não pode fazer parte de uma palavra nem de um número decimal,
+e a palavra não pode ser o início de  
 247 +outra maior. Havendo mais de uma ocorrência válida, vale a pri
+meira. Sem ocorrência, com número  
 248 +zero ou com número maior que a quantidade de dias do período (
+de `inicio` a `fim`, inclusive), é 1.  
 249 +**Origem:** política do RH, item 3 (AMB-010, AMB-019, AMB-022)
250 +**Aceite:**  
 251
252 +| Descrição | Diárias | Por quê  
 + |  
 253 +| ----------------------------------- | ------: | ------------
+---------------------------- |  
 254 +| `Hotel Rio - 2 diarias` | 2 | caso base  
 + |  
 255 +| `Airbnb 3 noites` | 3 | "noites"  
 + |  
 256 +| `Hotel Copa, 2 Diárias` | 2 | maiúsculas e + acento |  
 257 +| `2diarias` | 2 | espaço opcio
+nal |  
 258 +| `4   PERNOITES` | 4 | "pernoites"
+e vários espaços |  
 259 +| `1 pernoite` | 1 | singular  
 + |  
 260 +| `2 noites e 3 diarias` | 2 | vale a prime
+ira ocorrência |  
 261 +| `Apto2 3 noites` | 3 | o `2` está c
+olado em letra; não vale |  
 262 +| `Hotel centro` | 1 | sem ocorrênc
+ia |  
 263 +| `Duas noites` | 1 | número por e
+xtenso |  
 264 +| `1,5 diarias` | 1 | número decim
+al |  
 265 +| `2 diariamente` | 1 | "diária" é i
+nício de outra palavra |  
 266 +| `0 noites` | 1 | zero  
 + |  
 267 +| `31 noites` (período de 31 dias) | 31 | igual aos di
+as do período |  
 268 +| `99999999 noites` | 1 | maior que os + dias do período |  
 269 +  
 270 ### RN-009 — Dias de viagem
271
272 **Regra:** uma hospedagem com data D e N diárias torna dias de
viagem as datas de D até D+N,

● Update(specs\001-motor-reembolso\spec.md)
⎿  Added 5 lines, removed 3 lines
289
290 **Regra:** cada despesa de hospedagem tem limite de R$ 250,00
× quantidade de diárias (RN-008);
291 o excedente é cortado. A viagem **não** amplia este limite. De
spesas de hospedagem não dividem
292 -limite entre si.  
 293 -**Origem:** política do RH, itens 3 e 4 (AMB-003, AMB-008, AMB
--010)  
 294 -**Aceite:** `d-010` (R$ 480,00, 2 diárias) paga R$ 480,00; R$
-600,00 com 2 diárias paga R$ 500,00.  
 292 +limite entre si. O `limite_aplicado` do item é o limite total, + R$ 250,00 × diárias.  
 293 +**Origem:** política do RH, itens 3 e 4 (AMB-003, AMB-008, AMB
+-010, AMB-021)  
 294 +**Aceite:** `d-010` (R$ 480,00, 2 diárias) paga R$ 480,00 e te
+m `limite_aplicado` R$ 500,00;  
 295 +R$ 600,00 com 2 diárias paga R$ 500,00; check-in em 30/07, 5 d
+iárias e R$ 1.250,00 com nota,  
 296 +num período que termina em 31/07, paga R$ 1.250,00.  
 297
298 ### RN-012 — Solicitação inválida
299

● Troco um exemplo fraco da tabela (Apto2 3 noites daria 3 de qualquer jeito)
por um que exercita a regra de verdade.

● Update(specs\001-motor-reembolso\spec.md)
⎿  Added 1 line, removed 1 line
258 | `4   PERNOITES` | 4 | "pernoites"
e vários espaços |
259 | `1 pernoite` | 1 | singular
|
260 | `2 noites e 3 diarias` | 2 | vale a prime
ira ocorrência |
261 -| `Apto2 3 noites` | 3 | o `2` está c
-olado em letra; não vale |  
 261 +| `Apto2 noites` | 1 | o `2` está c
+olado em letra; não vale |  
 262 | `Hotel centro` | 1 | sem ocorrênc
ia |
263 | `Duas noites` | 1 | número por e
xtenso |
264 | `1,5 diarias` | 1 | número decim
al |

Read 1 file (ctrl+o to expand)

● Agora as AMBs: ajustes em AMB-010, 011 e 014, e as novas AMB-020 a 022.

● Update(specs\001-motor-reembolso\spec.md)
⎿  Added 1 line, removed 1 line
387
388 **Texto original do RH:** "Hospedagem tem limite de R$ 250 por
diária."
389 **O que não está claro:** a entrada não informa quantas diária
s há num lançamento.
390 -**Decisão:** lê da descrição; sem indicação, 1.  
 390 +**Decisão:** lê da descrição; sem indicação, 1. O que conta co
+mo indicação está em AMB-022.  
 391 **Justificativa:** evita cortar quem agrupou diárias e declaro
u isso.
392 **Regra afetada:** RN-008, RN-011 · _Decidida_
393

● Update(specs\001-motor-reembolso\spec.md)
⎿  Added 3 lines, removed 2 lines
395
396 **Texto original do RH:** "Duplicatas devem ser tratadas."
397 **O que não está claro:** quais campos definem "igual" e o que
fazer com a cópia.
398 -**Decisão:** mesma data, categoria, fornecedor e valor; paga u
-ma e recusa as cópias.  
 399 -**Justificativa:** descrição redigitada de forma diferente não - deve gerar pagamento em dobro.  
 398 +**Decisão:** mesma data, categoria, fornecedor e valor; paga u
+ma e recusa as cópias. Categoria e  
 399 +fornecedor são comparados já padronizados (RN-002, AMB-020); a + descrição não entra.  
 400 +**Justificativa:** descrição ou grafia redigitada de forma dif
+erente não deve gerar pagamento em dobro.  
 401 **Regra afetada:** RN-006 · _Decidida_
402
403 ### AMB-012 — Qual cópia é mantida

● Update(specs\001-motor-reembolso\spec.md)
⎿  Added 2 lines, removed 1 line
420
421 **Texto original do RH:** "Categorias fora da política não são
reembolsáveis."
422 **O que não está claro:** `ALIMENTACAO` (`d-014`) é uma catego
ria diferente?
423 -**Decisão:** não; grafia (caixa, acento, espaços nas pontas) é - irrelevante.  
 423 +**Decisão:** não; grafia (caixa, acento, espaços e separadores
+) é irrelevante; separadores estão  
 424 +em AMB-020.  
 425 **Justificativa:** a despesa é a mesma; a diferença é de digit
ação.
426 **Regra afetada:** RN-002 · _Decidida_
427

● Update(specs\001-motor-reembolso\spec.md)
⎿  Added 36 lines
465 **Justificativa:** um número assim é erro de digitação e infla
ria o limite e os dias de viagem.
466 **Regra afetada:** RN-008, RN-011 · _Decidida_
467
468 +### AMB-020 — Separadores na categoria  
 469 +  
 470 +**Texto original do RH:** "Categorias fora da política não são + reembolsáveis."  
 471 +**O que não está claro:** `transporte urbano` ou `Transporte-U
          +rbano` são a categoria  
 472 +`transporte_urbano` ou outra categoria, fora da política?  
 473 +**Decisão:** o mesmo; espaços e quaisquer caracteres que não s
+ejam letra ou dígito, no meio do  
 474 +texto, viram `_`. O padrão exato fica no `plan.md`.  
 475 +**Justificativa:** é o mesmo raciocínio da AMB-014: a diferenç
+a é de digitação e recusar a despesa  
 476 +puniria quem digitou diferente. `transporteurbano` (sem separa
+dor) continua sendo outra categoria,  
 477 +pois não há como saber que são duas palavras.  
 478 +**Regra afetada:** RN-002, RN-005, RN-006 · _Decidida_  
 479 +  
 480 +### AMB-021 — Hospedagem que termina depois do período  
 481 +  
 482 +**Texto original do RH:** "Despesas devem ser lançadas dentro
+do período de competência."  
 483 +**O que não está claro:** com check-in no período e diárias qu
+e avançam além de `fim` (ex.:  
 484 +check-in em 30/07, 5 diárias), paga tudo, paga só as diárias d
+e julho ou recusa?  
 485 +**Decisão:** vale a data do check-in: paga as diárias inteiras
+, inclusive as que passam de `fim`.  
 486 +Em contrapartida, check-in antes de `inicio` é recusado por in
+teiro (RN-004).  
 487 +**Justificativa:** a entrada tem uma data por despesa e é ela
+que decide o período (AMB-013);  
 488 +dividir a despesa entre competências exigiria um dado que a en
+trada não traz.  
 489 +**Regra afetada:** RN-004, RN-011 · _Decidida_ · registrada co
+mo caso de borda (seção 7) e como  
 490 +pergunta ao RH (seção 10)  
 491 +  
 492 +### AMB-022 — O que vale como "N diárias" na descrição  
 493 +  
 494 +**Texto original do RH:** "Hospedagem tem limite de R$ 250 por + diária."  
 495 +**O que não está claro:** quais escritas da descrição indicam
+a quantidade: `2diarias` sem espaço?  
 496 +`3 pernoites`? `1,5 diarias`? `2 diariamente`?  
 497 +**Decisão:** número inteiro em algarismos, com espaços opciona
+is, seguido da palavra inteira  
 498 +`diária`, `noite` ou `pernoite` (singular ou plural). Número d
+ecimal, número colado em letras e  
 499 +palavra que é início de outra maior não valem.  
 500 +**Justificativa:** a descrição é texto livre; aceitar as escri
+tas usuais evita cortar quem  
 501 +declarou as diárias, e exigir palavras inteiras evita ler quan
+tidade onde não há.  
 502 +**Regra afetada:** RN-008, RN-011 · _Decidida_  
 503 +  
 504 ---
505
506 ## 7. Casos de borda

● Agora os casos de borda (seção 7), a seção 9 com as duas colunas novas e as
perguntas abertas (seção 10).

● Update(specs\001-motor-reembolso\spec.md)
⎿  Added 8 lines
519 | Primeira cópia sem nota | cópia sem nota seguida de
cópia com nota | A com nota é mantida
| RN-006 |
520 | Hospedagens duplicadas | "2 diarias" (mantida) e c
ópia com "5 noites" | Viagem cobre só D a D+
2 | RN-006, RN-009 |
521 | Diárias acima do período | "99999999 noites", R$ 300
,00 com nota | 1 diária: `parcial`, R
$ 250,00 | RN-008, RN-011 |
522 +| Diárias escritas de outro jeito | "2diarias", "3 pernoites"
+, "1,5 diarias", "2 diariamente" | 2, 3, 1 e 1 diária, re
+spectivamente | RN-008 |  
 523 +| Hospedagem termina após o período | check-in 30/07, "5 diari
+as", R$ 1.250,00 com nota, período até 31/07 | `aprovado`, R$
+1.250,00, `limite_aplicado` R$ 1.250,00 | RN-004, RN-011 |  
 524 +| Categoria com separador | `Transporte-Urbano` e `tr
          +ansporte urbano` | Ambas viram `transport
          +e_urbano` | RN-002 |  
 525 +| Categoria sem separador | `transporteurbano`  
 + | `recusado`, `CATEGORIA
          +_NAO_REEMBOLSAVEL` | RN-002, RN-005 |  
 526 +| Categoria vazia | `categoria: ""`  
 + | `recusado`, `CATEGORIA
          +_NAO_REEMBOLSAVEL`; solicitação aceita | RN-005, RN-012 |  
 527 +| Duplicata com grafia diferente | `ALIMENTACAO` e `alimenta
          +cao`, mesmo dia, fornecedor e valor | A segunda é `recusado`
+, `DUPLICATA` | RN-002, RN-006 |  
 528 +| Três cópias | três despesas iguais  
 + | Uma paga; as outras du
+as citam a mesma mantida | RN-006 |  
 529 +| Valor que arredonda para zero | R$ 0,004  
 + | Vira R$ 0,00; `ignorad
          +o` | RN-001, RN-003 |  
 530 | Texto vazio | `fornecedor: ""`
| Processada normalmente
| RN-012 |
531 | `id` vazio | `id: ""`
| Solicitação rejeitada
| RN-012 |
532 | Valor zero | R$ 0,00
| `ignorado`
| RN-003 |

● Update(specs\001-motor-reembolso\spec.md)
⎿  Added 1 line
556
557 - [ ] Processar `exemplos/despesas-exemplo.json` produz o resu
ltado da tabela abaixo.
558 - [ ] Todo item da entrada aparece na saída com `status`, `mot
           ivo` e `justificativa`.
559 +- [ ] Toda `justificativa` é exatamente o modelo do seu `motiv
          +o` (seção 4.3).  
 560 - [ ] `total_reembolsavel` é a soma exata dos itens, sem difer
ença de centavos.
561 - [ ] Cada caso da seção 7 tem o comportamento descrito.
562 - [ ] Uma solicitação inválida não gera arquivo de resultado.

● Bash(python - <<'EOF'
import re…)
⎿  Updated specs\001-motor-reembolso\spec.md +16 -16
562 - [ ] Uma solicitação inválida não gera arquivo de resultado.
563 - [ ] Executar duas vezes a mesma entrada gera o mesmo resulta
do.
564
565 -| `id` | Solicitado | Reembolsável | `status` | `motivo`  
 - |  
 566 -| ----- | ---------: | -----------: | -------- | -------------
-------------- |  
 567 -| d-001 | 72,50 | 60,00 | parcial | LIMITE_EXCEDI
-DO |  
 568 -| d-002 | 38,00 | 0,00 | recusado | LIMITE_ESGOTA
-DO |  
 569 -| d-003 | 100,00 | 80,00 | parcial | LIMITE_EXCEDI
-DO |  
 570 -| d-004 | 100,01 | 0,00 | recusado | SEM_NOTA_FISC
-AL |  
 571 -| d-005 | 89,00 | 0,00 | recusado | CATEGORIA_NAO
-\_REEMBOLSAVEL |  
 572 -| d-006 | 54,90 | 54,90 | aprovado | DENTRO_DO_LIM
-ITE |  
 573 -| d-007 | 54,90 | 0,00 | recusado | DUPLICATA  
 - |  
 574 -| d-008 | 41,00 | 0,00 | recusado | FORA_DO_PERIO
-DO |  
 575 -| d-009 | −45,00 | 0,00 | ignorado | VALOR_NAO_POS
-ITIVO |  
 576 -| d-010 | 480,00 | 480,00 | aprovado | DENTRO_DO_LIM
-ITE |  
 577 -| d-011 | 33,33 | 33,33 | aprovado | DENTRO_DO_LIM
-ITE |  
 578 -| d-012 | 47,20 | 47,20 | aprovado | DENTRO_DO_LIM
-ITE |  
 579 -| d-013 | 690,00 | 0,00 | recusado | SEM_NOTA_FISC
-AL |  
 580 -| d-014 | 61,00 | 60,00 | parcial | LIMITE_EXCEDI
-DO |  
 565 +| `id` | Solicitado | Reembolsável | `status` | `motivo` | `em
          +_viagem` | `limite_aplicado` |  
 566 +| --- | ---: | ---: | --- | --- | --- | ---: |  
 567 +| d-001 | 72,50 | 60,00 | parcial | LIMITE_EXCEDIDO | não | 60
+,00 |  
 568 +| d-002 | 38,00 | 0,00 | recusado | LIMITE_ESGOTADO | não | 60
+,00 |  
 569 +| d-003 | 100,00 | 80,00 | parcial | LIMITE_EXCEDIDO | não | 8
+0,00 |  
 570 +| d-004 | 100,01 | 0,00 | recusado | SEM_NOTA_FISCAL | não | n
+ulo |  
 571 +| d-005 | 89,00 | 0,00 | recusado | CATEGORIA_NAO_REEMBOLSAVEL + | não | nulo |  
 572 +| d-006 | 54,90 | 54,90 | aprovado | DENTRO_DO_LIMITE | não |
+60,00 |  
 573 +| d-007 | 54,90 | 0,00 | recusado | DUPLICATA | não | nulo |  
 574 +| d-008 | 41,00 | 0,00 | recusado | FORA_DO_PERIODO | não | nu
+lo |  
 575 +| d-009 | −45,00 | 0,00 | ignorado | VALOR_NAO_POSITIVO | não
+| nulo |  
 576 +| d-010 | 480,00 | 480,00 | aprovado | DENTRO_DO_LIMITE | sim
+| 500,00 |  
 577 +| d-011 | 33,33 | 33,33 | aprovado | DENTRO_DO_LIMITE | sim |
+90,00 |  
 578 +| d-012 | 47,20 | 47,20 | aprovado | DENTRO_DO_LIMITE | não |
+60,00 |  
 579 +| d-013 | 690,00 | 0,00 | recusado | SEM_NOTA_FISCAL | sim | n
+ulo |  
 580 +| d-014 | 61,00 | 60,00 | parcial | LIMITE_EXCEDIDO | não | 60
+,00 |  
 581
582 **Totais:** solicitado R$ 1.861,84 · reembolsável \*_R$ 815,43_ \* · não reembolsável R$ 1.046,41.
583

● Acrescento a nota da tabela e as perguntas da seção 10; depois alinho todas as
tabelas.

● Update(specs\001-motor-reembolso\spec.md)
⎿  Added 3 lines
579 | d-013 | 690,00 | 0,00 | recusado | SEM_NOTA_FISCAL | sim | n
ulo |
580 | d-014 | 61,00 | 60,00 | parcial | LIMITE_EXCEDIDO | não | 60
,00 |
581
582 +`nulo` é o valor nulo (RN-010, RN-011: o item não chegou à fas
+e de limite). `em_viagem` vale  
 583 +também para item recusado (`d-013`, hospedagem sem nota, ainda + comprova viagem).  
 584 +  
 585 **Totais:** solicitado R$ 1.861,84 · reembolsável \*_R$ 815,43_ \* · não reembolsável R$ 1.046,41.
586
587 ## 10. O que fica em aberto

● Update(specs\001-motor-reembolso\spec.md)
⎿  Added 2 lines, removed 1 line
590 | ------------------------------------------------------------
-------------------- | ---------------------------------------
---------------------------------------------- |
591 | Uma viagem sem hospedagem lançada (bate e volta, hotel pago
pela empresa) conta? | Não conta (RN-009).
|
592 | Hospedagem iniciada antes do período com diárias dentro dele
? | Recusada por inteiro e não comprova via
gem (RN-004, RN-009). |
593 -| Duas hospedagens diferentes para a mesma noite?  
 - | Cada uma tem seu próprio limite (RN-011
-). |  
 593 +| Hospedagem com check-in no período e check-out depois de `fi
          +m`? | Paga as diárias inteiras; vale a data d
+o check-in (RN-004, AMB-021). |  
 594 +| Duas hospedagens diferentes para a mesma noite?  
 + | Cada uma tem seu próprio limite (RN-011
+); se forem idênticas em data, fornecedor e valor, a segunda é + duplicata (RN-006). |  
 595 | Duas refeições reais, iguais em valor e fornecedor, no mesmo
dia? | Tratadas como duplicata (RN-006).
|
596 | Fracionar uma despesa em várias de até R$ 100 para não apres
entar nota? | Não é detectado; o limite diário ainda
se aplica a alimentação e transporte (RN-007). |
597 | Refeição cobrada por hotel (`d-011`) é alimentação ou hosped
agem? | Vale a categoria declarada.
|

● Bash(mkdir -p
"C:/Users/Pedro/AppData/Local/Temp/claude/s/178866298372/scratchpad" &&
cat > "C:/Users/Pedro/AppData/Local/Temp/claude/s/178866298372/scratchpad/
align…)
⎿  Updated specs\001-motor-reembolso\spec.md +106 -106
62
63 ### 4.2 Saída
64
65 -| Campo | Tipo | Signif
-icado |  
 66 -| --------------------------------- | ---------------- | ------
----------------------------------------------------- |  
 67 -| `colaborador`, `periodo` | objeto | Copiad
-os da entrada |  
 68 -| `resumo.total_solicitado` | número | Soma d
-os valores (arredondados) dos itens não `ignorado` |  
 69 -| `resumo.total_reembolsavel` | número | Soma d
-e `valor_reembolsavel` |  
 70 -| `resumo.total_nao_reembolsavel` | número | `total
         -_solicitado` − `total_reembolsavel` |  
 71 -| `itens` | lista | Um res
-ultado por despesa, na ordem da entrada |  
 72 -| `itens[].id`, `data`, `categoria` | texto | Identi
-ficam a despesa; `categoria` já padronizada (RN-002) |  
 73 -| `itens[].valor_solicitado` | número | Valor
-arredondado (RN-001) |  
 74 -| `itens[].valor_reembolsavel` | número | Quanto - será reembolsado |  
 75 -| `itens[].status` | texto | `aprov
         -ado`, `parcial`, `recusado` ou `ignorado` |  
 76 -| `itens[].motivo` | texto | Código - do motivo (tabela abaixo) |  
 77 -| `itens[].justificativa` | texto | Frase
-montada pelo modelo do `motivo` (seção 4.3) |  
 78 -| `itens[].em_viagem` | verdadeiro/falso | A data - do item é dia de viagem (RN-009), seja qual for o `status` |  
 65 +| Campo | Tipo | Signif
+icado  
 + |  
 66 +| --------------------------------- | ---------------- | ------
+---------------------------------------------------------------
+----------------------------------------------------------- |  
 67 +| `colaborador`, `periodo` | objeto | Copiad
+os da entrada  
 + |  
 68 +| `resumo.total_solicitado` | número | Soma d
+os valores (arredondados) dos itens não `ignorado`  
 + |  
 69 +| `resumo.total_reembolsavel` | número | Soma d
+e `valor_reembolsavel`  
 + |  
 70 +| `resumo.total_nao_reembolsavel` | número | `total
         +_solicitado` − `total_reembolsavel`  
 + |  
 71 +| `itens` | lista | Um res
+ultado por despesa, na ordem da entrada  
 + |  
 72 +| `itens[].id`, `data`, `categoria` | texto | Identi
+ficam a despesa; `categoria` já padronizada (RN-002)  
 + |  
 73 +| `itens[].valor_solicitado` | número | Valor
+arredondado (RN-001)  
 + |  
 74 +| `itens[].valor_reembolsavel` | número | Quanto + será reembolsado  
 + |  
 75 +| `itens[].status` | texto | `aprov
         +ado`, `parcial`, `recusado` ou `ignorado`  
 + |  
 76 +| `itens[].motivo` | texto | Código + do motivo (tabela abaixo)  
 + |  
 77 +| `itens[].justificativa` | texto | Frase
+montada pelo modelo do `motivo` (seção 4.3)  
 + |  
 78 +| `itens[].em_viagem` | verdadeiro/falso | A data + do item é dia de viagem (RN-009), seja qual for o `status`  
 + |  
 79 | `itens[].limite_aplicado` | número ou nulo | Limite
usado: o do dia (alimentação, transporte) ou R$ 250,00 × diári
as (hospedagem); nulo se o item não chegou à fase de limite |
80
81 Valores monetários têm no máximo duas casas decimais.
...
145 mais nenhum texto. O texto é exato: dois itens com o mesmo `mo
           tivo` e os mesmos números têm a
146 mesma justificativa.
147
148 -| Campo | Como é escrito  
 -  
 - |  
 149 -| --------------- | ------------------------------------------
---------------------------------------------------------------
--------------- |  
 150 -| `{valor}`, `{limite}`, `{excedente}`, `{restante}` | Dinheir
-o: `R$ 1.250,00` (ponto nos milhares, vírgula nos centavos, se
-mpre duas casas); negativo: `-R$ 45,00` |  
 … +208 lines (ctrl+o to expand)

● O aviso de alteração é do meu próprio script de alinhamento. Vou conferir como
ficaram as tabelas novas.

Ran 1 shell command (ctrl+o to expand)

● Corrijo uma redundância na tabela de campos ({excedente} aparece duas vezes).

● Bash(python - <<'EOF'
p='specs/001-motor-reembolso/spec.md'…)
⎿  Updated specs\001-motor-reembolso\spec.md +12 -12
145 mais nenhum texto. O texto é exato: dois itens com o mesmo `mo
           tivo` e os mesmos números têm a
146 mesma justificativa.
147
148 -| Campo | Como é
-escrito  
 - |  
 149 -| -------------------------------------------------- | -------
---------------------------------------------------------------
------------------------------------------------ |  
 150 -| `{valor}`, `{limite}`, `{excedente}`, `{restante}` | Dinheir
-o: `R$ 1.250,00` (ponto nos milhares, vírgula nos centavos, se
-mpre duas casas); negativo: `-R$ 45,00` |  
 151 -| `{excedente}` | `valor_
          -solicitado` − `valor_reembolsavel`  
 - |  
 152 -| `{restante}` | Limite
-do dia menos o que os itens anteriores já consumiram  
 - |  
 153 -| `{rotulo}` | `alimen
          -tação` ou `transporte urbano`  
 - |  
 154 -| `{limite_txt}` | `{limit
          -e}`; em viagem, `{limite} (ampliado em 50% por viagem)`  
 - |  
 155 -| `{diarias}` | `1 diár
          -ia` ou `N diárias` (RN-008)  
 - |  
 156 -| `{ids}` | `id` do
-s itens que consumiram o limite do dia, na ordem da entrada: `
          -d-001`, `d-001 e d-002`, `d-001, d-002 e d-003` |  
 157 -| `{id_mantida}` | `id` da - despesa mantida entre as duplicatas (RN-006)  
 - |  
 158 -| `{categoria}` | Categor
-ia já padronizada do item (RN-002)  
 - |  
 159 -| `{data}`, `{inicio}`, `{fim}` | Data no - formato `dd/mm/aaaa`  
 - |  
 148 +| Campo | Como é escrito  
 +  
 + |  
 149 +| ----------------------------- | ----------------------------
+--------------------------------------------------------------
+-------------------------- |  
 150 +| `{valor}`, `{limite}` | Dinheiro: `R$ 1.250,00` (pon
+to nos milhares, vírgula nos centavos, sempre duas casas); neg
+ativo: `-R$ 45,00` |  
 151 +| `{excedente}` | Dinheiro: `valor_solicitado` + − `valor_reembolsavel`  
 + |  
 152 +| `{restante}` | Dinheiro: limite do dia meno
+s o que os itens anteriores já consumiram  
 + |  
 153 +| `{rotulo}` | `alimentação` ou `transporte
          + urbano`  
 + |  
 154 +| `{limite_txt}` | `{limite}`; em viagem, `{lim
          +ite} (ampliado em 50% por viagem)`  
 + |  
 155 +| `{diarias}` | `1 diária` ou `N diárias` (R
+N-008)  
 + |  
 156 +| `{ids}` | `id` dos itens que consumira
+m o limite do dia, na ordem da entrada: `d-001`, `d-001 e d-00
          +2`, `d-001, d-002 e d-003` |  
 157 +| `{id_mantida}` | `id` da despesa mantida entr
+e as duplicatas (RN-006)  
 + |  
 158 +| `{categoria}` | Categoria já padronizada do
+item (RN-002)  
 + |  
 159 +| `{data}`, `{inicio}`, `{fim}` | Data no formato `dd/mm/aaaa` +  
 + |  
 160
161 | `motivo` | Categoria
| Mod
elo
|
162 | ---------------------------- | -----------------------------
-------------------------------------------------------- | ---
--------------------------------------------------------------
-------------------------------------------- |

● Spec pronta. Agora o plan.md: padrões de texto (regex da G1 e da G7),
componente de modelos de justificativa e duas decisões técnicas.

● Bash(python - <<'EOF'
p='specs/001-motor-reembolso/plan.md'…)
⎿  Updated specs\001-motor-reembolso\plan.md +112 -46
1 # Plano Técnico — Motor de Cálculo de Reembolso
2
3 -**Versão:** 1.0 · **Baseado na spec:** 1.1  
 3 +**Versão:** 1.1 · **Baseado na spec:** 1.2  
 4
5 > Este arquivo define o COMO. Regra de negócio nova não entra aq
ui: vai para a `spec.md`.
6
...
8
9 ## 1. Stack
10
11 -| Escolha | O quê | Por quê | O que descartei e por quê |  
 12 -|---|---|---|---|  
 13 -| Linguagem | C# sobre .NET 10 | Tipo `decimal` nativo, tipagem - forte e SDK já instalado | Python, Node e Go: não são a escolh
-a do autor; Node e Go ainda não têm decimal nativo |  
 14 -| Testes | xUnit | Padrão do ecossistema; `[Theory]` cobre fron
-teiras com vários valores | MSTest e NUnit: sem vantagem para e
-ste caso |  
 15 -| Parsing/validação | `System.Text.Json` (`JsonDocument`) com v
-alidação escrita à mão | Permite citar o campo exato no erro (R
-N-012) e lê número direto como `decimal` | Desserialização auto
-mática (mensagens genéricas); biblioteca de validação (dependên
-cia a mais) |  
 16 -| Aritmética monetária | `decimal`, `Math.Round(v, 2, MidpointR
         -ounding.AwayFromZero)` | Exato em base 10 | `double` (erro de p
-onto flutuante em dinheiro); centavos inteiros (conversão sem g
-anho havendo `decimal`) |  
 17 -| Linha de comando | Leitura manual dos argumentos | É um único - comando com dois parâmetros | `System.CommandLine`: dependênci
-a desproporcional |  
 11 +| Escolha | O quê  
 + | Por quê  
 + | O que descartei e + por quê  
 + |  
 12 +| -------------------- | --------------------------------------
+------------------------- | -----------------------------------
+------------------------------------------- | -----------------
+---------------------------------------------------------------
+------------------------- |  
 13 +| Linguagem | C# sobre .NET 10  
 + | Tipo `decimal` nativo, tipagem fort
+e e SDK já instalado | Python, Node e Go
+: não são a escolha do autor; Node e Go ainda não têm decimal n
+ativo |  
 14 +| Testes | xUnit  
 + | Padrão do ecossistema; `[Theory]` c
+obre fronteiras com vários valores | MSTest e NUnit: s
+em vantagem para este caso  
 + |  
 15 +| Parsing/validação | `System.Text.Json` (`JsonDocument`) co
+m validação escrita à mão | Permite citar o campo exato no erro + (RN-012) e lê número direto como `decimal` | Desserialização a
+utomática (mensagens genéricas); biblioteca de validação (depen
+dência a mais) |  
 16 +| Aritmética monetária | `decimal`, `Math.Round(v, 2, MidpointR
         +ounding.AwayFromZero)` | Exato em base 10  
 + | `double` (erro de + ponto flutuante em dinheiro); centavos inteiros (conversão sem + ganho havendo `decimal`) |  
 17 +| Linha de comando | Leitura manual dos argumentos  
 + | É um único comando com dois parâmet
+ros | `System.CommandLi
         +ne`: dependência desproporcional  
 + |  
 18
19 O código de produção não usa pacote externo; só o projeto de te
stes.
20
21 ### Comandos
22
23 -| Ação | Comando |  
 24 -|---|---|  
 25 -| Compilar | `dotnet build` |  
 26 -| Rodar | `dotnet run --project src/Reembolso.Cli -- calcular -
         --input exemplos/despesas-exemplo.json --output resultado.json`
-|  
 27 -| Testar | `dotnet test` |  
 28 -| Testar uma regra | `dotnet test --filter "FullyQualifiedName~
         -RN010"` |  
 29 -| Formatar (verificação) | `dotnet format --verify-no-changes`
-|  
 23 +| Ação | Comando  
 +  
 + |  
 24 +| ---------------------- | ------------------------------------
+---------------------------------------------------------------
+---------------- |  
 25 +| Compilar | `dotnet build`  
 +  
 + |  
 26 +| Rodar | `dotnet run --project src/Reembolso.
         +Cli -- calcular --input exemplos/despesas-exemplo.json --output
         + resultado.json` |  
 … +170 lines (ctrl+o to expand)

● O realinhamento de tabelas também tocou nas tabelas antigas do plan.md (o
prettier faria o mesmo quando você salvasse). Segue o tasks.md, sem o
alinhador, para o diff ficar enxuto.

● Bash(python - <<'EOF'
p='specs/001-motor-reembolso/tasks.md'…) ⎿  Updated specs\001-motor-reembolso\tasks.md +42 -22
1 # Tasks — Motor de Cálculo de Reembolso
2
3 -**Versão:** 1.0 · **Baseado na spec:** 1.1 e no plano 1.0  
 3 +**Versão:** 1.1 · **Baseado na spec:** 1.2 e no plano 1.1  
 4
5 > Cada task vira **um commit**, com o código e os testes dela.
Uma task só está concluída quando
6 > os testes do **Aceite** passam e a suíte inteira continua pas
sando.
7
8 +**Justificativas:** toda task que decide um `motivo` obtém o te
+xto de `ModelosJustificativa`  
 9 +(T-002, spec 4.3); nenhuma task escreve frase própria.  
 10 +  
 11 **Formato do commit:** `feat(T-003): <descrição>` · `test(T-018
          ): <descrição>` ·
12 `docs(T-019): <descrição>`. Marcação e hash neste arquivo: `doc
          s(tasks): conclui T-003`.
13
...
63 - **Commit:**
64
65 - [ ] **T-002** — Define tipos, `enum`s de status e motivo, `Po
          litica.V3`, contrato das regras
63 - eliminatórias e formatação de dinheiro das justificativas  
 64 - - **Atende:** spec 4.1 e 4.2; RN-003 a RN-011 (contratos); pl
-ano seções 3 e 4  
 66 + eliminatórias e `ModelosJustificativa` (modelos da spec 4.3,
+com formatação de dinheiro e datas)  
 67 + - **Atende:** spec 4.1, 4.2 e 4.3; RN-003 a RN-011 (contratos
+); plano seções 3 e 4 e DT-007  
 68 - **Depende de:** T-001
69 - **Aceite:** `Politica_V3_TemOsValoresDaPolitica`; `Formato_
          Dinheiro_IndependeDaCultura`
70 + (`R$ 1.250,00`, `-R$ 45,00`); `Formato_Data_ddMMaaaa`;  
 71 + `Justificativa_ModeloPorMotivo_TextoExatoDaSpec` (todos os
+modelos e variações da seção 4.3)  
 72 - **Commit:**
73
74 ## Fase 2 — Regras de negócio
75
76 - [ ] **T-003** — Arredonda valores e padroniza categorias
72 - - **Atende:** RN-001, RN-002, AMB-014, AMB-016  
 77 + - **Atende:** RN-001, RN-002, AMB-014, AMB-016, AMB-020; plan
+o 4.1 e DT-006  
 78 - **Depende de:** T-002 · **paralela**
79 - **Aceite:** `RN001_Arredonda_MetadeParaCima` (33,333 → 33,3
3; 33,335 → 33,34);
75 - `RN002_Categoria_IgnoraCaixaAcentoEspaco`  
 80 + `RN002_Categoria_IgnoraCaixaAcentoEspaco`; `RN002_Separador
         +es_ViramUnderscore` (um caso por  
 81 + exemplo da RN-002); `RN002_SemSeparador_NaoEDaPolitica`; `R
         +N002_SoSimbolos_FicaVazia`;  
 82 + `RN002_ChaveDoFornecedor_PadronizaSemAlterarOTexto`  
 83 - **Commit:**
84
… +96 lines (ctrl+o to expand)

● Por último, a entrada D-002 no DECISIONS.md, acima da D-001 (ordem cronológica
inversa).

● Update(specs\001-motor-reembolso\DECISIONS.md)
⎿  Added 42 lines
10
11 ---
12
13 +## D-002 — Sete lacunas encontradas na revisão contra o exemplo + (spec 1.1 → 1.2) · `2026-12-17`  
 14 +  
 15 +**Gatilho:** antes de implementar, pedi ao Claude para cruzar o + `despesas-exemplo.json`, a política  
 16 +do RH e as AMBs. Ele apontou sete cenários que a spec 1.1 deixa
+va para o código decidir (G1 a G7).  
 17 +Aceitei as sete, com os ajustes abaixo. No mesmo passo revisei
+as 19 AMBs que estavam _A revisar_:  
 18 +todas confirmadas sem mudança de conteúdo e agora marcadas _Dec
+idida_.  
 19 +  
 20 +**O que mudou na spec:**  
 21 +  
 22 +| Regra | De | Para |  
 23 +|---|---|---|  
 24 +| RN-002 (AMB-020, **nova**) | Ignorava caixa, acento e espaços + nas pontas; `transporte urbano` era categoria fora da política + | Espaços e caracteres que não são letra nem dígito, no meio d
+o texto, viram `_`; `transporteurbano` continua fora da polític
+a. O padrão exato fica no `plan.md` (4.1) |  
 25 +| RN-004, RN-011 (AMB-021, **nova**) | Hospedagem com check-in
+no período e diárias além de `fim` não estava registrada | Vale + a data do check-in: paga as diárias inteiras. Registrada como
+caso de borda e pergunta ao RH |  
 26 +| RN-008 (AMB-022, **nova**) | "Número imediatamente antes de d
+iaria(s) ou noite(s)" | Número inteiro, espaços opcionais, pala
+vra inteira `diária`, `noite` ou `pernoite`; decimal, número co
+lado em letra e palavra maior não valem. Tabela de 15 exemplos
+|  
 27 +| RN-006 (AMB-011) | Fornecedor comparado só sem caixa e espaço
+s nas pontas; categoria sem padronizar | Categoria e fornecedor + comparados já padronizados (RN-002) |  
 28 +| RN-011, seção 4.2 | `limite_aplicado` da hospedagem não defin
+ido | R$ 250,00 × diárias (`d-010` → 500,00) |  
 29 +| Seção 9 | Só `status`, `motivo` e valores | Duas colunas nova
+s: `em_viagem` e `limite_aplicado` (`d-010`, `d-011` e `d-013`
+em viagem) |  
 30 +| Seção 4.3 (**nova**) | `justificativa` livre, com um exemplo
+| Um modelo de texto exato por `motivo`; a justificativa do `d-
         +002` passou a citar a categoria |  
 31 +  
 32 +Também mudaram a seção 7 (nove casos de borda novos), a seção 1
+0 (duas perguntas ao RH) e os  
 33 +critérios da seção 9 (justificativa idêntica ao modelo). Os trê
+s casos de borda que não vieram  
 34 +das G1 a G7 (`R$ 0,004`, `categoria: ""` e três cópias) decorre
+m de regras já decididas e só  
 35 +estavam sem registro.  
 36 +  
 37 +**Por quê:** com a spec 1.1, duas execuções corretas poderiam d
+ivergir: uma recusaria  
 38 +`Transporte-Urbano`, outra aceitaria; `2diarias` ou `3 pernoite
         +s` dependeriam de como cada um  
 39 +escrevesse a leitura; e o teste que compara o texto da justific
+ativa (plano, DT-004) não tinha  
 40 +texto de referência. Cada uma dessas decisões estava só no chat
+, o que a regra 2 do desafio proíbe.  
 41 +  
 42 +**O que isso invalidou:** nenhum código nem teste (ainda não ex
+istem). No `plan.md` entram a seção  
 43 +4.1 (padrões de texto), o componente `ModelosJustificativa` e a
+s decisões DT-006 e DT-007. Os  
 44 +totais da seção 9 não mudam (R$ 815,43).  
 45 +  
 46 +**Tasks afetadas:** T-002 (modelos de justificativa e formataçã
+o de data), T-003 (separadores),  
 47 +T-007 (check-in), T-010 (chave padronizada), T-011 (pernoite, e
+spaços, palavra inteira), T-014  
 48 +(`limite_aplicado`), T-017 (novas colunas) e T-018 (casos de bo
+rda novos); tabela de cobertura  
 49 +atualizada. Nenhuma task nova.  
 50 +  
 51 +**Custo:** 4 arquivos (`spec.md`, `plan.md`, `tasks.md`, `DECIS
         +IONS.md`).  
 52 +  
 53 +---  
 54 +  
 55 ## D-001 — Três buracos encontrados no planejamento (spec 1.0 →
1.1) · `2026-12-16`
56
57 **Gatilho:** ao escrever o `plan.md`, o Claude apontou três sit
uações que a spec 1.0 não decidia

Ran 1 shell command (ctrl+o to expand)

● Corrijo uma contagem na D-002 (são oito casos de borda novos, não nove) e faço
uma última conferência.

● Update(specs\001-motor-reembolso\DECISIONS.md)
⎿  Added 1 line, removed 1 line
29 | Seção 9 | Só `status`, `motivo` e valores | Duas colunas nova
s: `em_viagem` e `limite_aplicado` (`d-010`, `d-011` e `d-013`
em viagem) |
30 | Seção 4.3 (**nova**) | `justificativa` livre, com um exemplo
| Um modelo de texto exato por `motivo`; a justificativa do `d-
          002` passou a citar a categoria |
31
32 -Também mudaram a seção 7 (nove casos de borda novos), a seção 1
-0 (duas perguntas ao RH) e os  
 32 +Também mudaram a seção 7 (oito casos de borda novos), a seção 1
+0 (duas perguntas ao RH) e os  
 33 critérios da seção 9 (justificativa idêntica ao modelo). Os trê
s casos de borda que não vieram
34 das G1 a G7 (`R$ 0,004`, `categoria: ""` e três cópias) decorre
m de regras já decididas e só
35 estavam sem registro.

Ran 1 shell command (ctrl+o to expand)

● A spec subiu para a versão 1.2 com as sete decisões aplicadas, e o D-002 está
registrado no DECISIONS.md. Não fiz commit nem rodei teste, porque ainda não
há código. Conferi a seção 9 à mão: os totais continuam em R$ 815,43.
Interpretei "AMB-02 à 022" como AMB-020 a AMB-022.

O que mudou em cada decisão

┌─────┬────────────────────────────────────────────────────────────────────┐
│ # │ Onde ficou │
├─────┼────────────────────────────────────────────────────────────────────┤
│ G1 │ AMB-020 e RN-002. Espaço ou caractere especial no meio do texto │
│ │ vira \_. O regex está no plan.md, seção 4.1. │
├─────┼────────────────────────────────────────────────────────────────────┤
│ │ AMB-021 e RN-004/RN-011. Vale a data do check-in e a hospedagem é │
│ G2 │ paga inteira. Entrou como caso de borda na seção 7 e como pergunta │
│ │ ao RH na seção 10. │
├─────┼────────────────────────────────────────────────────────────────────┤
│ G3 │ RN-011 e seção 4.2. limite_aplicado da hospedagem é 250 × diárias │
│ │ (d-010 fica com 500,00). │
├─────┼────────────────────────────────────────────────────────────────────┤
│ │ Seção 9 ganhou em_viagem e limite_aplicado. d-010, d-011 e d-013 │
│ G4 │ estão em viagem, e d-013 é recusada mas mantém em_viagem │
│ │ verdadeiro. │
├─────┼────────────────────────────────────────────────────────────────────┤
│ G5 │ Seção 4.3 nova, com um modelo de texto exato por motivo. O exemplo │
│ │ do d-002 agora cita a categoria. │
├─────┼────────────────────────────────────────────────────────────────────┤
│ G6 │ RN-006 e AMB-011. Categoria e fornecedor são comparados já │
│ │ padronizados, sem alterar o texto de saída. │
├─────┼────────────────────────────────────────────────────────────────────┤
│ │ AMB-022 e RN-008. A tabela de exemplos tem 15 linhas e inclui │
│ G7 │ pernoite, 2diarias, 1,5 diarias, 2 diariamente e Apto2 noites. O │
│ │ regex está no plan.md. │
└─────┴────────────────────────────────────────────────────────────────────┘

As 19 AMBs que estavam como A revisar agora estão como Decidida. Seu único
outro ajuste no arquivo foi de formatação.

Arquivos tocados

- spec.md: versão 1.2.
- plan.md: seção 4.1 (padrões de texto), componente ModelosJustificativa e as
  decisões técnicas DT-006 e DT-007.
- tasks.md: só os critérios de aceite de T-002, T-003, T-007, T-010, T-011,
  T-014, T-017 e T-018, mais a tabela de cobertura. Não criei tasks novas.
- DECISIONS.md: entrada D-002.

O que fui além do que você pediu

- Atualizei plan.md e tasks.md além da spec, porque ficariam apontando para a
  spec 1.1.
- Adicionei três casos de borda do meu levantamento anterior, que você não
  citou nas G1 a G7: R$ 0,004, categoria: "" e três cópias da mesma despesa.
  Já eram consequência das regras decididas. Se não quiser, remova da seção 7
  e do aceite de T-018.
- Na RN-002, caracteres especiais nas pontas também são descartados, não só os
  do meio. Você só falou dos internos.
- Escolhi o formato de valor negativo na justificativa como -R$ 45,00.
- Rodei um script de alinhamento nas tabelas, porque não há prettier no
  ambiente. Ele realinhou também tabelas antigas do plan.md, e o prettier
  faria o mesmo quando você salvasse.

Por onde começar a revisão

A seção 4.3 da spec fixa os textos que os testes vão comparar. Se algum modelo
não estiver como você quer, ajuste antes de a T-002 virar código.

Se estiver tudo certo, o commit é docs(spec): ..., com plan e tasks em commits
separados, segundo a convenção do projeto. Quer que eu faça os três?
