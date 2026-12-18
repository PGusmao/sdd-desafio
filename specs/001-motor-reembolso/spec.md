# Spec — Motor de Cálculo de Reembolso

**Versão:** 1.5 · **Status:** rascunho · **Última alteração:** 2026-12-17

---

## 1. Problema

Atualmente o time financeiro valida manualmente em planilhas cada solicitação de reembolso.
O processo é feito item a item, analisando se os itens estão de acordo com a política de reembolso.
O processo demanda bastante tempo e está sujeito a falha humana, acarretando possíveis erros na aprovação ou rejeição.

## 2. Objetivo

A solicitação de reembolso passa a ser validada automaticamente: dadas as despesas de um
colaborador num período, o sistema decide quanto é reembolsável em cada item e justifica
cada decisão. A mesma entrada produz sempre a mesma saída.

## 3. Fora de escopo

O sistema:

- Não efetua pagamento nem se integra a folha, banco ou contabilidade.
- Não tem fluxo de aprovação humana, contestação ou revisão manual: todo item sai decidido.
- Não valida a nota fiscal em si (autenticidade, valor, emitente); confia no indicador informado.
- Não guarda histórico: não detecta duplicata entre execuções ou entre períodos diferentes.
- Não processa mais de um colaborador por solicitação.
- Não converte moedas; todos os valores são em reais.
- Não abate estornos do total a pagar (ver AMB-015).
- Não diferencia limites por cargo, centro de custo ou cidade.
- Não considera calendário de fins de semana e feriados.

## 4. Entrada e saída

A solicitação é um arquivo no formato de `exemplos/despesas-exemplo.json`; o resultado é um
arquivo JSON. O sistema é acionado por linha de comando:

```
<comando> calcular --input despesas.json --output resultado.json
```

### 4.1 Entrada

| Campo                        | Tipo              | Significado                                                     | Obrigatório |
| ---------------------------- | ----------------- | --------------------------------------------------------------- | ----------- |
| `colaborador.id`             | texto             | Identificador do colaborador                                    | sim         |
| `colaborador.nome`           | texto             | Nome do colaborador                                             | sim         |
| `colaborador.centro_custo`   | texto             | Centro de custo (informativo)                                   | sim         |
| `periodo.competencia`        | texto `AAAA-MM`   | Rótulo da competência (informativo)                             | sim         |
| `periodo.inicio`             | data `AAAA-MM-DD` | Primeiro dia aceito                                             | sim         |
| `periodo.fim`                | data `AAAA-MM-DD` | Último dia aceito                                               | sim         |
| `despesas`                   | lista             | Despesas lançadas; pode ser vazia                               | sim         |
| `despesas[].id`              | texto             | Identificador, único na solicitação                             | sim         |
| `despesas[].data`            | data `AAAA-MM-DD` | Data da despesa; na hospedagem, o check-in                      | sim         |
| `despesas[].categoria`       | texto             | Categoria declarada                                             | sim         |
| `despesas[].descricao`       | texto             | Descrição livre; na hospedagem, informa a quantidade de diárias | sim         |
| `despesas[].fornecedor`      | texto             | Fornecedor                                                      | sim         |
| `despesas[].valor`           | número            | Valor em reais                                                  | sim         |
| `despesas[].tem_nota_fiscal` | verdadeiro/falso  | Há nota fiscal                                                  | sim         |

Campos não listados são ignorados.

### 4.2 Saída

| Campo                             | Tipo             | Significado                                                                                                                      |
| --------------------------------- | ---------------- | -------------------------------------------------------------------------------------------------------------------------------- |
| `colaborador`, `periodo`          | objeto           | Copiados da entrada                                                                                                              |
| `resumo.total_solicitado`         | número           | Soma dos valores (arredondados) dos itens não `ignorado`                                                                         |
| `resumo.total_reembolsavel`       | número           | Soma de `valor_reembolsavel`                                                                                                     |
| `resumo.total_nao_reembolsavel`   | número           | `total_solicitado` − `total_reembolsavel`                                                                                        |
| `itens`                           | lista            | Um resultado por despesa, na ordem da entrada                                                                                    |
| `itens[].id`, `data`, `categoria` | texto            | Identificam a despesa; `categoria` já padronizada (RN-002)                                                                       |
| `itens[].valor_solicitado`        | número           | Valor arredondado (RN-001)                                                                                                       |
| `itens[].valor_reembolsavel`      | número           | Quanto será reembolsado                                                                                                          |
| `itens[].status`                  | texto            | `aprovado`, `parcial`, `recusado` ou `ignorado`                                                                                  |
| `itens[].motivo`                  | texto            | Código do motivo (tabela abaixo)                                                                                                 |
| `itens[].justificativa`           | texto            | Frase montada pelo modelo do `motivo` (seção 4.3)                                                                                |
| `itens[].em_viagem`               | verdadeiro/falso | A data do item é dia de viagem (RN-009), seja qual for o `status`                                                                |
| `itens[].limite_aplicado`         | número ou nulo   | Limite usado: o do dia (alimentação, transporte) ou R$ 250,00 × diárias (hospedagem); nulo se o item não chegou à fase de limite |

Valores monetários têm no máximo duas casas decimais.

| `motivo`                     | `status`   | Quando                                                         |
| ---------------------------- | ---------- | -------------------------------------------------------------- |
| `DENTRO_DO_LIMITE`           | `aprovado` | Pago integralmente                                             |
| `LIMITE_EXCEDIDO`            | `parcial`  | Pago só o que cabia no limite                                  |
| `LIMITE_ESGOTADO`            | `recusado` | O limite do dia já foi consumido por itens anteriores          |
| `SEM_NOTA_FISCAL`            | `recusado` | Exigia nota e não tem                                          |
| `DUPLICATA`                  | `recusado` | Cópia de outra despesa; a justificativa cita o `id` da mantida |
| `CATEGORIA_NAO_REEMBOLSAVEL` | `recusado` | Categoria fora da política                                     |
| `FORA_DO_PERIODO`            | `recusado` | Data fora do período                                           |
| `VALOR_NAO_POSITIVO`         | `ignorado` | Valor zero ou negativo                                         |
| `DIARIAS_INVALIDAS`          | `recusado` | Hospedagem cuja descrição só traz diárias inválidas (RN-008)   |

