# Spec — Motor de Cálculo de Reembolso

**Versão:** 2.3 · **Status:** aprovada · **Última alteração:** 2026-12-22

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
- Não busca taxas de câmbio: converte só com a tabela informada (RN-014); os limites são sempre em reais.
- Não abate estornos do total a pagar (ver AMB-015).
- Não diferencia limites por cargo ou cidade; por centro de custo, sim (RN-013).
- Não considera calendário de fins de semana e feriados; a taxa de um dia sem cotação vem da última cotação anterior da tabela (RN-014), sem consultar calendário.
- Não tem a fila de aprovação de itens acima de R$ 500 (item C do envelope; D-008).

## 4. Entrada e saída

A solicitação é um arquivo no formato de `exemplos/despesas-exemplo.json`; o resultado é um
arquivo JSON. O sistema é acionado por linha de comando:

```
<comando> calcular --input despesas.json --politica politica.json --cambio cambio.json --output resultado.json
```

As quatro opções são obrigatórias. A política e o câmbio são lidos de fora do código (D-006); não há
política embutida. Sem `--politica`, o sistema termina com código 2 e a mensagem `POLITICA_NAO_INFORMADA`;
sem `--cambio`, com código 2 e `CAMBIO_NAO_INFORMADO`.

Não existe "política v3" nem qualquer outra política embutida (D-012): a política é sempre um arquivo, e o
que o enunciado do RH chama de política v3 é só a seção `padrao` desse arquivo (o arquivo do envelope,
`Envelope-02/politica-v4.json`, traz o mesmo `padrao` e acrescenta `centros_custo`). `--politica` é obrigatório
e não há valor padrão.

**Uso incorreto (código 2, D-013).** É uso incorreto: subcomando diferente de `calcular`, opção desconhecida,
repetida ou sem valor (um valor que começa com `--` conta como ausente) e a forma `--opcao=valor`, que **não** é
suportada (`--input=x` é opção desconhecida; use `--input x`). As opções obrigatórias ausentes são reportadas na ordem
`--input`, `--output`, `--politica`, `--cambio`: só a primeira que falta é informada (as de `--politica` e `--cambio`
com os códigos acima). Por fim, `--output` não pode apontar para o mesmo arquivo de `--input`, `--politica` ou
`--cambio`: o sistema termina com código 2 e a mensagem `SAIDA_IGUAL_A_ENTRADA`, sem ler nem gravar nada. Os caminhos
são comparados completos e normalizados (relativo e absoluto, `./`, `..` valem o mesmo; no Windows, sem distinguir
maiúsculas e minúsculas); links simbólicos e físicos não são resolvidos.

**Ordem de leitura (D-011, D-013):** primeiro as opções (uso incorreto, código 2); depois o arquivo de política, o de
câmbio e, por último, a solicitação. O primeiro erro encontrado é o único informado: se a política e a
solicitação estiverem inválidas, a mensagem é a da política. A mensagem de erro de entrada (código 1) começa pelo
rótulo do arquivo: `Política inválida: ...`, `Câmbio inválido: ...` ou `Solicitação inválida: ...`; vale também
para arquivo inexistente ou ilegível. Qualquer outra falha ao ler ou calcular termina do mesmo modo, com código 1 e
a mensagem em `stderr`: a CLI nunca termina com exceção não tratada nem com _stack trace_ (RN-012).

### 4.1 Entrada

| Campo                        | Tipo              | Significado                                                               | Obrigatório |
| ---------------------------- | ----------------- | ------------------------------------------------------------------------- | ----------- |
| `colaborador.id`             | texto             | Identificador do colaborador                                              | sim         |
| `colaborador.nome`           | texto             | Nome do colaborador                                                       | sim         |
| `colaborador.centro_custo`   | texto             | Centro de custo; escolhe a política aplicada (RN-013)                     | sim         |
| `periodo.competencia`        | texto `AAAA-MM`   | Rótulo da competência (informativo); mês de `01` a `12` (RN-012, AMB-042) | sim         |
| `periodo.inicio`             | data `AAAA-MM-DD` | Primeiro dia aceito                                                       | sim         |
| `periodo.fim`                | data `AAAA-MM-DD` | Último dia aceito                                                         | sim         |
| `despesas`                   | lista             | Despesas lançadas; pode ser vazia                                         | sim         |
| `despesas[].id`              | texto             | Identificador, único na solicitação                                       | sim         |
| `despesas[].data`            | data `AAAA-MM-DD` | Data da despesa; na hospedagem, o check-in                                | sim         |
| `despesas[].categoria`       | texto             | Categoria declarada                                                       | sim         |
| `despesas[].descricao`       | texto             | Descrição livre; na hospedagem, informa a quantidade de diárias           | sim         |
| `despesas[].fornecedor`      | texto             | Fornecedor                                                                | sim         |
| `despesas[].valor`           | número            | Valor na moeda da despesa                                                 | sim         |
| `despesas[].moeda`           | texto             | Moeda do `valor`, código ISO 4217 de três letras; ausente ou nulo = `BRL` | não         |
| `despesas[].tem_nota_fiscal` | verdadeiro/falso  | Há nota fiscal                                                            | sim         |

Campos não listados são ignorados. A `competencia` só é conferida no formato: não precisa coincidir com `inicio` e
`fim`, que são os que valem (RN-004; AMB-042). Valores e datas têm faixa (seção 4.1.3).

### 4.1.1 Arquivo de política (`--politica`)

| Campo                              | Tipo   | Significado                                                                                            |
| ---------------------------------- | ------ | ------------------------------------------------------------------------------------------------------ |
| `versao`                           | texto  | Rótulo da política; vai para a saída                                                                   |
| `vigencia`                         | data   | Primeiro dia em que a política vale (RN-015)                                                           |
| `moeda_base`                       | texto  | Deve ser `BRL`                                                                                         |
| `padrao`                           | objeto | Limites por categoria, para quem não tem entrada própria                                               |
| `centros_custo`                    | objeto | Para cada centro de custo, os limites por categoria dele                                               |
| `<categoria>.limite`               | número | Limite em BRL, no máximo duas casas decimais; `0` = categoria não reembolsável (RN-005)                |
| `<categoria>.periodicidade`        | texto  | `dia` (soma do dia, RN-010) ou `diaria` (por diária, RN-011; só para `hospedagem`, que exige `diaria`) |
| `<categoria>.observacao`           | texto  | Opcional; ignorado                                                                                     |
| `nota_fiscal_obrigatoria_acima_de` | número | Piso da nota fiscal em BRL (RN-007); no máximo duas casas decimais                                     |
| `acrescimo_em_viagem_percentual`   | número | Acréscimo dos limites diários em viagem (RN-010); no máximo duas casas decimais; `0` = sem acréscimo   |

Os nomes das categorias são os já padronizados (RN-002). Campos não listados são ignorados. Nome de categoria ou de
centro de custo que a padronização (RN-002) reduz a texto vazio (`"---"`, `"!!!"`) torna o arquivo inválido; nomes
que ficam iguais depois de padronizados (`Alimentação` e `alimentacao`; `CC-ADM` e `cc-adm`) também (RN-012, AMB-040).
Valores e percentual têm faixa (seção 4.1.3).

Esta seção não distingue "política antiga" de "política nova": todo arquivo tem a mesma forma. Um arquivo só
com `padrao`, sem `centros_custo`, aplica o `padrao` a todos (`exemplos/politica-padrao.json`, seção 9.1).

### 4.1.2 Arquivo de câmbio (`--cambio`)

| Campo        | Tipo   | Significado                                                                 |
| ------------ | ------ | --------------------------------------------------------------------------- |
| `moeda_base` | texto  | Deve ser `BRL`                                                              |
| `taxas`      | objeto | Para cada data `AAAA-MM-DD`, um objeto `{ "<moeda>": <reais por unidade> }` |

A taxa é em reais por unidade da moeda, deve ser maior que zero e tem no máximo duas casas decimais
(AMB-035). Campos não listados (`fonte`,
`observacao`) são ignorados. A tabela não tem data para todo dia: só as dos dias de cotação (RN-014). Não há
prazo máximo de antiguidade da cotação (RN-014, AMB-043). Taxa e datas têm faixa (seção 4.1.3).

### 4.1.3 Faixas aceitas (D-013)

Para que toda conta, inclusive os totais, caiba em `decimal` e em `DateOnly` sem estouro, os arquivos de entrada
só aceitam valores nestas faixas; fora delas, ou com número que nem cabe em `decimal`, o arquivo é inválido e a
mensagem cita o campo (RN-012, AMB-039):

| Campo                                                                                        | Faixa aceita                                   |
| -------------------------------------------------------------------------------------------- | ---------------------------------------------- |
| `despesas[].valor`                                                                           | valor absoluto até 1.000.000.000.000,00 (10¹²) |
| `<categoria>.limite`, `nota_fiscal_obrigatoria_acima_de`                                     | de 0 até 1.000.000.000.000,00                  |
| `acrescimo_em_viagem_percentual`                                                             | de 0 até 1.000                                 |
| taxa de câmbio                                                                               | maior que 0 e até 1.000.000,00                 |
| toda data (`periodo.inicio`, `periodo.fim`, `despesas[].data`, `vigencia`, chave de `taxas`) | de 1900-01-01 até 2100-12-31                   |

Um item vale no máximo 10¹² × 10⁶ = 10¹⁸ reais e o `decimal` vai a 7,9 × 10²⁸, de modo que a soma dos totais só
estouraria com mais de 10¹⁰ itens, o que a memória não comporta. Com datas até 2100 e período de no máximo
73.414 dias, `data + diárias` (RN-009) também não estoura.

### 4.2 Saída

