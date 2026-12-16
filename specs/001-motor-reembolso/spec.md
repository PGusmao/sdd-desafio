# Spec — Motor de Cálculo de Reembolso

**Versão:** 1.1 · **Status:** rascunho · **Última alteração:** 2026-12-16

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

| Campo | Tipo | Significado | Obrigatório |
| ----- | ---- | ----------- | ----------- |
| `colaborador.id` | texto | Identificador do colaborador | sim |
| `colaborador.nome` | texto | Nome do colaborador | sim |
| `colaborador.centro_custo` | texto | Centro de custo (informativo) | sim |
| `periodo.competencia` | texto `AAAA-MM` | Rótulo da competência (informativo) | sim |
| `periodo.inicio` | data `AAAA-MM-DD` | Primeiro dia aceito | sim |
| `periodo.fim` | data `AAAA-MM-DD` | Último dia aceito | sim |
| `despesas` | lista | Despesas lançadas; pode ser vazia | sim |
| `despesas[].id` | texto | Identificador, único na solicitação | sim |
| `despesas[].data` | data `AAAA-MM-DD` | Data da despesa; na hospedagem, o check-in | sim |
| `despesas[].categoria` | texto | Categoria declarada | sim |
| `despesas[].descricao` | texto | Descrição livre; na hospedagem, informa a quantidade de diárias | sim |
| `despesas[].fornecedor` | texto | Fornecedor | sim |
| `despesas[].valor` | número | Valor em reais | sim |
| `despesas[].tem_nota_fiscal` | verdadeiro/falso | Há nota fiscal | sim |

Campos não listados são ignorados.

### 4.2 Saída

| Campo | Tipo | Significado |
| ----- | ---- | ----------- |
| `colaborador`, `periodo` | objeto | Copiados da entrada |
| `resumo.total_solicitado` | número | Soma dos valores (arredondados) dos itens não `ignorado` |
| `resumo.total_reembolsavel` | número | Soma de `valor_reembolsavel` |
| `resumo.total_nao_reembolsavel` | número | `total_solicitado` − `total_reembolsavel` |
| `itens` | lista | Um resultado por despesa, na ordem da entrada |
| `itens[].id`, `data`, `categoria` | texto | Identificam a despesa; `categoria` já padronizada (RN-002) |
| `itens[].valor_solicitado` | número | Valor arredondado (RN-001) |
| `itens[].valor_reembolsavel` | número | Quanto será reembolsado |
| `itens[].status` | texto | `aprovado`, `parcial`, `recusado` ou `ignorado` |
| `itens[].motivo` | texto | Código do motivo (tabela abaixo) |
| `itens[].justificativa` | texto | Frase em português com a razão e os números usados |
| `itens[].em_viagem` | verdadeiro/falso | A data do item é dia de viagem (RN-009) |
| `itens[].limite_aplicado` | número ou nulo | Limite usado; nulo se o item não chegou à fase de limite |

Valores monetários têm no máximo duas casas decimais.

| `motivo` | `status` | Quando |
| -------- | -------- | ------ |
| `DENTRO_DO_LIMITE` | `aprovado` | Pago integralmente |
| `LIMITE_EXCEDIDO` | `parcial` | Pago só o que cabia no limite |
| `LIMITE_ESGOTADO` | `recusado` | O limite do dia já foi consumido por itens anteriores |
| `SEM_NOTA_FISCAL` | `recusado` | Exigia nota e não tem |
| `DUPLICATA` | `recusado` | Cópia de outra despesa; a justificativa cita o `id` da mantida |
| `CATEGORIA_NAO_REEMBOLSAVEL` | `recusado` | Categoria fora da política |
| `FORA_DO_PERIODO` | `recusado` | Data fora do período |
| `VALOR_NAO_POSITIVO` | `ignorado` | Valor zero ou negativo |

Exemplo (despesas `d-001` e `d-002` do arquivo de exemplo, apenas):