Exemplo (despesas `d-001` e `d-002` do arquivo de exemplo, apenas):

```json
{
  "colaborador": {
    "id": "c-0417",
    "nome": "Marina Volpi",
    "centro_custo": "CC-ENG-PLATAFORMA"
  },
  "periodo": {
    "competencia": "2026-07",
    "inicio": "2026-07-01",
    "fim": "2026-07-31"
  },
  "resumo": {
    "total_solicitado": 110.5,
    "total_reembolsavel": 60.0,
    "total_nao_reembolsavel": 50.5
  },
  "itens": [
    {
      "id": "d-001",
      "data": "2026-07-03",
      "categoria": "alimentacao",
      "valor_solicitado": 72.5,
      "valor_reembolsavel": 60.0,
      "status": "parcial",
      "motivo": "LIMITE_EXCEDIDO",
      "justificativa": "Limite diário de alimentação é R$ 60,00; excedente de R$ 12,50 cortado.",
      "em_viagem": false,
      "limite_aplicado": 60.0
    },
    {
      "id": "d-002",
      "data": "2026-07-03",
      "categoria": "alimentacao",
      "valor_solicitado": 38.0,
      "valor_reembolsavel": 0.0,
      "status": "recusado",
      "motivo": "LIMITE_ESGOTADO",
      "justificativa": "Limite diário de alimentação é R$ 60,00 e já foi consumido por d-001.",
      "em_viagem": false,
      "limite_aplicado": 60.0
    }
  ]
}
```

### 4.3 Modelos de justificativa

A `justificativa` é sempre o modelo do `motivo` abaixo, com os campos entre chaves preenchidos e
mais nenhum texto. O texto é exato: dois itens com o mesmo `motivo` e os mesmos números têm a
mesma justificativa.

| Campo                         | Como é escrito                                                                                                       |
| ----------------------------- | -------------------------------------------------------------------------------------------------------------------- |
| `{valor}`, `{limite}`         | Dinheiro: `R$ 1.250,00` (ponto nos milhares, vírgula nos centavos, sempre duas casas); negativo: `-R$ 45,00`         |
| `{excedente}`                 | Dinheiro: `valor_solicitado` − `valor_reembolsavel`                                                                  |
| `{restante}`                  | Dinheiro: limite do dia menos o que os itens anteriores já consumiram                                                |
| `{rotulo}`                    | `alimentação` ou `transporte urbano`                                                                                 |
| `{limite_txt}`                | `{limite}`; em viagem, `{limite} (ampliado em 50% por viagem)`                                                       |
| `{diarias}`                   | `1 diária` ou `N diárias` (RN-008)                                                                                   |
| `{ids}`                       | `id` dos itens que consumiram o limite do dia, na ordem da entrada: `d-001`, `d-001 e d-002`, `d-001, d-002 e d-003` |
| `{id_mantida}`                | `id` da despesa mantida entre as duplicatas (RN-006)                                                                 |
| `{categoria}`                 | Categoria já padronizada do item (RN-002)                                                                            |
| `{data}`, `{inicio}`, `{fim}` | Data no formato `dd/mm/aaaa`                                                                                         |

| `motivo`                     | Categoria                                                                             | Modelo                                                                                                        |
| ---------------------------- | ------------------------------------------------------------------------------------- | ------------------------------------------------------------------------------------------------------------- |
| `DENTRO_DO_LIMITE`           | alimentação, transporte                                                               | `Limite diário de {rotulo} é {limite_txt}; valor dentro do limite.`                                           |
| `DENTRO_DO_LIMITE`           | hospedagem                                                                            | `Limite de hospedagem é {limite} ({diarias} × R$ 250,00); valor dentro do limite.`                            |
| `LIMITE_EXCEDIDO`            | alimentação, transporte                                                               | `Limite diário de {rotulo} é {limite_txt}; excedente de {excedente} cortado.`                                 |
| `LIMITE_EXCEDIDO`            | alimentação, transporte, quando itens anteriores do dia já consumiram parte do limite | `Limite diário de {rotulo} é {limite_txt}; restavam {restante} após {ids}; excedente de {excedente} cortado.` |
| `LIMITE_EXCEDIDO`            | hospedagem                                                                            | `Limite de hospedagem é {limite} ({diarias} × R$ 250,00); excedente de {excedente} cortado.`                  |
| `LIMITE_ESGOTADO`            | alimentação, transporte                                                               | `Limite diário de {rotulo} é {limite_txt} e já foi consumido por {ids}.`                                      |
| `SEM_NOTA_FISCAL`            | todas                                                                                 | `Despesa de {valor} excede R$ 100,00 e exige nota fiscal, que não foi informada.`                             |
| `DIARIAS_INVALIDAS`          | hospedagem                                                                            | `Quantidade de diárias inválida na descrição; hospedagem recusada.`                                           |
| `DUPLICATA`                  | todas                                                                                 | `Duplicata de {id_mantida}: mesma data, categoria, fornecedor e valor.`                                       |
| `CATEGORIA_NAO_REEMBOLSAVEL` | todas                                                                                 | `Categoria '{categoria}' não é coberta pela política de reembolso.`                                           |
| `FORA_DO_PERIODO`            | todas                                                                                 | `Data {data} fora do período de {inicio} a {fim}.`                                                            |
| `VALOR_NAO_POSITIVO`         | todas                                                                                 | `Valor de {valor} não é positivo; despesa ignorada.`                                                          |

Exemplos: `Limite diário de alimentação é R$ 90,00 (ampliado em 50% por viagem); valor dentro do limite.` ·
`Limite diário de alimentação é R$ 60,00; restavam R$ 20,00 após d-020; excedente de R$ 10,00 cortado.` ·
`Limite de hospedagem é R$ 500,00 (2 diárias × R$ 250,00); valor dentro do limite.`

## 5. Regras de negócio

### RN-001 — Arredondamento