| Campo                             | Tipo             | Significado                                                                                                                                                                                                                                                                                                                                                     |
| --------------------------------- | ---------------- | --------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------- |
| `colaborador`, `periodo`          | objeto           | Copiados da entrada                                                                                                                                                                                                                                                                                                                                             |
| `politica`                        | objeto           | A política aplicada (RN-013): `versao`, `vigencia`, `centro_custo` (como informado), `origem` (`centro_custo` se ele tem entrada na tabela, senão `padrao`), `nota_fiscal_acima_de`, `acrescimo_em_viagem_percentual` e `limites`, lista por categoria, em ordem alfabética, com `categoria`, `limite`, `periodicidade` e `origem` (`centro_custo` ou `padrao`) |
| `resumo.total_solicitado`         | número           | Soma dos `valor_solicitado` dos itens não `ignorado` e com valor em BRL (`MOEDA_SEM_TAXA` fica de fora)                                                                                                                                                                                                                                                         |
| `resumo.total_reembolsavel`       | número           | Soma de `valor_reembolsavel`                                                                                                                                                                                                                                                                                                                                    |
| `resumo.total_nao_reembolsavel`   | número           | `total_solicitado` − `total_reembolsavel`                                                                                                                                                                                                                                                                                                                       |
| `itens`                           | lista            | Um resultado por despesa, na ordem da entrada                                                                                                                                                                                                                                                                                                                   |
| `itens[].id`, `data`, `categoria` | texto            | Identificam a despesa; `categoria` já padronizada (RN-002)                                                                                                                                                                                                                                                                                                      |
| `itens[].moeda`                   | texto            | Moeda da despesa em maiúsculas; `BRL` quando ausente na entrada                                                                                                                                                                                                                                                                                                 |
| `itens[].valor_original`          | número           | `valor` da entrada, arredondado (RN-001), na moeda da despesa                                                                                                                                                                                                                                                                                                   |
| `itens[].taxa_cambio`             | número ou nulo   | Reais por unidade usados na conversão; nulo em BRL e em `MOEDA_SEM_TAXA`                                                                                                                                                                                                                                                                                        |
| `itens[].data_taxa`               | data ou nulo     | Data da cotação usada (pode ser anterior à da despesa, RN-014); nulo em BRL e em `MOEDA_SEM_TAXA`                                                                                                                                                                                                                                                               |
| `itens[].valor_solicitado`        | número ou nulo   | Valor em BRL, arredondado (RN-001, RN-014); nulo em `MOEDA_SEM_TAXA`                                                                                                                                                                                                                                                                                            |
| `itens[].valor_reembolsavel`      | número           | Quanto será reembolsado                                                                                                                                                                                                                                                                                                                                         |
| `itens[].status`                  | texto            | `aprovado`, `parcial`, `recusado` ou `ignorado`                                                                                                                                                                                                                                                                                                                 |
| `itens[].motivo`                  | texto            | Código do motivo (tabela abaixo)                                                                                                                                                                                                                                                                                                                                |
| `itens[].justificativa`           | texto            | Frase montada pelo modelo do `motivo` (seção 4.3)                                                                                                                                                                                                                                                                                                               |
| `itens[].em_viagem`               | verdadeiro/falso | A data do item é dia de viagem (RN-009), seja qual for o `status`                                                                                                                                                                                                                                                                                               |
| `itens[].limite_aplicado`         | número ou nulo   | Limite usado: o do dia (já ampliado em viagem e arredondado, RN-010) ou o da diária × diárias (hospedagem); nulo se o item não chegou à fase de limite                                                                                                                                                                                                          |

Valores monetários têm no máximo duas casas decimais. O mesmo vale para toda taxa e todo percentual (D-011,
AMB-035): `taxa_cambio` sai com duas casas (`5.90`, `5.93`) e o `acrescimo_em_viagem_percentual` do arquivo não
tem mais de duas.

| `motivo`                              | `status`   | Quando                                                         |
| ------------------------------------- | ---------- | -------------------------------------------------------------- |
| `DENTRO_DO_LIMITE`                    | `aprovado` | Pago integralmente                                             |
| `LIMITE_EXCEDIDO`                     | `parcial`  | Pago só o que cabia no limite                                  |
| `LIMITE_ESGOTADO`                     | `recusado` | O limite do dia já foi consumido por itens anteriores          |
| `SEM_NOTA_FISCAL`                     | `recusado` | Exigia nota e não tem                                          |
| `DUPLICATA`                           | `recusado` | Cópia de outra despesa; a justificativa cita o `id` da mantida |
| `CATEGORIA_NAO_REEMBOLSAVEL`          | `recusado` | Categoria fora da política aplicada ou com limite zero         |
| `FORA_DO_PERIODO`                     | `recusado` | Data fora do período                                           |
| `VALOR_NAO_POSITIVO`                  | `ignorado` | Valor zero ou negativo                                         |
| `DIARIAS_INVALIDAS`                   | `recusado` | Hospedagem cuja descrição só traz diárias inválidas (RN-008)   |
| `MOEDA_SEM_TAXA`                      | `recusado` | Sem cotação da moeda na data nem antes (RN-014)                |
| `LANCAMENTO_FORA_DA_POLITICA_VIGENTE` | `recusado` | Data anterior à vigência da política (RN-015)                  |