```json
{
  "colaborador": { "id": "c-0417", "nome": "Marina Volpi", "centro_custo": "CC-ENG-PLATAFORMA" },
  "periodo": { "competencia": "2026-07", "inicio": "2026-07-01", "fim": "2026-07-31" },
  "resumo": {
    "total_solicitado": 110.50,
    "total_reembolsavel": 60.00,
    "total_nao_reembolsavel": 50.50
  },
  "itens": [
    {
      "id": "d-001", "data": "2026-07-03", "categoria": "alimentacao",
      "valor_solicitado": 72.50, "valor_reembolsavel": 60.00,
      "status": "parcial", "motivo": "LIMITE_EXCEDIDO",
      "justificativa": "Limite diário de alimentação é R$ 60,00; excedente de R$ 12,50 cortado.",
      "em_viagem": false, "limite_aplicado": 60.00
    },
    {
      "id": "d-002", "data": "2026-07-03", "categoria": "alimentacao",
      "valor_solicitado": 38.00, "valor_reembolsavel": 0.00,
      "status": "recusado", "motivo": "LIMITE_ESGOTADO",
      "justificativa": "Limite diário de R$ 60,00 já consumido por d-001.",
      "em_viagem": false, "limite_aplicado": 60.00
    }
  ]
}
```

## 5. Regras de negócio

### RN-001 — Arredondamento

**Regra:** todo valor é arredondado para centavos (metade para cima) antes de qualquer outra regra.
**Origem:** não previsto na política (AMB-016)
**Aceite:** `33.333` vira R$ 33,33; `33.335` vira R$ 33,34.

### RN-002 — Padronização de categoria

**Regra:** a categoria é comparada ignorando maiúsculas/minúsculas, acentos e espaços nas pontas.
As categorias da política são `alimentacao`, `transporte_urbano` e `hospedagem`.
**Origem:** política do RH, itens 1–3 e 9 (AMB-014)
**Aceite:** `ALIMENTACAO` e `Alimentação` são tratadas como `alimentacao`.

### RN-003 — Valor não positivo

**Regra:** despesa com valor zero ou negativo é `ignorado`, paga R$ 0,00, não altera totais nem
o reembolso de outros itens.
**Origem:** não previsto na política (AMB-015)
**Aceite:** `d-009` (R$ −45,00) sai `ignorado` e os totais são iguais aos de uma entrada sem ela.

### RN-004 — Período de competência

**Regra:** só é reembolsável a despesa com `inicio` ≤ `data` ≤ `fim`.
**Origem:** política do RH, item 7 (AMB-013)
**Aceite:** `d-008` (15/04) é recusada; `d-014` (31/07) é aceita no período.

### RN-005 — Categoria fora da política

**Regra:** categoria diferente das três da política é recusada integralmente.
**Origem:** política do RH, item 9
**Aceite:** `d-005` (`coworking`, R$ 89,00) paga R$ 0,00.

### RN-006 — Duplicatas

**Regra:** são duplicatas as despesas com mesma data, categoria, fornecedor (ignorando
maiúsculas/minúsculas e espaços nas pontas) e valor arredondado. Mantém-se uma: a primeira na
ordem da entrada que tenha nota fiscal ou, se nenhuma tiver, a primeira. As demais são recusadas.
A descrição não é comparada.
**Origem:** política do RH, item 8 (AMB-011, AMB-012)
**Aceite:** `d-006` é paga (R$ 54,90); `d-007` é recusada citando `d-006`.

### RN-007 — Nota fiscal

**Regra:** despesa com valor **maior que** R$ 100,00 e sem nota fiscal é recusada integralmente.
O valor considerado é o da despesa individual, não a soma do dia. Os 50% de viagem não alteram
este piso.
**Origem:** política do RH, item 5 (AMB-004, AMB-005)
**Aceite:** sem nota, R$ 100,00 (`d-003`) segue para o limite; R$ 100,01 (`d-004`) paga R$ 0,00.

### RN-008 — Quantidade de diárias