**Regra:** todo valor é arredondado para centavos antes de qualquer outra regra. Quando o valor
está exatamente no meio de dois centavos, arredonda-se para o de maior módulo (afastando-se de
zero); isso vale também para valores negativos.
**Origem:** não previsto na política (AMB-016)
**Aceite:** `33.333` vira R$ 33,33; `33.335` vira R$ 33,34; `0.005` vira R$ 0,01 (a regra "metade
para o centavo par" daria R$ 0,00); `-45.005` vira R$ −45,01.

### RN-002 — Padronização de categoria

**Regra:** a categoria é padronizada: sem acentos e em minúsculas; qualquer sequência de espaços
ou de caracteres que não sejam letra nem dígito (hífen, barra, ponto, `_`, etc.) no meio do texto
vira um único `_`; as sequências nas pontas são descartadas. A categoria padronizada é a usada em
todas as regras e na saída. Categoria sem nenhuma letra ou dígito fica vazia e está fora da
política. As categorias da política são `alimentacao`, `transporte_urbano` e `hospedagem`.
A mesma padronização é usada para comparar fornecedores (RN-006).
**Origem:** política do RH, itens 1–3 e 9 (AMB-014, AMB-020)
**Aceite:** `ALIMENTACAO` e `Alimentação` viram `alimentacao`; `Transporte Urbano`,
`transporte-urbano`, ` transporte / urbano ` e `TRANSPORTE__URBANO` viram `transporte_urbano`;
`transporteurbano` não é categoria da política; `Café & Bar` vira `cafe_bar`.

### RN-003 — Valor não positivo

**Regra:** despesa com valor zero ou negativo é `ignorado`, paga R$ 0,00, não altera totais nem
o reembolso de outros itens.
**Origem:** não previsto na política (AMB-015)
**Aceite:** `d-009` (R$ −45,00) sai `ignorado` e os totais são iguais aos de uma entrada sem ela.

### RN-004 — Período de competência

**Regra:** só é reembolsável a despesa com `inicio` ≤ `data` ≤ `fim`. Na hospedagem, `data` é o
check-in: com check-in dentro do período, todas as diárias são avaliadas, inclusive as que passam
de `fim`; com check-in antes de `inicio`, a despesa inteira é recusada.
**Origem:** política do RH, item 7 (AMB-013, AMB-021)
**Aceite:** `d-008` (15/04) é recusada; `d-014` (31/07) é aceita no período; hospedagem com
check-in em 30/07 e 5 diárias, num período que termina em 31/07, é avaliada por inteiro.

### RN-005 — Categoria fora da política

**Regra:** categoria diferente das três da política é recusada integralmente.
**Origem:** política do RH, item 9
**Aceite:** `d-005` (`coworking`, R$ 89,00) paga R$ 0,00.

### RN-006 — Duplicatas

**Regra:** são duplicatas as despesas com mesma data, mesma categoria padronizada e mesmo
fornecedor, ambos padronizados como na RN-002 (a comparação não altera o texto do fornecedor), e
mesmo valor arredondado. Mantém-se uma: a primeira na ordem da entrada que tenha nota fiscal ou,
se nenhuma tiver, a primeira. As demais são recusadas. A descrição não é comparada para decidir
se são cópias.

Na hospedagem, a escolha da mantida olha antes a quantidade de diárias (RN-008): mantém-se a
primeira cópia com quantidade válida e nota fiscal; se nenhuma tiver nota, a primeira com
quantidade válida; se nenhuma cópia tiver quantidade válida, vale a regra do parágrafo anterior.
A mantida é avaliada como tendo nota fiscal se qualquer cópia do grupo a tiver: a nota de uma
cópia recusada passa para a mantida, que conserva as diárias, o valor e o limite próprios.
**Origem:** política do RH, item 8 (AMB-011, AMB-012, AMB-024)
**Aceite:** `d-006` é paga (R$ 54,90); `d-007` é recusada citando `d-006`; duas despesas iguais,
uma com `ALIMENTACAO` e outra com `alimentacao`, ou com fornecedor `Bistro Central` e
`bistro-central`, também são duplicatas. Duas hospedagens iguais em data, fornecedor e valor,
a primeira com nota e `0 diarias`, a segunda sem nota e `2 pernoites`: a segunda é mantida e
avaliada com nota, e a primeira é recusada como duplicata citando a segunda.

### RN-007 — Nota fiscal

**Regra:** despesa com valor **maior que** R$ 100,00 e sem nota fiscal é recusada integralmente.
O valor considerado é o da despesa individual, não a soma do dia. Os 50% de viagem não alteram
este piso. Numa hospedagem duplicada vale a nota de qualquer cópia (RN-006).
**Origem:** política do RH, item 5 (AMB-004, AMB-005)
**Aceite:** sem nota, R$ 100,00 (`d-003`) segue para o limite; R$ 100,01 (`d-004`) paga R$ 0,00.

### RN-008 — Quantidade de diárias

**Regra:** numa despesa de hospedagem, a quantidade de diárias é lida da descrição. Uma
_ocorrência_ é um número inteiro, em algarismos, seguido de uma destas palavras inteiras: `diária`,
`noite` ou `pernoite`, no singular ou no plural, ou `diariamente` (ignorando maiúsculas e
acentos). Os espaços entre o número e a palavra são opcionais. O número não pode fazer parte de
uma palavra nem de um número decimal, e a palavra não pode continuar em outra letra. O número pode
vir com sinal de menos colado a ele (`-2`), desde que o sinal não esteja colado à palavra anterior:
`Hotel -2 diarias` é negativo; `Hotel-2 diarias` e `Hotel - 2 diarias` não.

Sem nenhuma ocorrência na descrição, a quantidade é 1. Havendo ocorrências, cada uma só vale se
for de 1 até a quantidade de dias do período (de `inicio` a `fim`, inclusive): zero, negativo e
acima disso (inclusive número grande demais para ser lido) são descartados, e vale a maior das que
sobram. Havendo ocorrências e nenhuma valendo, a quantidade é inválida: a hospedagem é recusada
(`DIARIAS_INVALIDAS`, seção 8), não comprova viagem (RN-009) e não chega ao limite (RN-011).
**Origem:** política do RH, item 3 (AMB-010, AMB-019, AMB-022, AMB-023)
**Aceite:**

| Descrição                         |  Diárias | Por quê                                                   |
| --------------------------------- | -------: | --------------------------------------------------------- |
| `Hotel Rio - 2 diarias`           |        2 | caso base; o hífen solto é separador                      |
| `Hotel Copa, 2 Diárias`           |        2 | maiúsculas e acento                                       |
| `2diarias`                        |        2 | espaço opcional                                           |
| `4   PERNOITES`                   |        4 | "pernoites" e vários espaços                              |
| `1 pernoite`                      |        1 | singular                                                  |
| `Airbnb 3 noites`                 |        3 | "noites" é lida                                           |
| `2 diariamente`                   |        2 | "diariamente" é uma das palavras                          |
| `2 pernoites e 3 diarias`         |        3 | várias ocorrências: vale a maior                          |
| `2 noites e 3 diarias`            |        3 | idem                                                      |
| `5 noites (2 diarias)`            |        5 | idem; a divergência não é sinalizada                      |
| `Hotel 2-3 diarias`               |        3 | só o `3` é seguido da palavra; o hífen colado é separador |
| `Hotel-2 diarias`                 |        2 | hífen colado à palavra anterior é separador, não sinal    |
| `02 diarias`                      |        2 | zero à esquerda não muda o número                         |
| `31 diarias` (período de 31 dias) |       31 | igual aos dias do período                                 |
| `Hotel`, `Hotel centro`           |        1 | sem ocorrência                                            |
| `Apto2 diarias`                   |        1 | o `2` está colado em letra; não é ocorrência              |
| `Duas diarias`                    |        1 | número por extenso; não é ocorrência                      |
| `1,5 diarias`                     |        1 | número decimal; não é ocorrência                          |
| `2 diariasx`                      |        1 | a palavra continua em outra letra; não é ocorrência       |
| `0 diarias e 2 pernoites`         |        2 | zero é descartado; vale a outra ocorrência                |
| `Hotel -2 diarias e 3 pernoites`  |        3 | negativo é descartado; vale a outra ocorrência            |
| `99999999 diarias e 2 pernoites`  |        2 | acima dos dias do período é descartado                    |
| `0 diarias`                       | recusada | zero e nenhuma outra ocorrência: não há o que pagar       |
| `Hotel -2 diarias`                | recusada | negativo: sinal colado ao número e não a uma palavra      |
| `99999999 diarias`                | recusada | maior que os dias do período                              |
| `-99999999999999999999 diarias`   | recusada | negativo, mesmo grande demais para ser lido               |
| `0 diarias e 99999999 pernoites`  | recusada | nenhuma das ocorrências vale                              |

### RN-009 — Dias de viagem

**Regra:** uma hospedagem com data D e N diárias torna dias de viagem as datas de D até D+N,
inclusive (check-in ao check-out). Só comprova viagem a hospedagem com valor positivo, data
dentro do período e quantidade de diárias válida (RN-008); a falta de nota fiscal impede o
pagamento, mas não a comprovação. Entre hospedagens duplicadas, só a mantida (RN-006) comprova
viagem, com a quantidade de diárias dela.
**Origem:** política do RH, item 6 (AMB-006, AMB-007, AMB-009, AMB-018, AMB-023)
**Aceite:** `d-010` (14/07, 2 diárias) torna 14, 15 e 16/07 dias de viagem; 17/07 não é.

### RN-010 — Limites de alimentação e transporte

**Regra:** o limite é por data e por categoria, somando todas as despesas daquele dia:
alimentação R$ 60,00 (R$ 90,00 em viagem); transporte urbano R$ 80,00 (R$ 120,00 em viagem).
O limite é consumido na ordem da entrada: paga-se cada item até o que resta; o excedente é
cortado. Itens recusados ou ignorados por outra regra não consomem limite.
**Origem:** política do RH, itens 1, 2, 4 e 6 (AMB-001, AMB-002, AMB-003, AMB-008)
**Aceite:** em 03/07, `d-001` (R$ 72,50) paga R$ 60,00 e `d-002` (R$ 38,00) paga R$ 0,00.

### RN-011 — Limite de hospedagem

**Regra:** cada despesa de hospedagem tem limite de R$ 250,00 × quantidade de diárias (RN-008);
o excedente é cortado. A viagem **não** amplia este limite. Despesas de hospedagem não dividem
limite entre si. O `limite_aplicado` do item é o limite total, R$ 250,00 × diárias.
**Origem:** política do RH, itens 3 e 4 (AMB-003, AMB-008, AMB-010, AMB-021)
**Aceite:** `d-010` (R$ 480,00, 2 diárias) paga R$ 480,00 e tem `limite_aplicado` R$ 500,00;
R$ 600,00 com 2 diárias paga R$ 500,00; check-in em 30/07, 5 diárias e R$ 1.250,00 com nota,
num período que termina em 31/07, paga R$ 1.250,00.

### RN-012 — Solicitação inválida

**Regra:** se faltar campo obrigatório, houver tipo ou data inválidos, `inicio` posterior a
`fim`, `id` de despesa vazio (ou só com espaços) ou repetido, nada é calculado: o sistema informa o problema, termina com
falha e não grava o resultado. Os demais campos de texto podem ser vazios.
**Origem:** não previsto na política
**Aceite:** entrada com uma despesa sem `valor` não gera resultado e a mensagem cita o campo;
despesa com `id: ""` também rejeita; com `fornecedor: ""` é processada.

---

## 6. Ambiguidades identificadas e decisões

**Origem da decisão:** _Decidida_ = escolhida por mim; _A revisar_ = proposta do agente ainda
não confirmada.

### AMB-001 — Unidade do limite diário

**Texto original do RH:** "Alimentação tem limite de R$ 60 por dia."
**O que não está claro:** o limite vale por despesa ou pela soma do dia?
**Decisão:** pela soma das despesas da mesma categoria na mesma data.
**Justificativa:** o texto diz "por dia"; por despesa, fracionar contornaria o limite.
**Regra afetada:** RN-010 · _Decidida_

### AMB-002 — Qual item sofre o corte

**Texto original do RH:** "R$ 60 por dia"
**O que não está claro:** com vários itens no dia, como distribuir o limite (ordem, proporção)?
**Decisão:** consumo na ordem da entrada.
**Justificativa:** o colaborador e o financeiro conseguem refazer a conta linha a linha.
**Regra afetada:** RN-010 · _Decidida_

### AMB-003 — Reembolso parcial

**Texto original do RH:** "Despesas acima do limite são reembolsadas parcialmente."
**O que não está claro:** paga o limite e corta o excedente, ou recusa o item?
**Decisão:** paga até o limite e corta o excedente.
**Justificativa:** é o sentido usual de "parcialmente".
**Regra afetada:** RN-010, RN-011 · _Decidida_

### AMB-004 — Fronteira da nota fiscal

**Texto original do RH:** "Nota fiscal é obrigatória acima de R$ 100."
**O que não está claro:** R$ 100,00 exatos exige nota?
**Decisão:** não; exige somente a partir de R$ 100,01.
**Justificativa:** "acima de" não inclui o próprio valor.
**Regra afetada:** RN-007 · _Decidida_

### AMB-005 — Efeito e unidade da falta de nota

**Texto original do RH:** "Nota fiscal é obrigatória acima de R$ 100."
**O que não está claro:** sem nota recusa o item ou paga até R$ 100? Avalia o item ou o total do dia?
**Decisão:** recusa o item inteiro, avaliado individualmente.
**Justificativa:** "obrigatória" é condição do reembolso, não um teto.
**Regra afetada:** RN-007 · _Decidida_

### AMB-006 — O que é estar em viagem

**Texto original do RH:** "Colaborador em viagem tem limites ampliados em 50%."
**O que não está claro:** a entrada não tem indicação de viagem.
**Decisão:** há viagem nas datas cobertas por uma hospedagem.
**Justificativa:** hospedagem é a evidência verificável de deslocamento presente nos dados.
**Regra afetada:** RN-009 · _Decidida_

### AMB-007 — Quais datas a hospedagem cobre

**Texto original do RH:** "Colaborador em viagem"
**O que não está claro:** o dia do check-out conta?
**Decisão:** conta; do check-in ao check-out, inclusive.
**Justificativa:** no dia da volta o colaborador ainda come e se desloca fora de casa.
**Regra afetada:** RN-009 · _Decidida_

### AMB-008 — Quais limites a viagem amplia

**Texto original do RH:** "limites ampliados em 50%"
**O que não está claro:** inclui o limite de hospedagem?
**Decisão:** só alimentação e transporte urbano.
**Justificativa:** senão a hospedagem ampliaria o próprio limite e R$ 250 nunca valeria.
**Regra afetada:** RN-010, RN-011 · _Decidida_

### AMB-009 — Hospedagem não paga comprova viagem?

**Texto original do RH:** "Colaborador em viagem"
**O que não está claro:** uma hospedagem recusada (ex.: sem nota, `d-013`) ainda indica viagem?
**Decisão:** sim, se tiver valor positivo e data dentro do período.
**Justificativa:** a nota é requisito para pagar a hospedagem, não para o deslocamento ter ocorrido.
**Regra afetada:** RN-009 · _Decidida_

### AMB-010 — Quantidade de diárias

**Texto original do RH:** "Hospedagem tem limite de R$ 250 por diária."
**O que não está claro:** a entrada não informa quantas diárias há num lançamento.
**Decisão:** lê da descrição; sem indicação, 1. O que conta como indicação está em AMB-022;
o que torna a quantidade inválida, em AMB-023.
**Justificativa:** evita cortar quem agrupou diárias e declarou isso.
**Regra afetada:** RN-008, RN-011 · _Decidida_

### AMB-011 — O que é duplicata e como tratar

**Texto original do RH:** "Duplicatas devem ser tratadas."
**O que não está claro:** quais campos definem "igual" e o que fazer com a cópia.
**Decisão:** mesma data, categoria, fornecedor e valor; paga uma e recusa as cópias. Categoria e
fornecedor são comparados já padronizados (RN-002, AMB-020); a descrição não entra.
**Justificativa:** descrição ou grafia redigitada de forma diferente não deve gerar pagamento em dobro.
**Regra afetada:** RN-006 · _Decidida_

### AMB-012 — Qual cópia é mantida

**Texto original do RH:** "Duplicatas devem ser tratadas."
**O que não está claro:** e se só uma das cópias tiver nota fiscal?
**Decisão:** mantém a primeira com nota; sem nenhuma, a primeira. Na hospedagem, a quantidade de
diárias entra na escolha (AMB-024).
**Justificativa:** a ordem de lançamento não deve fazer o colaborador perder uma despesa comprovada.
**Regra afetada:** RN-006 · _Decidida_

### AMB-013 — Período de competência

**Texto original do RH:** "Despesas devem ser lançadas dentro do período de competência."
**O que não está claro:** vale a data da despesa ou a do lançamento? As datas-limite entram?
**Decisão:** vale a data da despesa, entre `inicio` e `fim`, inclusive.
**Justificativa:** a entrada só informa a data da despesa.
**Regra afetada:** RN-004 · _Decidida_

### AMB-014 — Grafia da categoria

**Texto original do RH:** "Categorias fora da política não são reembolsáveis."
**O que não está claro:** `ALIMENTACAO` (`d-014`) é uma categoria diferente?
**Decisão:** não; grafia (caixa, acento, espaços e separadores) é irrelevante; separadores estão
em AMB-020.
**Justificativa:** a despesa é a mesma; a diferença é de digitação.
**Regra afetada:** RN-002 · _Decidida_

### AMB-015 — Estornos e valores não positivos

**Texto original do RH:** a política não menciona estorno.
**O que não está claro:** `d-009` abate do total, abate do dia ou é ignorada?
**Decisão:** ignorada e sinalizada, sem abatimento.
**Justificativa:** a despesa estornada não está identificada, então não se desconta de outra.
**Regra afetada:** RN-003 · _Decidida_

### AMB-016 — Mais de duas casas decimais

**Texto original do RH:** a política não menciona arredondamento.
**O que não está claro:** o que fazer com R$ 33,333 (`d-011`).
**Decisão:** arredondar para centavos antes das regras; o meio centavo sobe em módulo, inclusive
nos negativos (`-45.005` → `-45,01`).
**Justificativa:** é a convenção comercial usual e não recusa despesa legítima.
**Regra afetada:** RN-001 · _Decidida_

### AMB-017 — Fim de semana

**Texto original do RH:** a política não menciona dias úteis.
**O que não está claro:** despesa de sábado (`d-012`) é reembolsável?
**Decisão:** sim, sem distinção de dia da semana.
**Justificativa:** a política não restringe, e há trabalho em plantão.
**Regra afetada:** RN-010 · _Decidida_

### AMB-018 — Cópia de hospedagem comprova viagem?

**Texto original do RH:** "Duplicatas devem ser tratadas." / "Colaborador em viagem"
**O que não está claro:** cópias podem declarar quantidades de diárias diferentes na descrição.
**Decisão:** só a cópia mantida comprova viagem.
**Justificativa:** um lançamento recusado como repetido não pode ampliar limites.
**Regra afetada:** RN-009 · _Decidida_

### AMB-019 — Quantidade absurda de diárias

**Texto original do RH:** "R$ 250 por diária"
**O que não está claro:** até que número a descrição é crível.
**Decisão:** número maior que os dias do período é descartado como ocorrência; se não sobrar outra
que valha, a quantidade é inválida e a hospedagem é recusada (AMB-023). A versão 1.4 e as
anteriores liam esse caso como 1 diária (revisto em D-005).
**Justificativa:** um número assim é erro de digitação e inflaria o limite e os dias de viagem;
pagar 1 diária por um dado que se contradiz supõe o que o colaborador não declarou.
**Regra afetada:** RN-008, RN-011 · _Decidida_

### AMB-020 — Separadores na categoria

**Texto original do RH:** "Categorias fora da política não são reembolsáveis."
**O que não está claro:** `transporte urbano` ou `Transporte-Urbano` são a categoria
`transporte_urbano` ou outra categoria, fora da política?
**Decisão:** o mesmo; espaços e quaisquer caracteres que não sejam letra ou dígito, no meio do
texto, viram `_`. O padrão exato fica no `plan.md`.
**Justificativa:** é o mesmo raciocínio da AMB-014: a diferença é de digitação e recusar a despesa
puniria quem digitou diferente. `transporteurbano` (sem separador) continua sendo outra categoria,
pois não há como saber que são duas palavras.
**Regra afetada:** RN-002, RN-005, RN-006 · _Decidida_

### AMB-021 — Hospedagem que termina depois do período

**Texto original do RH:** "Despesas devem ser lançadas dentro do período de competência."
**O que não está claro:** com check-in no período e diárias que avançam além de `fim` (ex.:
check-in em 30/07, 5 diárias), paga tudo, paga só as diárias de julho ou recusa?
**Decisão:** vale a data do check-in: paga as diárias inteiras, inclusive as que passam de `fim`.
Em contrapartida, check-in antes de `inicio` é recusado por inteiro (RN-004).
**Justificativa:** a entrada tem uma data por despesa e é ela que decide o período (AMB-013);
dividir a despesa entre competências exigiria um dado que a entrada não traz.
**Regra afetada:** RN-004, RN-011 · _Decidida_ · registrada como caso de borda (seção 7) e como
pergunta ao RH (seção 10)

### AMB-022 — O que vale como "N diárias" na descrição

**Texto original do RH:** "Hospedagem tem limite de R$ 250 por diária."
**O que não está claro:** quais escritas da descrição indicam a quantidade: `2diarias` sem espaço?
`3 pernoites`? `3 noites`? `1,5 diarias`? `2 diariamente`?
**Decisão:** número inteiro em algarismos, com espaços opcionais, seguido da palavra inteira
`diária`, `noite` ou `pernoite` (singular ou plural) ou `diariamente`. `noite` voltou a ser lida em
D-005 (a versão 1.4 a tirou). Número decimal, número colado em letras e palavra que continua em
outra letra não são ocorrência, e a descrição sem ocorrência vale 1 diária. Havendo mais de uma
ocorrência, valem as que estão entre 1 e os dias do período, e vale a maior delas.
**Justificativa:** a descrição é texto livre; aceitar as escritas usuais evita cortar quem
declarou as diárias, e exigir palavras inteiras evita ler quantidade onde não há. Descartar as
ocorrências inválidas antes de escolher faz `0 diarias e 2 pernoites` valer 2, sem deixar o zero
ou um número absurdo esconder a quantidade declarada. A lista de palavras e o critério da maior
são decisão do autor (D-004, D-005).
**Regra afetada:** RN-008, RN-011 · _Decidida_

### AMB-023 — Quantidade de diárias inválida

**Texto original do RH:** "Hospedagem tem limite de R$ 250 por diária."
**O que não está claro:** a descrição pode trazer `0 diarias`, `-2 diarias` ou `99999999 diarias`;
o limite seria R$ 0,00, negativo ou absurdo. A versão 1.3 tratava o zero como 1 diária e lia `-2`
como 2; a 1.4 recusava já na primeira ocorrência zero ou negativa.
**Decisão:** ocorrência com zero, negativo ou número maior que os dias do período não vale e é
descartada. Se a descrição tem ocorrências e nenhuma vale, a quantidade é inválida: a hospedagem é
recusada (`DIARIAS_INVALIDAS`), não comprova viagem e não chega ao limite. Só essa despesa é
recusada; a solicitação segue. Descrição sem nenhuma ocorrência não é inválida: vale 1 (AMB-010).
Negativo é o sinal `-` colado ao número e não a uma palavra anterior (RN-008).
**Justificativa:** não há como pagar por zero diárias, e supor 1 pagaria até R$ 250,00 por uma
descrição que se contradiz. Rejeitar a solicitação inteira (RN-012) puniria as outras despesas
por um erro de descrição. Quando outra ocorrência vale, o dado válido existe e é o que se paga
(D-005).
**Regra afetada:** RN-008, RN-009 · _Decidida_ (inválida recusa a despesa; descartar antes de
escolher a maior; o sinal de menos só conta colado ao número, e `-2` difere de `- 2`, o que também
preserva `Hotel Rio - 2 diarias`)

### AMB-024 — Cópia de hospedagem com diárias inválidas

**Texto original do RH:** "Duplicatas devem ser tratadas."
**O que não está claro:** a mantida é escolhida pela nota (AMB-012), sem olhar a descrição. Se a
que tem nota diz `0 diarias` e a cópia sem nota diz `2 pernoites`, a mantida seria recusada por
`DIARIAS_INVALIDAS`, a cópia por `DUPLICATA`, e nada seria pago nem comprovaria viagem.
**Decisão:** na hospedagem, mantém-se a primeira cópia com diárias válidas, preferindo a que tem
nota; a mantida é avaliada como tendo nota se qualquer cópia a tiver, e conserva as próprias
diárias, valor e limite. Só se aplica a cópias pela RN-006 (mesma data, categoria, fornecedor e
valor); hospedagens que diferem em algum desses campos não se mesclam.
**Justificativa:** os dois lançamentos são a mesma despesa dividida em dois registros: um tem a
nota e o outro tem a quantidade de diárias. Juntá-los dá o registro completo e não faz o
colaborador perder uma despesa comprovada por causa da ordem de lançamento.
**Regra afetada:** RN-006, RN-007, RN-009 · _Decidida_

---

## 7. Casos de borda

| Caso                                      | Entrada                                                               | Comportamento esperado                                         | Regra          |
| ----------------------------------------- | --------------------------------------------------------------------- | -------------------------------------------------------------- | -------------- |
| Nota no limite exato                      | R$ 100,00 sem nota                                                    | Não exige nota; segue para o limite                            | RN-007         |
| Nota 1 centavo acima                      | R$ 100,01 sem nota                                                    | `recusado`, `SEM_NOTA_FISCAL`                                  | RN-007         |
| Arredondamento cruza a fronteira          | R$ 100,004 sem nota                                                   | Vira R$ 100,00; não exige nota                                 | RN-001, RN-007 |
| Valor exatamente no limite                | alimentação R$ 60,00                                                  | `aprovado`                                                     | RN-010         |
| Vários itens no dia                       | R$ 40 + R$ 30 de alimentação                                          | R$ 40 aprovado; R$ 20 `parcial`                                | RN-010         |
| Recusado não consome limite               | item sem nota de R$ 100,01 antes de item de R$ 50 (transporte)        | O de R$ 50 é `aprovado`                                        | RN-007, RN-010 |
| Dia do check-out                          | alimentação R$ 90 em D+N                                              | `aprovado` (em viagem)                                         | RN-009, RN-010 |
| Hospedagem sem nota                       | `d-013` + alimentação no mesmo dia                                    | Hospedagem recusada; alimentação com limite de R$ 90           | RN-007, RN-009 |
| Hospedagem antes do período               | check-in antes de `inicio`, diárias dentro dele                       | Recusada; não comprova viagem                                  | RN-004, RN-009 |
| Primeira cópia sem nota                   | cópia sem nota seguida de cópia com nota                              | A com nota é mantida                                           | RN-006         |
| Hospedagens duplicadas                    | "2 diarias" (mantida) e cópia com "5 pernoites"                       | Viagem cobre só D a D+2                                        | RN-006, RN-009 |
| Diárias acima do período                  | "99999999 diarias", R$ 300,00 com nota                                | `recusado`, `DIARIAS_INVALIDAS`; não comprova viagem           | RN-008, RN-009 |
| Diárias escritas de outro jeito           | "2diarias", "3 pernoites", "1,5 diarias", "2 diariamente", "4 noites" | 2, 3, 1, 2 e 4 diárias, respectivamente                        | RN-008         |
| Descrição sem quantidade de diárias       | "Hotel", R$ 300,00 com nota                                           | 1 diária: `parcial`, R$ 250,00                                 | RN-008, RN-011 |
| Diárias zero ou negativas                 | "0 diarias" e "Hotel -2 diarias", R$ 300,00 com nota                  | `recusado`, `DIARIAS_INVALIDAS`; não comprova viagem           | RN-008, RN-009 |
| Zero ao lado de uma quantidade válida     | "0 diarias e 2 pernoites", R$ 400,00 com nota                         | 2 diárias: `aprovado`, R$ 400,00; comprova viagem              | RN-008, RN-009 |
| Várias quantidades na descrição           | "2 pernoites e 3 diarias", R$ 700,00 com nota                         | 3 diárias (a maior): `aprovado`, `limite_aplicado` R$ 750,00   | RN-008, RN-011 |
| Quantidade absurda ao lado de uma válida  | "99999999 diarias e 2 pernoites", R$ 400,00 com nota                  | 2 diárias: `aprovado`, R$ 400,00                               | RN-008         |
| Cópia com nota e diárias inválidas        | `d-a` com nota e "0 diarias"; `d-b` sem nota e "2 pernoites"; iguais  | `d-b` mantida, com a nota de `d-a`; `d-a` `DUPLICATA` de `d-b` | RN-006, RN-007 |
| Hospedagem sem nota e sem diárias válidas | R$ 300,00 sem nota, "0 diarias"                                       | `recusado`, `SEM_NOTA_FISCAL` (a nota vem antes)               | RN-007, RN-008 |
| Hospedagem termina após o período         | check-in 30/07, "5 diarias", R$ 1.250,00 com nota, período até 31/07  | `aprovado`, R$ 1.250,00, `limite_aplicado` R$ 1.250,00         | RN-004, RN-011 |
| Categoria com separador                   | `Transporte-Urbano` e `transporte urbano`                             | Ambas viram `transporte_urbano`                                | RN-002         |
| Categoria sem separador                   | `transporteurbano`                                                    | `recusado`, `CATEGORIA_NAO_REEMBOLSAVEL`                       | RN-002, RN-005 |
| Categoria vazia                           | `categoria: ""`                                                       | `recusado`, `CATEGORIA_NAO_REEMBOLSAVEL`; solicitação aceita   | RN-005, RN-012 |
| Duplicata com grafia diferente            | `ALIMENTACAO` e `alimentacao`, mesmo dia, fornecedor e valor          | A segunda é `recusado`, `DUPLICATA`                            | RN-002, RN-006 |
| Três cópias                               | três despesas iguais                                                  | Uma paga; as outras duas citam a mesma mantida                 | RN-006         |
| Valor que arredonda para zero             | R$ 0,004                                                              | Vira R$ 0,00; `ignorado`                                       | RN-001, RN-003 |
| Texto vazio                               | `fornecedor: ""`                                                      | Processada normalmente                                         | RN-012         |
| `id` vazio                                | `id: ""`                                                              | Solicitação rejeitada                                          | RN-012         |
| Valor zero                                | R$ 0,00                                                               | `ignorado`                                                     | RN-003         |
| Lista vazia                               | `despesas: []`                                                        | Totais R$ 0,00 e `itens` vazio                                 | RN-012         |
| `id` repetido                             | dois itens com o mesmo `id`                                           | Solicitação rejeitada                                          | RN-012         |

## 8. Ordem de aplicação das regras

Primeiro a solicitação inteira é validada (RN-012) e todos os valores e categorias são
padronizados (RN-001, RN-002). Os dias de viagem são apurados a partir das hospedagens que
comprovam viagem (RN-008, RN-009), já descartadas as cópias (RN-006), independentemente da
posição delas na lista. Para escolher a mantida entre hospedagens duplicadas, a quantidade de
diárias de cada cópia (RN-008) é lida antes.

Depois cada despesa passa, nesta ordem, pelas regras abaixo. A primeira que a recusar ou
ignorar encerra a avaliação e define o `motivo`:

1. Valor não positivo (RN-003)
2. Fora do período (RN-004)
3. Categoria fora da política (RN-005)
4. Duplicata (RN-006)
5. Nota fiscal (RN-007)
6. Quantidade de diárias inválida, só na hospedagem (RN-008)
7. Limite (RN-010 ou RN-011)

## 9. Critérios de aceite

O sistema está pronto quando:

- [ ] Processar `exemplos/despesas-exemplo.json` produz o resultado da tabela abaixo.
- [ ] Todo item da entrada aparece na saída com `status`, `motivo` e `justificativa`.
- [ ] Toda `justificativa` é exatamente o modelo do seu `motivo` (seção 4.3).
- [ ] `total_reembolsavel` é a soma exata dos itens, sem diferença de centavos.
- [ ] Cada caso da seção 7 tem o comportamento descrito.
- [ ] Uma solicitação inválida não gera arquivo de resultado.
- [ ] Executar duas vezes a mesma entrada gera o mesmo resultado.

| `id`  | Solicitado | Reembolsável | `status` | `motivo`                   | `em_viagem` | `limite_aplicado` |
| ----- | ---------: | -----------: | -------- | -------------------------- | ----------- | ----------------: |
| d-001 |      72,50 |        60,00 | parcial  | LIMITE_EXCEDIDO            | não         |             60,00 |
| d-002 |      38,00 |         0,00 | recusado | LIMITE_ESGOTADO            | não         |             60,00 |
| d-003 |     100,00 |        80,00 | parcial  | LIMITE_EXCEDIDO            | não         |             80,00 |
| d-004 |     100,01 |         0,00 | recusado | SEM_NOTA_FISCAL            | não         |              nulo |
| d-005 |      89,00 |         0,00 | recusado | CATEGORIA_NAO_REEMBOLSAVEL | não         |              nulo |
| d-006 |      54,90 |        54,90 | aprovado | DENTRO_DO_LIMITE           | não         |             60,00 |
| d-007 |      54,90 |         0,00 | recusado | DUPLICATA                  | não         |              nulo |
| d-008 |      41,00 |         0,00 | recusado | FORA_DO_PERIODO            | não         |              nulo |
| d-009 |     −45,00 |         0,00 | ignorado | VALOR_NAO_POSITIVO         | não         |              nulo |
| d-010 |     480,00 |       480,00 | aprovado | DENTRO_DO_LIMITE           | sim         |            500,00 |
| d-011 |      33,33 |        33,33 | aprovado | DENTRO_DO_LIMITE           | sim         |             90,00 |
| d-012 |      47,20 |        47,20 | aprovado | DENTRO_DO_LIMITE           | não         |             60,00 |
| d-013 |     690,00 |         0,00 | recusado | SEM_NOTA_FISCAL            | sim         |              nulo |
| d-014 |      61,00 |        60,00 | parcial  | LIMITE_EXCEDIDO            | não         |             60,00 |

`nulo` é o valor nulo (RN-010, RN-011: o item não chegou à fase de limite). `em_viagem` vale
também para item recusado (`d-013`, hospedagem sem nota, ainda comprova viagem).

**Totais:** solicitado R$ 1.861,84 · reembolsável **R$ 815,43** · não reembolsável R$ 1.046,41.

## 10. O que fica em aberto

| Pergunta para o RH                                                               | Decisão provisória                                                                                                        |
| -------------------------------------------------------------------------------- | ------------------------------------------------------------------------------------------------------------------------- |
| Uma viagem sem hospedagem lançada (bate e volta, hotel pago pela empresa) conta? | Não conta (RN-009).                                                                                                       |
| Hospedagem iniciada antes do período com diárias dentro dele?                    | Recusada por inteiro e não comprova viagem (RN-004, RN-009).                                                              |
| Hospedagem com check-in no período e check-out depois de `fim`?                  | Paga as diárias inteiras; vale a data do check-in (RN-004, AMB-021).                                                      |
| Duas hospedagens diferentes para a mesma noite?                                  | Cada uma tem seu próprio limite (RN-011); se forem idênticas em data, fornecedor e valor, a segunda é duplicata (RN-006). |
| Duas refeições reais, iguais em valor e fornecedor, no mesmo dia?                | Tratadas como duplicata (RN-006).                                                                                         |
| Fracionar uma despesa em várias de até R$ 100 para não apresentar nota?          | Não é detectado; o limite diário ainda se aplica a alimentação e transporte (RN-007).                                     |
| Refeição cobrada por hotel (`d-011`) é alimentação ou hospedagem?                | Vale a categoria declarada.                                                                                               |
| Descrição com várias quantidades diferentes (ex.: `5 noites (2 diarias)`)?       | Vale a maior das que forem válidas (RN-008, AMB-022).                                                                     |
| Hospedagem cuja descrição não informa as diárias?                                | Vale 1 diária (RN-008, AMB-010).                                                                                          |
| Cópias da hospedagem, uma com nota e diárias inválidas e outra válida sem nota?  | Mantém-se a válida, que recebe a nota da outra (RN-006, AMB-024).                                                         |