Exemplo (despesas `d-001` e `d-002` do arquivo de exemplo, apenas, com a política `exemplos/politica-padrao.json`,
que não tem entrada para `CC-ENG-PLATAFORMA` e por isso aplica o `padrao`):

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
  "politica": {
    "versao": "v4",
    "vigencia": "2026-01-01",
    "centro_custo": "CC-ENG-PLATAFORMA",
    "origem": "padrao",
    "nota_fiscal_acima_de": 100.0,
    "acrescimo_em_viagem_percentual": 50.0,
    "limites": [
      { "categoria": "alimentacao", "limite": 60.0, "periodicidade": "dia", "origem": "padrao" },
      { "categoria": "hospedagem", "limite": 250.0, "periodicidade": "diaria", "origem": "padrao" },
      { "categoria": "transporte_urbano", "limite": 80.0, "periodicidade": "dia", "origem": "padrao" }
    ]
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
      "moeda": "BRL",
      "valor_original": 72.5,
      "taxa_cambio": null,
      "data_taxa": null,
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
      "moeda": "BRL",
      "valor_original": 38.0,
      "taxa_cambio": null,
      "data_taxa": null,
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

| Campo                                              | Como é escrito                                                                                                                                                                                                   |
| -------------------------------------------------- | ---------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------- |
| `{valor}`, `{limite}`, `{limite_diaria}`, `{piso}` | Dinheiro: `R$ 1.250,00` (ponto nos milhares, vírgula nos centavos, sempre duas casas); negativo: `-R$ 45,00`                                                                                                     |
| `{excedente}`                                      | Dinheiro: `valor_solicitado` − `valor_reembolsavel`                                                                                                                                                              |
| `{restante}`                                       | Dinheiro: limite do dia menos o que os itens anteriores já consumiram                                                                                                                                            |
| `{rotulo}`                                         | `alimentação`, `transporte urbano` ou `representação`; outra categoria: o nome com `_` trocado por espaço                                                                                                        |
| `{limite_txt}`                                     | `{limite}`; em viagem, com acréscimo maior que zero, `{limite} (ampliado em {percentual}% por viagem)`, onde `{limite}` já é o limite ampliado e arredondado (RN-010); com acréscimo zero, só `{limite}` (D-010) |
| `{percentual}`                                     | O `acrescimo_em_viagem_percentual` da política, com até duas casas, vírgula decimal e sem zeros à direita: `50`, `12,5`, `12,25` (D-011)                                                                         |
| `{diarias}`                                        | `1 diária` ou `N diárias` (RN-008)                                                                                                                                                                               |
| `{ids}`                                            | `id` dos itens que consumiram o limite do dia, na ordem da entrada: `d-001`, `d-001 e d-002`, `d-001, d-002 e d-003`                                                                                             |
| `{id_mantida}`                                     | `id` da despesa mantida entre as duplicatas (RN-006)                                                                                                                                                             |
| `{categoria}`                                      | Categoria já padronizada do item (RN-002)                                                                                                                                                                        |
| `{data}`, `{inicio}`, `{fim}`, `{vigencia}`        | Data no formato `dd/mm/aaaa`                                                                                                                                                                                     |
| `{moeda}`                                          | Código da moeda em maiúsculas, como em `itens[].moeda`                                                                                                                                                           |

| `motivo`                              | Categoria                                                                             | Modelo                                                                                                        |
| ------------------------------------- | ------------------------------------------------------------------------------------- | ------------------------------------------------------------------------------------------------------------- |
| `DENTRO_DO_LIMITE`                    | alimentação, transporte                                                               | `Limite diário de {rotulo} é {limite_txt}; valor dentro do limite.`                                           |
| `DENTRO_DO_LIMITE`                    | hospedagem                                                                            | `Limite de hospedagem é {limite} ({diarias} × {limite_diaria}); valor dentro do limite.`                      |
| `LIMITE_EXCEDIDO`                     | alimentação, transporte                                                               | `Limite diário de {rotulo} é {limite_txt}; excedente de {excedente} cortado.`                                 |
| `LIMITE_EXCEDIDO`                     | alimentação, transporte, quando itens anteriores do dia já consumiram parte do limite | `Limite diário de {rotulo} é {limite_txt}; restavam {restante} após {ids}; excedente de {excedente} cortado.` |
| `LIMITE_EXCEDIDO`                     | hospedagem                                                                            | `Limite de hospedagem é {limite} ({diarias} × {limite_diaria}); excedente de {excedente} cortado.`            |
| `LIMITE_ESGOTADO`                     | alimentação, transporte                                                               | `Limite diário de {rotulo} é {limite_txt} e já foi consumido por {ids}.`                                      |
| `SEM_NOTA_FISCAL`                     | todas                                                                                 | `Despesa de {valor} excede {piso} e exige nota fiscal, que não foi informada.`                                |
| `DIARIAS_INVALIDAS`                   | hospedagem                                                                            | `Quantidade de diárias inválida na descrição; hospedagem recusada.`                                           |
| `DUPLICATA`                           | todas                                                                                 | `Duplicata de {id_mantida}: mesma data, categoria, fornecedor e valor.`                                       |
| `CATEGORIA_NAO_REEMBOLSAVEL`          | categoria fora da política aplicada                                                   | `Categoria '{categoria}' não é coberta pela política de reembolso.`                                           |
| `CATEGORIA_NAO_REEMBOLSAVEL`          | categoria com limite zero na política aplicada                                        | `Categoria '{categoria}' tem limite zero na política aplicada; não é reembolsável.`                           |
| `MOEDA_SEM_TAXA`                      | todas                                                                                 | `Sem taxa de câmbio para {moeda} em {data} ou em data anterior; despesa recusada.`                            |
| `LANCAMENTO_FORA_DA_POLITICA_VIGENTE` | todas                                                                                 | `Data {data} anterior à vigência da política ({vigencia}); despesa recusada.`                                 |
| `FORA_DO_PERIODO`                     | todas                                                                                 | `Data {data} fora do período de {inicio} a {fim}.`                                                            |
| `VALOR_NAO_POSITIVO`                  | todas                                                                                 | `Valor de {valor} não é positivo; despesa ignorada.`                                                          |

Exemplos: `Limite diário de alimentação é R$ 90,00 (ampliado em 50% por viagem); valor dentro do limite.` ·
`Limite diário de alimentação é R$ 60,00; restavam R$ 20,00 após d-020; excedente de R$ 10,00 cortado.` ·
`Limite de hospedagem é R$ 500,00 (2 diárias × R$ 250,00); valor dentro do limite.`

## 5. Regras de negócio

### RN-001 — Arredondamento

**Regra:** todo valor é arredondado para centavos antes de qualquer outra regra. Quando o valor
está exatamente no meio de dois centavos, arredonda-se para o de maior módulo (afastando-se de
zero); isso vale também para valores negativos. O valor convertido de moeda estrangeira (RN-014) é
arredondado do mesmo modo, uma só vez, sobre o produto exato do valor pela taxa. O limite diário ampliado em
viagem (RN-010) também: é arredondado do mesmo modo antes de ser usado.
**Origem:** não previsto na política (AMB-016)
**Aceite:** `33.333` vira R$ 33,33; `33.335` vira R$ 33,34; `0.005` vira R$ 0,01 (a regra "metade
para o centavo par" daria R$ 0,00); `-45.005` vira R$ −45,01; 0,01 USD × 5,50 = 0,055 vira R$ 0,06; 22,00 EUR × 5,93 vira R$ 130,46; limite de R$ 30,01 ampliado em 50% (45,015) vira R$ 45,02.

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

**Regra:** despesa com valor (em BRL, já convertido) zero ou negativo é `ignorado`, paga R$ 0,00, não altera totais nem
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

**Regra:** categoria que não é da política aplicada (RN-013), ou que tem nela limite 0,00, é recusada
integralmente (`CATEGORIA_NAO_REEMBOLSAVEL`, `recusado`, nunca `parcial`). A hospedagem recusada por limite
zero ainda comprova viagem (RN-009).
**Origem:** política do RH, item 9; política v4, observações do financeiro (AMB-026)
**Aceite:** `d-005` (`coworking`, R$ 89,00) paga R$ 0,00; hospedagem em `CC-ENG-PLATAFORMA` (limite 0,00)
sai `recusado`, `CATEGORIA_NAO_REEMBOLSAVEL`, e seus dias são de viagem; `representacao` em centro de custo
que não a define (f-003) é recusada.

### RN-006 — Duplicatas

**Regra:** são duplicatas as despesas com mesma data, mesma categoria padronizada e mesmo
fornecedor, ambos padronizados como na RN-002 (a comparação não altera o texto do fornecedor), e
mesma moeda e mesmo valor original arredondado (RN-001; AMB-030). Despesa que a RN-003 ignora (valor em BRL, já
convertido, zero ou negativo) não participa desta detecção: não é mantida, não é cópia e não afeta as demais, ainda
que a chave seja igual (D-013, AMB-041). Mantém-se uma: a primeira na ordem da entrada que tenha nota fiscal ou,
se nenhuma tiver, a primeira. As demais são recusadas. A descrição não é comparada para decidir
se são cópias.

Na hospedagem, a escolha da mantida olha antes a quantidade de diárias (RN-008): mantém-se a
primeira cópia com quantidade válida e nota fiscal; se nenhuma tiver nota, a primeira com
quantidade válida; se nenhuma cópia tiver quantidade válida, vale a regra do parágrafo anterior.
A mantida é avaliada como tendo nota fiscal se qualquer cópia do grupo a tiver: a nota de uma
cópia recusada passa para a mantida, que conserva as diárias, o valor e o limite próprios.
**Origem:** política do RH, item 8 (AMB-011, AMB-012, AMB-024, AMB-030, AMB-041)
**Aceite:** `d-006` é paga (R$ 54,90); `d-007` é recusada citando `d-006`; duas despesas iguais,
uma com `ALIMENTACAO` e outra com `alimentacao`, ou com fornecedor `Bistro Central` e
`bistro-central`, também são duplicatas; 10,00 EUR e 10,00 USD no mesmo dia, categoria e fornecedor não são; 0,0004 USD (R$ 0,00, `ignorado`) e 0,004 USD (R$ 0,02) com a mesma data, categoria e fornecedor também não: a segunda é avaliada normalmente. Duas hospedagens iguais em data, fornecedor e valor,
a primeira com nota e `0 diarias`, a segunda sem nota e `2 pernoites`: a segunda é mantida e
avaliada com nota, e a primeira é recusada como duplicata citando a segunda.

### RN-007 — Nota fiscal

**Regra:** despesa com valor em BRL **maior que** o piso da política (`nota_fiscal_obrigatoria_acima_de`,
R$ 100,00 na v4) e sem nota fiscal é recusada integralmente. O valor considerado é o da despesa
individual, já convertido (RN-014), não a soma do dia. O acréscimo de viagem não altera este piso. Numa hospedagem duplicada vale a nota de qualquer cópia (RN-006).
**Origem:** política do RH, item 5 (AMB-004, AMB-005, AMB-030)
**Aceite:** sem nota, R$ 100,00 (`d-003`) segue para o limite; R$ 100,01 (`d-004`) paga R$ 0,00; 40,00 USD
sem nota, que valem R$ 220,00 a 5,50 (e-005), são recusados.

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
inclusive (check-in ao check-out). Só comprova viagem a hospedagem com valor positivo (em BRL, RN-014), data
dentro do período e da vigência da política (RN-015) e quantidade de diárias válida (RN-008); a falta de nota fiscal impede o
pagamento, mas não a comprovação. Entre hospedagens duplicadas, só a mantida (RN-006) comprova
viagem, com a quantidade de diárias dela.
**Origem:** política do RH, item 6 (AMB-006, AMB-007, AMB-009, AMB-018, AMB-023, AMB-034)
**Aceite:** `d-010` (14/07, 2 diárias) torna 14, 15 e 16/07 dias de viagem; 17/07 não é.

### RN-010 — Limites diários

**Regra:** nas categorias de periodicidade `dia` da política aplicada (RN-013), o limite é por data e por
categoria, somando todas as despesas daquele dia. Em dia de viagem (RN-009), o limite de toda categoria de
periodicidade `dia` (alimentação, transporte urbano, `representacao`...) é ampliado pelo
`acrescimo_em_viagem_percentual` da política (50% na v4: R$ 60,00 viram R$ 90,00 e R$ 300,00 viram R$ 450,00;
AMB-027). O limite ampliado é `limite × (1 + percentual / 100)` **arredondado pela RN-001** (afastando-se de zero)
antes de ser usado, de sair em `limite_aplicado` e de aparecer na justificativa (AMB-038); assim todo valor pago é
múltiplo de centavo e o total é a soma exata dos itens. Com acréscimo `0` o limite não muda e a justificativa traz só o limite, sem o trecho "ampliado em
0% por viagem" (D-010, AMB-036); `em_viagem` continua verdadeiro. O limite da diária da hospedagem nunca é ampliado (RN-011). O limite é consumido na ordem da entrada: paga-se cada item até o que resta; o excedente é
cortado. Itens recusados ou ignorados por outra regra não consomem limite.
**Origem:** política do RH, itens 1, 2, 4 e 6; política v4 (AMB-001, AMB-002, AMB-003, AMB-008, AMB-027, AMB-038)
**Aceite:** com o `padrao`, em 03/07, `d-001` (R$ 72,50) paga R$ 60,00 e `d-002` (R$ 38,00) paga R$ 0,00;
em `CC-COMERCIAL`, alimentação de R$ 95,00 em dia de viagem paga R$ 95,00 (limite R$ 135,00) e
representação de R$ 340,00 paga R$ 300,00; com acréscimo `0`, alimentação de R$ 50,00 em dia de viagem
paga R$ 50,00, `limite_aplicado` R$ 60,00 e justificativa `Limite diário de alimentação é R$ 60,00; valor
dentro do limite.`; com limite de R$ 30,01 e acréscimo de 50%, alimentação de R$ 50,00 em dia de viagem paga
R$ 45,02 (45,015 arredondado), com `limite_aplicado` R$ 45,02; com limite de R$ 60,00 e acréscimo de 33,33%, o
limite ampliado é R$ 80,00 (79,998 arredondado).

### RN-011 — Limite de hospedagem

**Regra:** cada despesa de hospedagem tem limite igual ao limite da diária da política aplicada
(RN-013; R$ 250,00 no `padrao`) × quantidade de diárias (RN-008); o excedente é cortado. A viagem **não**
amplia este limite. Despesas de hospedagem não dividem limite entre si. O `limite_aplicado` do item é o
limite total, limite da diária × diárias.
**Origem:** política do RH, itens 3 e 4; política v4 (AMB-003, AMB-008, AMB-010, AMB-021)
**Aceite:** com o `padrao`, `d-010` (R$ 480,00, 2 diárias) paga R$ 480,00 e tem `limite_aplicado` R$ 500,00;
R$ 600,00 com 2 diárias paga R$ 500,00; check-in em 30/07, 5 diárias e R$ 1.250,00 com nota,
num período que termina em 31/07, paga R$ 1.250,00; em `CC-COMERCIAL`, R$ 1.200,00 com 3 noites (e-007)
paga R$ 1.200,00 e tem `limite_aplicado` R$ 1.200,00.

### RN-012 — Solicitação inválida

**Regra:** se faltar campo obrigatório, houver tipo ou data inválidos, `inicio` posterior a
`fim`, `id` de despesa vazio (ou só com espaços) ou repetido, ou `moeda` presente mas vazia ou que não seja de três
letras (nula vale `BRL`, AMB-033), nada é calculado: o sistema informa o problema, termina com falha
(código 1) e não grava o resultado. O mesmo vale para `periodo.competencia` que não seja `AAAA-MM` (quatro
dígitos, hífen, mês `01` a `12`; AMB-042), para `valor`, taxa, limite, piso, percentual ou data fora das faixas da
seção 4.1.3 (inclusive número que não cabe em `decimal`; AMB-039) e para qualquer outra falha ao ler ou calcular: o
sistema nunca termina com exceção não tratada nem _stack trace_, só com a mensagem em `stderr` e código 1. Os
demais campos de texto podem ser vazios.

O mesmo vale para os arquivos de política e de câmbio (seção 4.1): ilegíveis; campo obrigatório ausente; tipo
ou data inválidos; `moeda_base` diferente de `BRL`; limite negativo; periodicidade que não seja `dia`, ou que
não seja `diaria` na hospedagem; acréscimo negativo, limite, piso, percentual ou taxa com mais de duas casas decimais (zeros à direita não contam: `5.930`
vale `5.93`), taxa menor ou igual a zero, nome de categoria ou de centro de custo que vira vazio ao ser padronizado
(RN-002) ou que repete outro já padronizado (AMB-040); a mensagem cita o campo e começa pelo rótulo do arquivo
(`Política inválida:`, `Câmbio inválido:`, `Solicitação inválida:`; seção 4). Falta de `--politica`
ou de `--cambio` é uso incorreto: código 2 e as mensagens `POLITICA_NAO_INFORMADA` e `CAMBIO_NAO_INFORMADO`
(AMB-031); `--output` igual a um dos arquivos de entrada também: código 2 e `SAIDA_IGUAL_A_ENTRADA` (seção 4,
AMB-044).
**Origem:** não previsto na política; envelope, item A (AMB-031, AMB-033, AMB-039 a AMB-042, AMB-044)
**Aceite:** entrada com uma despesa sem `valor` não gera resultado e a mensagem cita o campo;
despesa com `id: ""` também rejeita; com `fornecedor: ""` é processada; `moeda: ""` e `moeda: "EURO"`
rejeitam; `moeda` ausente ou nula vale `BRL`; política com limite negativo rejeita; política com
`acrescimo_em_viagem_percentual` 12.345, limite 60.001, piso 100.005 e câmbio com taxa 5.931 rejeitam, citando o
campo; com 12.5, 60.00 e 5.9, não; `valor` 1000000000000.01, `acrescimo_em_viagem_percentual` 1000.01 e data
`2101-01-01` rejeitam; `competencia` `2026-13`, `2026-7` e `julho/2026` rejeitam, e `2026-06` com período de
julho não; categoria `"---"` na política rejeita; sem `--politica`, código 2 e `POLITICA_NAO_INFORMADA`; com
`--output` igual a `--input`, código 2 e `SAIDA_IGUAL_A_ENTRADA`.

### RN-013 — Política aplicada

**Regra:** a política aplicada à solicitação é montada categoria a categoria a partir do arquivo de política.
Para cada categoria, vale a entrada do centro de custo do colaborador, se a tabela dele a traz; senão, a do
`padrao`; se nenhuma das duas a traz, a categoria não é da política (RN-005). Centro de custo sem entrada na
tabela usa só o `padrao`. O centro de custo é comparado como texto padronizado (RN-002); a saída traz o nome
como foi informado. Limite 0,00 torna a categoria não reembolsável (RN-005). O piso da nota fiscal e o
acréscimo de viagem são os do arquivo, iguais para todos. A saída informa a política aplicada: versão,
vigência, centro de custo, origem e, por categoria, o limite, a periodicidade e de onde veio (seção 4.2).
**Origem:** envelope, item A (AMB-025)
**Aceite:** `CC-COMERCIAL` tem alimentação R$ 90,00 e `representacao` R$ 300,00, ambas com origem
`centro_custo`; `CC-SUPORTE-N2`, sem entrada, tem alimentação R$ 60,00 (`padrao`) e não tem `representacao`;
`CC-ADM` tem alimentação R$ 45,00 (`centro_custo`) e hospedagem R$ 250,00 (`padrao`); `cc-comercial` é o mesmo
centro de custo que `CC-COMERCIAL`.

### RN-014 — Moeda e câmbio

**Regra:** despesa com `moeda` diferente de `BRL` (ausente ou nula vale `BRL`; maiúsculas e minúsculas não
importam) é convertida para reais antes de qualquer outra regra: valor × taxa da moeda na data da despesa
(na hospedagem, a do check-in, uma só para todas as diárias). A taxa é a da tabela de câmbio no próprio dia,
se há cotação dessa moeda nele; senão, a do dia anterior mais próximo que tenha cotação dela, **sem limite de
dias** de antiguidade (AMB-043). Sem cotação
nem no dia nem antes (inclusive moeda que não está na tabela), o item é recusado (`MOEDA_SEM_TAXA`), com
`valor_solicitado` nulo, e não entra nos totais. Todas as regras seguintes e a saída usam o valor em BRL; a
saída traz também a moeda, o valor original, a taxa e a data dela (seção 4.2). Despesa em `BRL` não é
convertida.
**Origem:** envelope, item B (AMB-028, AMB-029, AMB-030, AMB-043)
**Aceite:** 22,00 EUR em 14/07 (taxa 5,93 do próprio dia) valem R$ 130,46; 30,00 EUR em 18/07, sábado sem
cotação, usam a de 17/07 (5,96) e valem R$ 178,80, com `data_taxa` 2026-07-17; 55,00 GBP (moeda fora da
tabela) saem `recusado`, `MOEDA_SEM_TAXA`; 10,00 USD em 10/07, antes da primeira cotação, também; despesa em 31/07 cuja última cotação é de 01/01
(211 dias antes) usa essa cotação, com `data_taxa` 2026-01-01.

### RN-015 — Vigência da política

**Regra:** a política tem uma data de `vigencia`. Despesa com data anterior a ela (na hospedagem, a do
check-in) é recusada integralmente (`LANCAMENTO_FORA_DA_POLITICA_VIGENTE`); com data igual ou posterior, é
processada pelas regras normais. Não há data de fim. Hospedagem recusada por esta regra não comprova viagem.
**Origem:** envelope, item A (AMB-032)
**Aceite:** com vigência em 01/07 e período de 01/06 a 31/07, despesa de 30/06 é recusada e a de 01/07 é
processada.

---

## 6. Ambiguidades identificadas e decisões

**Origem da decisão:** _Decidida_ = escolhida por mim; _A revisar_ = proposta do agente ainda
não confirmada. Em 2026-12-22 o autor revisou todas as propostas pendentes, e nenhuma ficou como _A revisar_.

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
**Decisão:** os limites diários (periodicidade `dia`); o da hospedagem não (AMB-027 estende aos diários da política v4).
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
**Regra afetada:** RN-001 · _Decidida_ (para percentual e taxa, ver AMB-035)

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

### AMB-025 — Qual política vale para o centro de custo

**Texto original do RH:** "Alguns centros de custo não têm entrada na tabela. Nesse caso, aplica-se a política padrão."
**O que não está claro:** (a) centro de custo conhecido que omite uma categoria (`CC-ADM` sem hospedagem) usa
o padrão ou não reembolsa a categoria? (b) o centro de custo `representacao` do `CC-COMERCIAL` vale para quem
não o define? (c) `cc-comercial` é o mesmo que `CC-COMERCIAL`? (d) como saber qual política foi usada?
**Decisão:** (a) cai no padrão, categoria a categoria; (b) não: categoria que nem o centro de custo nem o
padrão trazem não é da política; (c) sim, comparados como texto padronizado (RN-002); (d) a saída traz a
política aplicada, com a origem de cada limite (seção 4.2).
**Justificativa:** o financeiro escreveu `0.00` explícito para proibir a hospedagem de `CC-ENG-PLATAFORMA`, o
que só faz sentido se omitir não proibisse. O limite de `representacao` do Comercial não pode vazar para
outro centro de custo.
**Regra afetada:** RN-013 · _Decidida_ (a revisão do RH está na seção 10)

### AMB-026 — Limite zero

**Texto original do RH:** "`CC-ENG-PLATAFORMA` não reembolsa `hospedagem` de forma alguma."
**O que não está claro:** o arquivo traz `limite: 0.00`; vira `parcial` com R$ 0,00, `LIMITE_ESGOTADO`, ou
recusa a categoria? E a hospedagem ainda comprova viagem?
**Decisão:** limite 0,00 torna a categoria não reembolsável: `recusado`, `CATEGORIA_NAO_REEMBOLSAVEL`, com
modelo próprio de justificativa. A hospedagem continua comprovando viagem (RN-009).
**Justificativa:** "não reembolsa de forma alguma" é recusa, não corte de excedente. A estadia aconteceu
(AMB-009) e os dias de viagem valem para a alimentação e o transporte.
**Regra afetada:** RN-005, RN-009 · _Decidida_ (o modelo da justificativa; revisada em 2026-12-22)

### AMB-027 — Viagem amplia a representação

**Texto original do RH:** "`CC-COMERCIAL` tem uma categoria nova, `representacao`... R$ 300 por dia."
**O que não está claro:** o acréscimo de viagem (50%) vale para a categoria nova?
**Decisão:** sim. Todo limite de periodicidade `dia` é ampliado em dia de viagem (alimentação, transporte urbano,
`representacao` e qualquer categoria diária futura); a hospedagem, de periodicidade `diaria`, nunca (AMB-008).
O percentual vem do arquivo. A versão 2.0 não ampliava a `representacao` (revisto em D-009).
**Justificativa:** decisão do autor, ao reler o requisito: "limites ampliados em 50%" vale para os limites
diários; usar a periodicidade do arquivo evita uma lista de categorias no código.
**Regra afetada:** RN-010 · _Decidida_ (que toda categoria `dia` amplia, e não só as três conhecidas; revisada em 2026-12-22)

### AMB-028 — Qual taxa vale em cada dia

**Texto original do RH:** "A conversão usa a taxa da data da despesa, não a taxa de hoje."
**O que não está claro:** a tabela só tem dias úteis bancários (18/07, sábado, não tem cotação). Que taxa usar?
**Decisão:** a do próprio dia, se houver cotação da moeda nele; senão, a última cotação anterior dela. A data
da cotação usada vai para a saída (`data_taxa`).
**Justificativa:** é a convenção da PTAX, e recusar a despesa puniria quem gastou em fim de semana ou feriado.
Não há calendário no sistema (seção 3): a data vem da tabela.
**Regra afetada:** RN-014 · _Decidida_

### AMB-029 — Moeda sem taxa

**Texto original do RH:** "As taxas estão em `cambio.json`."
**O que não está claro:** GBP (e-006) não está na tabela; e uma despesa anterior à primeira cotação?
**Decisão:** o item é recusado (`MOEDA_SEM_TAXA`), `valor_solicitado` nulo e fora dos totais; a solicitação segue.
**Justificativa:** o mesmo raciocínio da AMB-023: rejeitar a solicitação inteira puniria as outras despesas.
**Regra afetada:** RN-014 · _Decidida_ (o item fora dos totais; revisada em 2026-12-22)

### AMB-030 — Em que valor avaliar nota, limite e duplicata

**Texto original do RH:** "Uma despesa em EUR é convertida antes de ser comparada ao limite."
**O que não está claro:** o piso da nota fiscal e a duplicata usam o valor original ou o convertido? A
hospedagem converte por diária ou de uma vez? Qual arredondamento?
**Decisão:** limite e piso da nota usam o valor em BRL; a conversão é de uma vez, na data do check-in, e
arredonda uma só vez (RN-001). Duplicata exige mesma moeda e mesmo valor original.
**Justificativa:** 40,00 USD sem nota valem R$ 220,00 e passam do piso. Duas despesas em moedas diferentes
não são cópias, mesmo que valham o mesmo em reais.
**Regra afetada:** RN-001, RN-006, RN-007, RN-014 · _Decidida_

### AMB-031 — Política e câmbio são obrigatórios

**Texto original do RH:** "O motor precisa ler a política de fora, não de dentro do código."
**O que não está claro:** sem `--politica` o sistema usa uma política embutida ou falha?
**Decisão:** falha: `--politica` e `--cambio` são obrigatórios; as mensagens são `POLITICA_NAO_INFORMADA` e
`CAMBIO_NAO_INFORMADO`, com código 2. Arquivo ilegível ou inválido: código 1 e sem resultado.
**Justificativa:** uma política embutida seria a segunda fonte, que pode divergir da vigente.
**Regra afetada:** RN-012 · _Decidida_ (`CAMBIO_NAO_INFORMADO` e o código 2; revisada em 2026-12-22)

**Nota (D-012):** não existe "política v3" embutida. O texto original do RH (a "política v3", citado entre aspas
nas AMBs) é o requisito de origem; no sistema ele é só a seção `padrao` de um arquivo, e `--politica` é sempre
obrigatório.

### AMB-032 — Vigência da política

**Texto original do RH:** "Vigência imediata, retroativa à competência atual." (arquivo: `vigencia: 2026-07-01`)
**O que não está claro:** a data da despesa antes da vigência usa qual política?
**Decisão:** despesa anterior à vigência é recusada (`LANCAMENTO_FORA_DA_POLITICA_VIGENTE`); a partir dela, regras
normais. Sem data de fim. A regra vem logo depois do período (seção 8).
**Justificativa:** só há uma política no arquivo; aplicá-la a datas anteriores seria supor que valia.
**Regra afetada:** RN-015 · _Decidida_ (o nome do motivo sem acento e a posição na ordem; revisada em 2026-12-22)

### AMB-033 — Moeda ausente ou mal escrita

**Texto original do RH:** "Quando ausente, assume-se `BRL`."
**O que não está claro:** `moeda: null`, `""` ou `"EURO"`?
**Decisão:** ausente vale `BRL`; nula também; vazia ou fora de três letras rejeita a solicitação (RN-012).
**Justificativa:** campo não informado é padrão BRL; texto inválido é erro de digitação, não moeda.
**Regra afetada:** RN-012, RN-014 · _Decidida_ (nulo e vazio; revisada em 2026-12-22)

### AMB-034 — Hospedagem sem taxa comprova viagem

**Texto original do RH:** "Colaborador em viagem tem limites ampliados em 50%." (política v3, item 6)
**O que não está claro:** hospedagem em moeda sem cotação não tem valor em BRL; comprova viagem?
**Decisão:** não: o valor em BRL é desconhecido e a RN-009 exige valor positivo.
**Justificativa:** consequência direta de a conversão vir antes de tudo (RN-014).
**Regra afetada:** RN-009, RN-014 · _Decidida_ (revisada em 2026-12-22)

### AMB-035 — Percentual e taxa com duas casas decimais

**Texto original do RH:** a política não menciona precisão de taxas e percentuais.
**O que não está claro:** o acréscimo (`12.345`) e a taxa de câmbio (`5.9314`) aceitam quantas casas? Como saem
na justificativa e na saída?
**Decisão:** no máximo duas, como os valores monetários. Arquivo de política ou de câmbio com percentual ou taxa
com mais de duas casas é inválido (RN-012; zeros à direita não contam). `taxa_cambio` sai com duas casas; o
`{percentual}` da justificativa tem até duas, com vírgula e sem zeros à direita (`50%`, `12,5%`, `12,25%`).
**Justificativa:** decisão do autor: "só trabalhar com 2 casas decimais". Evita arredondar a entrada da taxa e
garante que o valor exibido é o usado na conta.
**Regra afetada:** RN-001, RN-012, RN-014 · _Decidida_

### AMB-036 — Acréscimo de viagem zero

**Texto original do RH:** "Colaborador em viagem tem limites ampliados em 50%." (política v3, item 6)
**O que não está claro:** com `acrescimo_em_viagem_percentual` `0`, a justificativa diz "ampliado em 0%"?
**Decisão:** não: o trecho é omitido e o texto traz só o limite. O limite, o `em_viagem` e o `limite_aplicado`
não mudam.
**Justificativa:** decisão do autor: dizer que o limite foi ampliado em 0% é ruído e confunde o leitor.
**Regra afetada:** RN-010, seção 4.3 · _Decidida_

### AMB-037 — Ordem de leitura dos arquivos

**Texto original do RH:** "O motor precisa ler a política de fora, não de dentro do código."
**O que não está claro:** se política, câmbio e solicitação estão inválidos, qual erro aparece?
**Decisão:** a ordem é política, câmbio, solicitação; o primeiro erro encontrado é o informado. Antes dela vêm as
opções: uso incorreto (código 2), na ordem `--input`, `--output`, `--politica`, `--cambio` para a opção ausente, e
depois `--output` igual a um arquivo de entrada (`SAIDA_IGUAL_A_ENTRADA`). A mensagem de erro de entrada traz o
rótulo do arquivo (`Política inválida:`, `Câmbio inválido:`, `Solicitação inválida:`); a forma `--opcao=valor` não é
suportada (AMB-044).
**Justificativa:** decisão do autor: aceita a ordem já implementada; é determinística e a política é o que
define o restante.
**Regra afetada:** RN-012 · _Decidida_ (os rótulos, a ordem das opções e `SAIDA_IGUAL_A_ENTRADA`; revisada em 2026-12-22)

### AMB-038 — Limite ampliado em viagem tem centavos exatos

**Texto original do RH:** "Colaborador em viagem tem limites ampliados em 50%."
**O que não está claro:** com limite `30.01` e acréscimo de 50% (ou percentual `33.33`), o limite ampliado tem mais
de duas casas (45,015; 79,998). Ele é usado assim, ou arredondado? E o limite e o piso do arquivo têm quantas casas?
**Decisão:** o limite ampliado é arredondado pela RN-001 antes de ser usado, de sair em `limite_aplicado` e de
aparecer na justificativa (30,01 a 50% vale R$ 45,02; 60,00 a 33,33% vale R$ 80,00). `limite` e
`nota_fiscal_obrigatoria_acima_de` têm no máximo duas casas, como o percentual e a taxa (AMB-035); mais que isso
invalida o arquivo.
**Justificativa:** sem isso o item pagaria 45,015 e `total_reembolsavel` deixaria de ser a soma exata dos itens
(seção 9); o valor mostrado na justificativa também não seria o usado na conta.
**Regra afetada:** RN-001, RN-010, RN-012 · _Decidida_ (D-013)

### AMB-039 — Estouro numérico e de data

**Texto original do RH:** a política não menciona limites de valor ou de data.
**O que não está claro:** o que fazer com `valor` de 10²⁸, taxa de 10²⁰ ou data em `9999-12-31`, que estouram a conta
ou o cálculo dos dias de viagem.
**Decisão:** os arquivos têm faixas de valor e de data (seção 4.1.3); fora delas, o arquivo é inválido (RN-012,
código 1, citando o campo). Qualquer falha inesperada também sai com código 1 e mensagem, nunca com exceção.
**Justificativa:** dentro das faixas toda conta, inclusive o total, cabe em `decimal` e em `DateOnly`; não há como
pagar R$ 10¹² por um item de reembolso de despesa corporativa. As datas só de 1900 a 2100 porque
`0001..9998` ainda deixaria `data + diárias` estourar em um período longo. Os valores das faixas foram
escolhidos pelo agente, não pelo RH.
**Regra afetada:** RN-012 · _Decidida_ (que o estouro é erro de entrada, D-013; os valores das faixas; revisada em 2026-12-22)

### AMB-040 — Nome de categoria ou de centro de custo que vira vazio na política

**Texto original do RH:** "Categorias fora da política não são reembolsáveis."
**O que não está claro:** a chave `"---"` ou `"!!!"` do arquivo de política padroniza para texto vazio (RN-002); duas
chaves também podem ficar iguais depois de padronizadas. O que vale?
**Decisão:** o arquivo é inválido (RN-012), citando o campo. A categoria vazia de **despesa** continua sendo
categoria fora da política, e não erro (RN-005): quem lança é o colaborador, quem escreve a política é o financeiro.
**Justificativa:** chave vazia no arquivo é erro do financeiro e criaria uma "categoria" que bateria com toda
despesa de categoria vazia; chaves repetidas depois de padronizadas já eram recusadas pelo código, e passam a
estar na spec.
**Regra afetada:** RN-002, RN-005, RN-012 · _Decidida_ (D-013)

### AMB-041 — Despesa ignorada na detecção de duplicata

**Texto original do RH:** "Duplicatas devem ser tratadas."
**O que não está claro:** 0,0004 USD e 0,004 USD, no mesmo dia, categoria e fornecedor, têm o mesmo valor original
arredondado (R$ 0,00 em ambos, RN-001) e seriam duplicatas; mas convertidas valem R$ 0,00 (`ignorado`, RN-003) e
R$ 0,02. Se a primeira fosse a mantida, a despesa válida sairia recusada por `DUPLICATA`.
**Decisão:** despesa que a RN-003 ignora não entra na detecção de duplicata: nem como mantida, nem como cópia. A
chave continua usando o valor original arredondado (D-007, AMB-030); a conversão continua arredondando uma só vez,
sobre o valor bruto × taxa.
**Justificativa:** um item que não vale nada não pode eliminar um item que vale; e mudar a chave (para o valor em
BRL) reabriria a AMB-030 sem necessidade.
**Regra afetada:** RN-003, RN-006 · _Decidida_ (D-013)

### AMB-042 — Formato da competência

**Texto original do RH:** "Despesas devem ser lançadas dentro do período de competência."
**O que não está claro:** `periodo.competencia` aceita qualquer texto? Precisa coincidir com `inicio` e `fim`?
**Decisão:** deve ser `AAAA-MM`, com mês de `01` a `12`; senão a solicitação é inválida (RN-012). Não precisa
coincidir com `inicio` e `fim`, que são os que valem (RN-004): `competencia` é rótulo, copiado para a saída.
**Justificativa:** a entrada declara o formato (seção 4.1); aceitar texto livre deixaria um campo de saída sem
significado. Cruzar com o período seria regra nova, e o período pode legitimamente atravessar o mês.
**Regra afetada:** RN-012 · _Decidida_ (D-013)

### AMB-043 — Antiguidade da taxa de câmbio

**Texto original do RH:** "A conversão usa a taxa da data da despesa, não a taxa de hoje."
**O que não está claro:** a última cotação anterior vale por quantos dias? Uma cotação de 6 meses atrás serve?
**Decisão:** sem limite de dias: vale a última cotação anterior da moeda, por mais antiga que seja. A `data_taxa`
na saída é o registro para auditoria. É decisão consciente, não omissão.
**Justificativa:** o RH não deu prazo, e inventar um recusaria despesas legítimas em moeda de pouca cotação. A saída
já mostra a data usada, e quem revisa vê a distância.
**Regra afetada:** RN-014 · _Decidida_ (D-013; o prazo máximo, se o RH quiser, está na seção 10)

### AMB-044 — Detalhes da linha de comando

**Texto original do RH:** "O motor precisa ler a política de fora, não de dentro do código."
**O que não está claro:** (a) `--output` pode ser o mesmo arquivo de uma entrada? (b) como o leitor sabe de qual
arquivo é o erro? (c) `--input=x` vale? (d) quando faltam várias opções, qual é informada?
**Decisão:** (a) não: uso incorreto, código 2, `SAIDA_IGUAL_A_ENTRADA`, antes de ler qualquer coisa; (b) a mensagem
começa por `Política inválida:`, `Câmbio inválido:` ou `Solicitação inválida:`; (c) não: opção desconhecida, código 2;
(d) a primeira que falta, na ordem `--input`, `--output`, `--politica`, `--cambio` (é o que o sistema já fazia).
**Justificativa:** gravar o resultado por cima da política ou do câmbio destruiria o dado de origem, e a gravação
segura (DT-005) não protege disso. Sem rótulo, quem tem três arquivos não sabe qual corrigir.
**Regra afetada:** seção 4, RN-012 · _Decidida_ (D-013; os rótulos e `SAIDA_IGUAL_A_ENTRADA`; revisada em 2026-12-22)

---

## 7. Casos de borda

| Caso                                      | Entrada                                                                   | Comportamento esperado                                                                     | Regra          |
| ----------------------------------------- | ------------------------------------------------------------------------- | ------------------------------------------------------------------------------------------ | -------------- |
| Nota no limite exato                      | R$ 100,00 sem nota                                                        | Não exige nota; segue para o limite                                                        | RN-007         |
| Nota 1 centavo acima                      | R$ 100,01 sem nota                                                        | `recusado`, `SEM_NOTA_FISCAL`                                                              | RN-007         |
| Arredondamento cruza a fronteira          | R$ 100,004 sem nota                                                       | Vira R$ 100,00; não exige nota                                                             | RN-001, RN-007 |
| Valor exatamente no limite                | alimentação R$ 60,00                                                      | `aprovado`                                                                                 | RN-010         |
| Vários itens no dia                       | R$ 40 + R$ 30 de alimentação                                              | R$ 40 aprovado; R$ 20 `parcial`                                                            | RN-010         |
| Recusado não consome limite               | item sem nota de R$ 100,01 antes de item de R$ 50 (transporte)            | O de R$ 50 é `aprovado`                                                                    | RN-007, RN-010 |
| Dia do check-out                          | alimentação R$ 90 em D+N                                                  | `aprovado` (em viagem)                                                                     | RN-009, RN-010 |
| Hospedagem sem nota                       | `d-013` + alimentação no mesmo dia                                        | Hospedagem recusada; alimentação com limite de R$ 90                                       | RN-007, RN-009 |
| Hospedagem antes do período               | check-in antes de `inicio`, diárias dentro dele                           | Recusada; não comprova viagem                                                              | RN-004, RN-009 |
| Primeira cópia sem nota                   | cópia sem nota seguida de cópia com nota                                  | A com nota é mantida                                                                       | RN-006         |
| Hospedagens duplicadas                    | "2 diarias" (mantida) e cópia com "5 pernoites"                           | Viagem cobre só D a D+2                                                                    | RN-006, RN-009 |
| Diárias acima do período                  | "99999999 diarias", R$ 300,00 com nota                                    | `recusado`, `DIARIAS_INVALIDAS`; não comprova viagem                                       | RN-008, RN-009 |
| Diárias escritas de outro jeito           | "2diarias", "3 pernoites", "1,5 diarias", "2 diariamente", "4 noites"     | 2, 3, 1, 2 e 4 diárias, respectivamente                                                    | RN-008         |
| Descrição sem quantidade de diárias       | "Hotel", R$ 300,00 com nota                                               | 1 diária: `parcial`, R$ 250,00                                                             | RN-008, RN-011 |
| Diárias zero ou negativas                 | "0 diarias" e "Hotel -2 diarias", R$ 300,00 com nota                      | `recusado`, `DIARIAS_INVALIDAS`; não comprova viagem                                       | RN-008, RN-009 |
| Zero ao lado de uma quantidade válida     | "0 diarias e 2 pernoites", R$ 400,00 com nota                             | 2 diárias: `aprovado`, R$ 400,00; comprova viagem                                          | RN-008, RN-009 |
| Várias quantidades na descrição           | "2 pernoites e 3 diarias", R$ 700,00 com nota                             | 3 diárias (a maior): `aprovado`, `limite_aplicado` R$ 750,00                               | RN-008, RN-011 |
| Quantidade absurda ao lado de uma válida  | "99999999 diarias e 2 pernoites", R$ 400,00 com nota                      | 2 diárias: `aprovado`, R$ 400,00                                                           | RN-008         |
| Cópia com nota e diárias inválidas        | `d-a` com nota e "0 diarias"; `d-b` sem nota e "2 pernoites"; iguais      | `d-b` mantida, com a nota de `d-a`; `d-a` `DUPLICATA` de `d-b`                             | RN-006, RN-007 |
| Hospedagem sem nota e sem diárias válidas | R$ 300,00 sem nota, "0 diarias"                                           | `recusado`, `SEM_NOTA_FISCAL` (a nota vem antes)                                           | RN-007, RN-008 |
| Hospedagem termina após o período         | check-in 30/07, "5 diarias", R$ 1.250,00 com nota, período até 31/07      | `aprovado`, R$ 1.250,00, `limite_aplicado` R$ 1.250,00                                     | RN-004, RN-011 |
| Categoria com separador                   | `Transporte-Urbano` e `transporte urbano`                                 | Ambas viram `transporte_urbano`                                                            | RN-002         |
| Categoria sem separador                   | `transporteurbano`                                                        | `recusado`, `CATEGORIA_NAO_REEMBOLSAVEL`                                                   | RN-002, RN-005 |
| Categoria vazia                           | `categoria: ""`                                                           | `recusado`, `CATEGORIA_NAO_REEMBOLSAVEL`; solicitação aceita                               | RN-005, RN-012 |
| Duplicata com grafia diferente            | `ALIMENTACAO` e `alimentacao`, mesmo dia, fornecedor e valor              | A segunda é `recusado`, `DUPLICATA`                                                        | RN-002, RN-006 |
| Três cópias                               | três despesas iguais                                                      | Uma paga; as outras duas citam a mesma mantida                                             | RN-006         |
| Taxa do próprio dia                       | 22,00 EUR em 14/07 (taxa 5,93)                                            | R$ 130,46; `data_taxa` 2026-07-14                                                          | RN-014         |
| Dia sem cotação                           | 30,00 EUR em 18/07, sábado (última cotação: 17/07, 5,96)                  | R$ 178,80; `data_taxa` 2026-07-17                                                          | RN-014         |
| Moeda fora da tabela                      | 55,00 GBP                                                                 | `recusado`, `MOEDA_SEM_TAXA`; `valor_solicitado` nulo; fora dos totais                     | RN-014         |
| Data antes da primeira cotação            | 10,00 USD em 10/07                                                        | `recusado`, `MOEDA_SEM_TAXA`                                                               | RN-014         |
| Moeda ausente, nula ou em minúsculas      | sem `moeda`; `moeda: null`; `moeda: "eur"`                                | `BRL`, `BRL` e `EUR`                                                                       | RN-012, RN-014 |
| Moeda inválida                            | `moeda: ""` ou `moeda: "EURO"`                                            | Solicitação rejeitada                                                                      | RN-012         |
| Conversão cruza o piso da nota            | 40,00 USD sem nota (R$ 220,00)                                            | `recusado`, `SEM_NOTA_FISCAL`                                                              | RN-007, RN-014 |
| Arredondamento da conversão               | 0,01 USD a 5,50                                                           | R$ 0,06                                                                                    | RN-001, RN-014 |
| Mesmo valor, moedas diferentes            | 10,00 EUR e 10,00 USD, mesmo dia, categoria e fornecedor                  | Não são duplicatas                                                                         | RN-006         |
| Centro de custo sem entrada               | `CC-SUPORTE-N2`                                                           | Política `padrao`; `origem` `padrao` na saída                                              | RN-013         |
| Centro de custo escrito em minúsculas     | `cc-comercial`                                                            | Política de `CC-COMERCIAL`; a saída traz `cc-comercial`                                    | RN-013         |
| Categoria omitida no centro de custo      | hospedagem em `CC-ADM`                                                    | Limite R$ 250,00 do `padrao`; `origem` `padrao`                                            | RN-013         |
| Categoria nova fora do centro de custo    | `representacao` em `CC-SUPORTE-N2`                                        | `recusado`, `CATEGORIA_NAO_REEMBOLSAVEL`                                                   | RN-005, RN-013 |
| Limite zero                               | hospedagem em `CC-ENG-PLATAFORMA`, com nota                               | `recusado`, `CATEGORIA_NAO_REEMBOLSAVEL`; comprova viagem                                  | RN-005, RN-009 |
| Representação é ampliada em viagem        | `representacao` R$ 340,00 em dia de viagem, `CC-COMERCIAL`                | `aprovado`, R$ 340,00; `limite_aplicado` R$ 450,00                                         | RN-010         |
| Acréscimo de viagem zero                  | `acrescimo_em_viagem_percentual` 0, alimentação R$ 50,00 em dia de viagem | `aprovado`; justificativa só com `R$ 60,00`, sem "ampliado em"                             | RN-010         |
| Acréscimo fracionário                     | `acrescimo_em_viagem_percentual` 12.5, em dia de viagem                   | Justificativa traz `(ampliado em 12,5% por viagem)`                                        | RN-010         |
| Percentual com três casas                 | `acrescimo_em_viagem_percentual` 12.345 no arquivo de política            | Código 1; a mensagem cita o campo; sem resultado                                           | RN-012         |
| Taxa com três casas                       | taxa `5.931` no arquivo de câmbio                                         | Código 1; a mensagem cita o campo; sem resultado                                           | RN-012         |
| Taxa com uma casa                         | taxa `5.9` em despesa em moeda estrangeira                                | Aceita; `taxa_cambio` sai `5.90`                                                           | RN-014         |
| Política e solicitação inválidas          | limite negativo na política e `id` vazio na solicitação                   | Código 1; só a mensagem da política                                                        | RN-012         |
| Despesa anterior à vigência               | vigência 01/07, despesa de 30/06 (período começa em 01/06)                | `recusado`, `LANCAMENTO_FORA_DA_POLITICA_VIGENTE`                                          | RN-015         |
| Despesa na data de vigência               | vigência 01/07, despesa de 01/07                                          | Processada pelas regras normais                                                            | RN-015         |
| Limite ampliado com meio centavo          | limite 30,01, acréscimo 50%, alimentação R$ 50,00 em dia de viagem        | `parcial`, R$ 45,02; `limite_aplicado` R$ 45,02; excedente R$ 4,98                         | RN-001, RN-010 |
| Percentual com duas casas                 | limite 60,00, acréscimo 33,33%, alimentação R$ 85,00 em dia de viagem     | `parcial`, R$ 80,00; `limite_aplicado` R$ 80,00 (79,998 arredondado)                       | RN-001, RN-010 |
| Limite com três casas                     | `limite` 60.001 (ou 60.000) no arquivo de política                        | 60.001: código 1, cita o campo; 60.000 vale 60.00                                          | RN-012         |
| Piso da nota com três casas               | `nota_fiscal_obrigatoria_acima_de` 100.005                                | Código 1; a mensagem cita o campo; sem resultado                                           | RN-012         |
| Valor acima do teto                       | `valor` 1000000000000.01 (e 1e30)                                         | Código 1, cita `despesas[n].valor`; 1000000000000.00 é aceito                              | RN-012         |
| Percentual e taxa acima do teto           | acréscimo 1000.01; taxa 1000000.01                                        | Código 1; a mensagem cita o campo; sem resultado                                           | RN-012         |
| Data fora da faixa                        | `periodo.fim` 2101-01-01; `vigencia` 1899-12-31; `data` 9999-12-31        | Código 1; a mensagem cita o campo; sem resultado                                           | RN-012         |
| Entrada patológica                        | JSON com aninhamento enorme, número fora do `decimal`, caminho inválido   | Código 1 e mensagem em `stderr`; sem exceção nem _stack trace_                             | RN-012         |
| Categoria da política que vira vazia      | chave `"---"` em `padrao`, em `centros_custo` ou dentro de um centro      | Código 1; a mensagem cita o campo; sem resultado                                           | RN-002, RN-012 |
| Categorias repetidas depois de padronizar | `Alimentação` e `alimentacao` em `padrao`; `CC-ADM` e `cc-adm`            | Código 1; a mensagem cita o campo; sem resultado                                           | RN-012         |
| Ignorada e duplicata                      | 0,0004 USD e 0,004 USD (taxa 5,50), mesmo dia, categoria e fornecedor     | Primeira `ignorado` (R$ 0,00); segunda `aprovado` (R$ 0,02), não cópia                     | RN-003, RN-006 |
| Ignorada igual a outra ignorada           | duas despesas de R$ 0,00, mesmo dia, categoria e fornecedor               | As duas `ignorado`; nenhuma `DUPLICATA`                                                    | RN-003, RN-006 |
| Competência com formato errado            | `competencia` `2026-13`, `2026-7`, `202607` ou `julho/2026`               | Solicitação rejeitada; a mensagem cita `periodo.competencia`                               | RN-012         |
| Competência diferente do período          | `competencia` `2026-06`, `inicio` 2026-07-01, `fim` 2026-07-31            | Aceita; vale o período; a saída copia `2026-06`                                            | RN-004, RN-012 |
| Cotação muito antiga                      | 10,00 USD em 31/07; última cotação de USD em 01/01 (211 dias antes)       | Converte com ela; `data_taxa` 2026-01-01                                                   | RN-014         |
| Saída igual à entrada                     | `--output` igual a `--input`, `--politica` ou `--cambio`                  | Código 2, `SAIDA_IGUAL_A_ENTRADA`; nada lido nem gravado                                   | RN-012         |
| Opção com `=`                             | `--input=despesas.json`                                                   | Código 2: opção desconhecida                                                               | RN-012         |
| Várias opções ausentes                    | sem `--output` e sem `--politica`                                         | Código 2; informa só `--output` (ordem: input, output, politica, cambio)                   | RN-012         |
| Arquivo inválido                          | política, câmbio ou solicitação ilegível ou inválida                      | Código 1; mensagem com `Política inválida:`, `Câmbio inválido:` ou `Solicitação inválida:` | RN-012         |
| Política não informada                    | sem `--politica`                                                          | Código 2, `POLITICA_NAO_INFORMADA`; sem resultado                                          | RN-012         |
| Câmbio não informado                      | sem `--cambio`                                                            | Código 2, `CAMBIO_NAO_INFORMADO`; sem resultado                                            | RN-012         |
| Política inválida                         | limite negativo no arquivo                                                | Código 1; sem resultado                                                                    | RN-012         |
| Valor que arredonda para zero             | R$ 0,004                                                                  | Vira R$ 0,00; `ignorado`                                                                   | RN-001, RN-003 |
| Texto vazio                               | `fornecedor: ""`                                                          | Processada normalmente                                                                     | RN-012         |
| `id` vazio                                | `id: ""`                                                                  | Solicitação rejeitada                                                                      | RN-012         |
| Valor zero                                | R$ 0,00                                                                   | `ignorado`                                                                                 | RN-003         |
| Lista vazia                               | `despesas: []`                                                            | Totais R$ 0,00 e `itens` vazio                                                             | RN-012         |
| `id` repetido                             | dois itens com o mesmo `id`                                               | Solicitação rejeitada                                                                      | RN-012         |

## 8. Ordem de aplicação das regras

Primeiro a solicitação, a política e o câmbio são validados (RN-012), a política aplicada é montada
(RN-013), os valores e categorias são padronizados (RN-001, RN-002) e os valores em moeda estrangeira são
convertidos (RN-014). As cópias (RN-006) são apuradas só entre as despesas que a RN-003 não ignora, isto é, que
não têm valor em BRL zero ou negativo (D-013). Os dias de viagem são apurados a partir das hospedagens que
comprovam viagem (RN-008, RN-009), já descartadas as cópias, independentemente da
posição delas na lista. Para escolher a mantida entre hospedagens duplicadas, a quantidade de
diárias de cada cópia (RN-008) é lida antes.

Depois cada despesa passa, nesta ordem, pelas regras abaixo. A primeira que a recusar ou
ignorar encerra a avaliação e define o `motivo`:

1. Moeda sem taxa (RN-014): sem o valor em BRL, nenhuma regra seguinte pode julgar a despesa
2. Valor não positivo (RN-003)
3. Fora do período (RN-004)
4. Fora da vigência da política (RN-015)
5. Categoria fora da política aplicada ou com limite zero (RN-005)
6. Duplicata (RN-006)
7. Nota fiscal (RN-007)
8. Quantidade de diárias inválida, só na hospedagem (RN-008)
9. Limite (RN-010 ou RN-011)

## 9. Critérios de aceite

O sistema está pronto quando:

- [x] Processar `exemplos/despesas-exemplo.json` com `exemplos/politica-padrao.json` produz o resultado da tabela 9.1
      (`Exemplo_ItensETotais_ConformeSecao9`, `Exemplo_PoliticaPadrao_TotalConformeTabela91`, `Cli_ExemploDaSpec_TotalReembolsavel81543`).
- [x] Processar o mesmo arquivo com `Envelope-02/politica-v4.json` produz o resultado da tabela 9.2 (`Exemplo_PoliticaV4_ConformeTabela92`).
- [x] Processar `Envelope-02/despesas-envelope.json` e `Envelope-02/despesas-envelope-cc-desconhecido.json`, com a
      política v4 e `Envelope-02/cambio.json`, produz os resultados das tabelas 9.3 e 9.4
      (`Envelope_Rafael_ConformeTabela93`, `Envelope_Dani_ConformeTabela94`).
- [x] A saída informa a política aplicada e a origem de cada limite (`Saida_BlocoPolitica_VersaoVigenciaOrigemELimites`, `Motor_PoliticaAplicada_VaiNoResultado`).
- [x] Sem `--politica` ou sem `--cambio`, o sistema termina com código 2 e a mensagem do código de erro
      (`Cli_SemPolitica_Codigo2_PoliticaNaoInformada`, `Cli_SemCambio_Codigo2_CambioNaoInformado`).
- [x] Todo item da entrada aparece na saída com `status`, `motivo` e `justificativa`
      (`Exemplo_TodoItemDaEntrada_AparecePreenchidoNaOrdemDaEntrada`).
- [x] Toda `justificativa` é exatamente o modelo do seu `motivo` (seção 4.3) (`Justificativa_ModeloPorMotivo_TextoExatoDaSpec`).
- [x] `total_reembolsavel` é a soma exata dos itens, sem diferença de centavos (`Exemplo_TotalReembolsavel_ESomaExataDosItens`,
      `Motor_ResumoSomaSemDiferenca` e, com limite ampliado fracionário, `RN010_LimiteAmpliadoFracionario_TotalEASomaExataDosItens`, T-036).
- [x] Cada caso da seção 7 tem o comportamento descrito (`CasosDeBordaTests`, `AceiteEnvelopeTests` e os testes das T-033 a T-041).
- [x] Uma solicitação inválida não gera arquivo de resultado (`RN012_EntradaInvalida_NaoGravaECodigo1`,
      `Cli_PoliticaInvalida_Codigo1_NaoGrava`, `Cli_CambioInvalido_Codigo1_NaoGrava`).
- [x] Executar duas vezes a mesma entrada gera o mesmo resultado (`Cli_MesmaEntradaDuasVezes_BytesIdenticos`,
      `Exemplo_DuasExecucoes_MesmaSaida`, `Envelope_DuasExecucoes_MesmaSaida`).
- [x] Entrada fora das faixas da seção 4.1.3, ou qualquer falha inesperada, termina com código 1 e mensagem, nunca
      com exceção não tratada (`Cli_EntradaPatologica_Codigo1SemStackTrace`, `RN012_Valor_AcimaDoTeto_RejeitaCitandoOCampo`; T-037).
- [x] `--output` igual a um arquivo de entrada termina com código 2 e `SAIDA_IGUAL_A_ENTRADA` (`Cli_SaidaIgualAEntrada_Codigo2_SaidaIgualAEntrada`, T-041).

### 9.1 Exemplo com política só com `padrao` (`exemplos/politica-padrao.json`)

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

`exemplos/politica-padrao.json` (`versao` `v4`) tem só a seção `padrao` (alimentação R$ 60,00 por dia, transporte
urbano R$ 80,00 por dia, hospedagem R$ 250,00 por diária), nota acima de R$ 100,00 e acréscimo de 50%, sem
`centros_custo`: é o `padrao` do enunciado do RH em arquivo (D-006, D-012), o mesmo `padrao` de
`Envelope-02/politica-v4.json`.

### 9.2 Mesmo exemplo com a política v4

Marina é de `CC-ENG-PLATAFORMA`: alimentação R$ 75,00, transporte R$ 80,00, hospedagem sem reembolso. A
hospedagem recusada continua comprovando viagem, então `em_viagem` não muda.

| `id`  | Solicitado | Reembolsável | `status` | `motivo`                   | `em_viagem` | `limite_aplicado` |
| ----- | ---------: | -----------: | -------- | -------------------------- | ----------- | ----------------: |
| d-001 |      72,50 |        72,50 | aprovado | DENTRO_DO_LIMITE           | não         |             75,00 |
| d-002 |      38,00 |         2,50 | parcial  | LIMITE_EXCEDIDO            | não         |             75,00 |
| d-003 |     100,00 |        80,00 | parcial  | LIMITE_EXCEDIDO            | não         |             80,00 |
| d-004 |     100,01 |         0,00 | recusado | SEM_NOTA_FISCAL            | não         |              nulo |
| d-005 |      89,00 |         0,00 | recusado | CATEGORIA_NAO_REEMBOLSAVEL | não         |              nulo |
| d-006 |      54,90 |        54,90 | aprovado | DENTRO_DO_LIMITE           | não         |             75,00 |
| d-007 |      54,90 |         0,00 | recusado | DUPLICATA                  | não         |              nulo |
| d-008 |      41,00 |         0,00 | recusado | FORA_DO_PERIODO            | não         |              nulo |
| d-009 |     −45,00 |         0,00 | ignorado | VALOR_NAO_POSITIVO         | não         |              nulo |
| d-010 |     480,00 |         0,00 | recusado | CATEGORIA_NAO_REEMBOLSAVEL | sim         |              nulo |
| d-011 |      33,33 |        33,33 | aprovado | DENTRO_DO_LIMITE           | sim         |            112,50 |
| d-012 |      47,20 |        47,20 | aprovado | DENTRO_DO_LIMITE           | não         |             75,00 |
| d-013 |     690,00 |         0,00 | recusado | CATEGORIA_NAO_REEMBOLSAVEL | sim         |              nulo |
| d-014 |      61,00 |        61,00 | aprovado | DENTRO_DO_LIMITE           | não         |             75,00 |

**Totais:** solicitado R$ 1.861,84 · reembolsável R$ 351,43 · não reembolsável R$ 1.510,41. `d-013` sai por
categoria, não por nota, porque a categoria vem antes na seção 8.

### 9.3 Envelope: Rafael (`CC-COMERCIAL`, política v4)

Alimentação R$ 90,00, transporte R$ 150,00, hospedagem R$ 400,00 por diária, `representacao` R$ 300,00;
`coworking` não é da política. A hospedagem e-007 (3 noites) faz de 22 a 25/07 dias de viagem.

| `id`  | Moeda | Taxa (data)  | Solicitado | Reembolsável | `status` | `motivo`                   | `em_viagem` | `limite_aplicado` |
| ----- | ----- | ------------ | ---------: | -----------: | -------- | -------------------------- | ----------- | ----------------: |
| e-001 | BRL   | —            |     340,00 |       300,00 | parcial  | LIMITE_EXCEDIDO            | não         |            300,00 |
| e-002 | EUR   | 5,93 (14/07) |     130,46 |        90,00 | parcial  | LIMITE_EXCEDIDO            | não         |             90,00 |
| e-003 | EUR   | 5,88 (15/07) |      85,26 |        85,26 | aprovado | DENTRO_DO_LIMITE           | não         |             90,00 |
| e-004 | EUR   | 5,96 (17/07) |     178,80 |        90,00 | parcial  | LIMITE_EXCEDIDO            | não         |             90,00 |
| e-005 | USD   | 5,50 (20/07) |     220,00 |         0,00 | recusado | SEM_NOTA_FISCAL            | não         |              nulo |
| e-006 | GBP   | —            |       nulo |         0,00 | recusado | MOEDA_SEM_TAXA             | não         |              nulo |
| e-007 | BRL   | —            |   1.200,00 |     1.200,00 | aprovado | DENTRO_DO_LIMITE           | sim         |          1.200,00 |
| e-008 | BRL   | —            |      95,00 |        95,00 | aprovado | DENTRO_DO_LIMITE           | sim         |            135,00 |
| e-009 | BRL   | —            |     120,00 |         0,00 | recusado | CATEGORIA_NAO_REEMBOLSAVEL | sim         |              nulo |
| e-010 | BRL   | —            |      88,00 |        88,00 | aprovado | DENTRO_DO_LIMITE           | não         |             90,00 |

**Totais:** solicitado R$ 2.457,52 (sem e-006) · reembolsável **R$ 1.948,26** · não reembolsável R$ 509,26.
`e-010` não tem `moeda` e vale `BRL`.

### 9.4 Envelope: Dani (`CC-SUPORTE-N2`, sem entrada: política `padrao`)

Alimentação R$ 60,00, transporte R$ 80,00, hospedagem R$ 250,00 por diária; sem `representacao`. A hospedagem
f-002 (1 diária) faz de 17 e 18/07 dias de viagem.

| `id`  | Moeda | Taxa (data)  | Solicitado | Reembolsável | `status` | `motivo`                   | `em_viagem` | `limite_aplicado` |
| ----- | ----- | ------------ | ---------: | -----------: | -------- | -------------------------- | ----------- | ----------------: |
| f-001 | BRL   | —            |      58,00 |        58,00 | aprovado | DENTRO_DO_LIMITE           | não         |             60,00 |
| f-002 | BRL   | —            |     310,00 |       250,00 | parcial  | LIMITE_EXCEDIDO            | sim         |            250,00 |
| f-003 | BRL   | —            |     190,00 |         0,00 | recusado | CATEGORIA_NAO_REEMBOLSAVEL | sim         |              nulo |
| f-004 | USD   | 5,48 (21/07) |      65,76 |        65,76 | aprovado | DENTRO_DO_LIMITE           | não         |             80,00 |

**Totais:** solicitado R$ 623,76 · reembolsável **R$ 373,76** · não reembolsável R$ 250,00.

Os esperados das tabelas 9.2 a 9.4 foram calculados à mão a partir das regras desta spec, não de uma
execução do sistema.

## 10. O que fica em aberto

| Pergunta para o RH                                                                     | Decisão provisória                                                                                                        |
| -------------------------------------------------------------------------------------- | ------------------------------------------------------------------------------------------------------------------------- |
| Uma viagem sem hospedagem lançada (bate e volta, hotel pago pela empresa) conta?       | Não conta (RN-009).                                                                                                       |
| Hospedagem iniciada antes do período com diárias dentro dele?                          | Recusada por inteiro e não comprova viagem (RN-004, RN-009).                                                              |
| Hospedagem com check-in no período e check-out depois de `fim`?                        | Paga as diárias inteiras; vale a data do check-in (RN-004, AMB-021).                                                      |
| Duas hospedagens diferentes para a mesma noite?                                        | Cada uma tem seu próprio limite (RN-011); se forem idênticas em data, fornecedor e valor, a segunda é duplicata (RN-006). |
| Duas refeições reais, iguais em valor e fornecedor, no mesmo dia?                      | Tratadas como duplicata (RN-006).                                                                                         |
| Fracionar uma despesa em várias de até R$ 100 para não apresentar nota?                | Não é detectado; o limite diário ainda se aplica a alimentação e transporte (RN-007).                                     |
| Refeição cobrada por hotel (`d-011`) é alimentação ou hospedagem?                      | Vale a categoria declarada.                                                                                               |
| Descrição com várias quantidades diferentes (ex.: `5 noites (2 diarias)`)?             | Vale a maior das que forem válidas (RN-008, AMB-022).                                                                     |
| Hospedagem cuja descrição não informa as diárias?                                      | Vale 1 diária (RN-008, AMB-010).                                                                                          |
| Cópias da hospedagem, uma com nota e diárias inválidas e outra válida sem nota?        | Mantém-se a válida, que recebe a nota da outra (RN-006, AMB-024).                                                         |
| Centro de custo conhecido que omite uma categoria usa o padrão ou não reembolsa?       | Usa o padrão, categoria a categoria (RN-013, AMB-025).                                                                    |
| Sábado e feriado sem cotação: vale a última cotação anterior?                          | Vale (RN-014, AMB-028); a data usada vai na saída.                                                                        |
| Item em moeda sem taxa deve ficar fora de `total_solicitado`?                          | Fica de fora, com `valor_solicitado` nulo (RN-014, AMB-029).                                                              |
| A política tem fim de vigência? Despesa de competência anterior usa a política antiga? | Não há fim; despesa anterior à vigência é recusada (RN-015, AMB-032).                                                     |
| A viagem amplia a `representacao`?                                                     | Amplia, como todo limite diário (RN-010, AMB-027, D-009).                                                                 |
| A cotação mais antiga aceita tem prazo (por exemplo, 5 dias úteis)?                    | Sem prazo; vale a última anterior e a `data_taxa` mostra a data (RN-014, AMB-043).                                        |
| Os tetos de valor (R$ 10¹²) e de data (1900 a 2100) servem para o RH?                  | Valem como faixa de segurança do sistema (seção 4.1.3, AMB-039).                                                          |
| Fila de aprovação de itens acima de R$ 500 (item C do envelope)?                       | Não implementada (seção 3, D-008): faltam `>` ou `≥`, base de comparação, efeito no limite do dia e nos totais.           |