**Regra:** numa despesa de hospedagem, a quantidade de diárias é o número em algarismos escrito
imediatamente antes de "diaria(s)" ou "noite(s)" na descrição (ignorando maiúsculas e acentos).
Sem esse padrão, com número zero ou com número maior que a quantidade de dias do período
(de `inicio` a `fim`, inclusive), é 1. Havendo mais de um, vale o primeiro.
**Origem:** política do RH, item 3 (AMB-010, AMB-019)
**Aceite:** "Hotel Rio - 2 diarias" → 2; "Airbnb 3 noites" → 3; "Hotel centro" → 1;
"Duas noites" → 1; num período de 31 dias, "31 noites" → 31 e "99999999 noites" → 1.

### RN-009 — Dias de viagem

**Regra:** uma hospedagem com data D e N diárias torna dias de viagem as datas de D até D+N,
inclusive (check-in ao check-out). Só comprova viagem a hospedagem com valor positivo e data
dentro do período; a falta de nota fiscal impede o pagamento, mas não a comprovação. Entre
hospedagens duplicadas, só a mantida (RN-006) comprova viagem, com a quantidade de diárias dela.
**Origem:** política do RH, item 6 (AMB-006, AMB-007, AMB-009, AMB-018)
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
limite entre si.
**Origem:** política do RH, itens 3 e 4 (AMB-003, AMB-008, AMB-010)
**Aceite:** `d-010` (R$ 480,00, 2 diárias) paga R$ 480,00; R$ 600,00 com 2 diárias paga R$ 500,00.

### RN-012 — Solicitação inválida

**Regra:** se faltar campo obrigatório, houver tipo ou data inválidos, `inicio` posterior a
`fim`, `id` de despesa vazio (ou só com espaços) ou repetido, nada é calculado: o sistema informa o problema, termina com
falha e não grava o resultado. Os demais campos de texto podem ser vazios.
**Origem:** não previsto na política
**Aceite:** entrada com uma despesa sem `valor` não gera resultado e a mensagem cita o campo;
despesa com `id: ""` também rejeita; com `fornecedor: ""` é processada.

---

## 6. Ambiguidades identificadas e decisões

**Origem da decisão:** *Decidida* = escolhida por mim; *A revisar* = proposta do agente ainda
não confirmada.

### AMB-001 — Unidade do limite diário

**Texto original do RH:** "Alimentação tem limite de R$ 60 por dia."
**O que não está claro:** o limite vale por despesa ou pela soma do dia?
**Decisão:** pela soma das despesas da mesma categoria na mesma data.
**Justificativa:** o texto diz "por dia"; por despesa, fracionar contornaria o limite.
**Regra afetada:** RN-010 · *A revisar*

### AMB-002 — Qual item sofre o corte

**Texto original do RH:** "R$ 60 por dia"
**O que não está claro:** com vários itens no dia, como distribuir o limite (ordem, proporção)?
**Decisão:** consumo na ordem da entrada.
**Justificativa:** o colaborador e o financeiro conseguem refazer a conta linha a linha.
**Regra afetada:** RN-010 · *A revisar*

### AMB-003 — Reembolso parcial

**Texto original do RH:** "Despesas acima do limite são reembolsadas parcialmente."
**O que não está claro:** paga o limite e corta o excedente, ou recusa o item?
**Decisão:** paga até o limite e corta o excedente.
**Justificativa:** é o sentido usual de "parcialmente".
**Regra afetada:** RN-010, RN-011 · *A revisar*

### AMB-004 — Fronteira da nota fiscal

**Texto original do RH:** "Nota fiscal é obrigatória acima de R$ 100."
**O que não está claro:** R$ 100,00 exatos exige nota?
**Decisão:** não; exige somente a partir de R$ 100,01.
**Justificativa:** "acima de" não inclui o próprio valor.
**Regra afetada:** RN-007 · *Decidida*

### AMB-005 — Efeito e unidade da falta de nota

**Texto original do RH:** "Nota fiscal é obrigatória acima de R$ 100."
**O que não está claro:** sem nota recusa o item ou paga até R$ 100? Avalia o item ou o total do dia?
**Decisão:** recusa o item inteiro, avaliado individualmente.
**Justificativa:** "obrigatória" é condição do reembolso, não um teto.
**Regra afetada:** RN-007 · *Decidida*

### AMB-006 — O que é estar em viagem

**Texto original do RH:** "Colaborador em viagem tem limites ampliados em 50%."
**O que não está claro:** a entrada não tem indicação de viagem.
**Decisão:** há viagem nas datas cobertas por uma hospedagem.
**Justificativa:** hospedagem é a evidência verificável de deslocamento presente nos dados.
**Regra afetada:** RN-009 · *Decidida*

### AMB-007 — Quais datas a hospedagem cobre

**Texto original do RH:** "Colaborador em viagem"
**O que não está claro:** o dia do check-out conta?
**Decisão:** conta; do check-in ao check-out, inclusive.
**Justificativa:** no dia da volta o colaborador ainda come e se desloca fora de casa.
**Regra afetada:** RN-009 · *Decidida*

### AMB-008 — Quais limites a viagem amplia

**Texto original do RH:** "limites ampliados em 50%"
**O que não está claro:** inclui o limite de hospedagem?
**Decisão:** só alimentação e transporte urbano.
**Justificativa:** senão a hospedagem ampliaria o próprio limite e R$ 250 nunca valeria.
**Regra afetada:** RN-010, RN-011 · *Decidida*

### AMB-009 — Hospedagem não paga comprova viagem?

**Texto original do RH:** "Colaborador em viagem"
**O que não está claro:** uma hospedagem recusada (ex.: sem nota, `d-013`) ainda indica viagem?
**Decisão:** sim, se tiver valor positivo e data dentro do período.
**Justificativa:** a nota é requisito para pagar a hospedagem, não para o deslocamento ter ocorrido.
**Regra afetada:** RN-009 · *A revisar*

### AMB-010 — Quantidade de diárias

**Texto original do RH:** "Hospedagem tem limite de R$ 250 por diária."
**O que não está claro:** a entrada não informa quantas diárias há num lançamento.
**Decisão:** lê da descrição; sem indicação, 1.
**Justificativa:** evita cortar quem agrupou diárias e declarou isso.
**Regra afetada:** RN-008, RN-011 · *Decidida*

### AMB-011 — O que é duplicata e como tratar

**Texto original do RH:** "Duplicatas devem ser tratadas."
**O que não está claro:** quais campos definem "igual" e o que fazer com a cópia.
**Decisão:** mesma data, categoria, fornecedor e valor; paga uma e recusa as cópias.
**Justificativa:** descrição redigitada de forma diferente não deve gerar pagamento em dobro.
**Regra afetada:** RN-006 · *Decidida*

### AMB-012 — Qual cópia é mantida

**Texto original do RH:** "Duplicatas devem ser tratadas."
**O que não está claro:** e se só uma das cópias tiver nota fiscal?
**Decisão:** mantém a primeira com nota; sem nenhuma, a primeira.
**Justificativa:** a ordem de lançamento não deve fazer o colaborador perder uma despesa comprovada.
**Regra afetada:** RN-006 · *A revisar*

### AMB-013 — Período de competência

**Texto original do RH:** "Despesas devem ser lançadas dentro do período de competência."
**O que não está claro:** vale a data da despesa ou a do lançamento? As datas-limite entram?
**Decisão:** vale a data da despesa, entre `inicio` e `fim`, inclusive.
**Justificativa:** a entrada só informa a data da despesa.
**Regra afetada:** RN-004 · *A revisar*

### AMB-014 — Grafia da categoria

**Texto original do RH:** "Categorias fora da política não são reembolsáveis."
**O que não está claro:** `ALIMENTACAO` (`d-014`) é uma categoria diferente?
**Decisão:** não; grafia (caixa, acento, espaços nas pontas) é irrelevante.
**Justificativa:** a despesa é a mesma; a diferença é de digitação.
**Regra afetada:** RN-002 · *A revisar*

### AMB-015 — Estornos e valores não positivos

**Texto original do RH:** a política não menciona estorno.
**O que não está claro:** `d-009` abate do total, abate do dia ou é ignorada?
**Decisão:** ignorada e sinalizada, sem abatimento.
**Justificativa:** a despesa estornada não está identificada, então não se desconta de outra.
**Regra afetada:** RN-003 · *Decidida*

### AMB-016 — Mais de duas casas decimais

**Texto original do RH:** a política não menciona arredondamento.
**O que não está claro:** o que fazer com R$ 33,333 (`d-011`).
**Decisão:** arredondar para centavos, metade para cima, antes das regras.
**Justificativa:** é a convenção comercial usual e não recusa despesa legítima.
**Regra afetada:** RN-001 · *Decidida*

### AMB-017 — Fim de semana

**Texto original do RH:** a política não menciona dias úteis.
**O que não está claro:** despesa de sábado (`d-012`) é reembolsável?
**Decisão:** sim, sem distinção de dia da semana.
**Justificativa:** a política não restringe, e há trabalho em plantão.
**Regra afetada:** RN-010 · *A revisar*

### AMB-018 — Cópia de hospedagem comprova viagem?

**Texto original do RH:** "Duplicatas devem ser tratadas." / "Colaborador em viagem"
**O que não está claro:** cópias podem declarar quantidades de diárias diferentes na descrição.
**Decisão:** só a cópia mantida comprova viagem.
**Justificativa:** um lançamento recusado como repetido não pode ampliar limites.
**Regra afetada:** RN-009 · *Decidida*

### AMB-019 — Quantidade absurda de diárias

**Texto original do RH:** "R$ 250 por diária"
**O que não está claro:** até que número a descrição é crível.
**Decisão:** número maior que os dias do período vale 1.
**Justificativa:** um número assim é erro de digitação e inflaria o limite e os dias de viagem.
**Regra afetada:** RN-008, RN-011 · *Decidida*

---

## 7. Casos de borda

| Caso | Entrada | Comportamento esperado | Regra |
| ---- | ------- | ---------------------- | ----- |
| Nota no limite exato | R$ 100,00 sem nota | Não exige nota; segue para o limite | RN-007 |
| Nota 1 centavo acima | R$ 100,01 sem nota | `recusado`, `SEM_NOTA_FISCAL` | RN-007 |
| Arredondamento cruza a fronteira | R$ 100,004 sem nota | Vira R$ 100,00; não exige nota | RN-001, RN-007 |
| Valor exatamente no limite | alimentação R$ 60,00 | `aprovado` | RN-010 |
| Vários itens no dia | R$ 40 + R$ 30 de alimentação | R$ 40 aprovado; R$ 20 `parcial` | RN-010 |
| Recusado não consome limite | item sem nota de R$ 100,01 antes de item de R$ 50 (transporte) | O de R$ 50 é `aprovado` | RN-007, RN-010 |
| Dia do check-out | alimentação R$ 90 em D+N | `aprovado` (em viagem) | RN-009, RN-010 |
| Hospedagem sem nota | `d-013` + alimentação no mesmo dia | Hospedagem recusada; alimentação com limite de R$ 90 | RN-007, RN-009 |
| Hospedagem antes do período | check-in antes de `inicio`, diárias dentro dele | Recusada; não comprova viagem | RN-004, RN-009 |
| Primeira cópia sem nota | cópia sem nota seguida de cópia com nota | A com nota é mantida | RN-006 |
| Hospedagens duplicadas | "2 diarias" (mantida) e cópia com "5 noites" | Viagem cobre só D a D+2 | RN-006, RN-009 |
| Diárias acima do período | "99999999 noites", R$ 300,00 com nota | 1 diária: `parcial`, R$ 250,00 | RN-008, RN-011 |
| Texto vazio | `fornecedor: ""` | Processada normalmente | RN-012 |
| `id` vazio | `id: ""` | Solicitação rejeitada | RN-012 |
| Valor zero | R$ 0,00 | `ignorado` | RN-003 |
| Lista vazia | `despesas: []` | Totais R$ 0,00 e `itens` vazio | RN-012 |
| `id` repetido | dois itens com o mesmo `id` | Solicitação rejeitada | RN-012 |

## 8. Ordem de aplicação das regras

Primeiro a solicitação inteira é validada (RN-012) e todos os valores e categorias são
padronizados (RN-001, RN-002). Os dias de viagem são apurados a partir das hospedagens que
comprovam viagem (RN-008, RN-009), já descartadas as cópias (RN-006), independentemente da
posição delas na lista.

Depois cada despesa passa, nesta ordem, pelas regras abaixo. A primeira que a recusar ou
ignorar encerra a avaliação e define o `motivo`:

1. Valor não positivo (RN-003)
2. Fora do período (RN-004)
3. Categoria fora da política (RN-005)
4. Duplicata (RN-006)
5. Nota fiscal (RN-007)
6. Limite (RN-010 ou RN-011)

## 9. Critérios de aceite

O sistema está pronto quando:

- [ ] Processar `exemplos/despesas-exemplo.json` produz o resultado da tabela abaixo.
- [ ] Todo item da entrada aparece na saída com `status`, `motivo` e `justificativa`.
- [ ] `total_reembolsavel` é a soma exata dos itens, sem diferença de centavos.
- [ ] Cada caso da seção 7 tem o comportamento descrito.
- [ ] Uma solicitação inválida não gera arquivo de resultado.
- [ ] Executar duas vezes a mesma entrada gera o mesmo resultado.

| `id` | Solicitado | Reembolsável | `status` | `motivo` |
| ---- | ---------: | -----------: | -------- | -------- |
| d-001 | 72,50 | 60,00 | parcial | LIMITE_EXCEDIDO |
| d-002 | 38,00 | 0,00 | recusado | LIMITE_ESGOTADO |
| d-003 | 100,00 | 80,00 | parcial | LIMITE_EXCEDIDO |
| d-004 | 100,01 | 0,00 | recusado | SEM_NOTA_FISCAL |
| d-005 | 89,00 | 0,00 | recusado | CATEGORIA_NAO_REEMBOLSAVEL |
| d-006 | 54,90 | 54,90 | aprovado | DENTRO_DO_LIMITE |
| d-007 | 54,90 | 0,00 | recusado | DUPLICATA |
| d-008 | 41,00 | 0,00 | recusado | FORA_DO_PERIODO |
| d-009 | −45,00 | 0,00 | ignorado | VALOR_NAO_POSITIVO |
| d-010 | 480,00 | 480,00 | aprovado | DENTRO_DO_LIMITE |
| d-011 | 33,33 | 33,33 | aprovado | DENTRO_DO_LIMITE |
| d-012 | 47,20 | 47,20 | aprovado | DENTRO_DO_LIMITE |
| d-013 | 690,00 | 0,00 | recusado | SEM_NOTA_FISCAL |
| d-014 | 61,00 | 60,00 | parcial | LIMITE_EXCEDIDO |

**Totais:** solicitado R$ 1.861,84 · reembolsável **R$ 815,43** · não reembolsável R$ 1.046,41.

## 10. O que fica em aberto

| Pergunta para o RH | Decisão provisória |
| ------------------ | ------------------ |
| Uma viagem sem hospedagem lançada (bate e volta, hotel pago pela empresa) conta? | Não conta (RN-009). |
| Hospedagem iniciada antes do período com diárias dentro dele? | Recusada por inteiro e não comprova viagem (RN-004, RN-009). |
| Duas hospedagens diferentes para a mesma noite? | Cada uma tem seu próprio limite (RN-011). |
| Duas refeições reais, iguais em valor e fornecedor, no mesmo dia? | Tratadas como duplicata (RN-006). |
| Fracionar uma despesa em várias de até R$ 100 para não apresentar nota? | Não é detectado; o limite diário ainda se aplica a alimentação e transporte (RN-007). |
| Refeição cobrada por hotel (`d-011`) é alimentação ou hospedagem? | Vale a categoria declarada. |
