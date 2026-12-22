# Motor de reembolso de despesas

CLI que lê um JSON de despesas corporativas de um colaborador e grava outro JSON com o valor
reembolsável de cada item, o motivo e a justificativa da decisão. A mesma entrada produz sempre a
mesma saída. Construído com Spec Driven Development; o enunciado do desafio está em [`DESAFIO.md`](DESAFIO.md).

## Pré-requisito

[.NET 10 SDK](https://dotnet.microsoft.com/download). Confira com `dotnet --version` (deve começar com `10.`).
O código de produção não usa pacote externo.

## Como compilar

```bash
dotnet build
```

Avisos de compilação são tratados como erro (`TreatWarningsAsErrors`).

## Como rodar

```bash
dotnet run --project src/Reembolso.Cli -- calcular --input exemplos/despesas-exemplo.json --politica exemplos/politica-padrao.json --cambio Envelope-02/cambio.json --output resultado.json
```

As quatro opções são obrigatórias. A política e o câmbio são lidos de arquivo; o sistema não tem política
embutida. Com o arquivo de exemplo, o `resultado.json` traz 14 itens e `total_reembolsavel` de **R$ 815,43**.
Para o cenário do envelope, troque `--input` e `--politica` por `Envelope-02/despesas-envelope.json` e
`Envelope-02/politica-v4.json`.

### Códigos de saída

| Código | Quando                                                                                                                                                       |
| ------ | ------------------------------------------------------------------------------------------------------------------------------------------------------------ |
| `0`    | Sucesso; o resultado foi gravado em `--output`.                                                                                                              |
| `1`    | Solicitação, política ou câmbio inválidos ou ilegíveis, ou falha ao gravar o resultado. Nada é gravado em `--output`.                                        |
| `2`    | Uso incorreto: subcomando ausente ou desconhecido, opção desconhecida, repetida ou sem valor, ou falta de `--input`, `--output`, `--politica` ou `--cambio`. |

A mensagem de erro vai para `stderr`. Sem `--politica`, a mensagem é `POLITICA_NAO_INFORMADA`; sem `--cambio`,
`CAMBIO_NAO_INFORMADO` (ambas com código 2). Arquivo inválido sai com código 1 e uma mensagem que cita o
campo (`Solicitação inválida: ...`). A gravação é feita em arquivo temporário e renomeada ao final, então um
`--output` anterior nunca fica pela metade. Falha ao gravar (pasta inexistente, destino impedido) sai com
código 1; opção repetida ou valor começando por `--` sai com código 2.

### Formato da entrada e da saída

A entrada segue `exemplos/despesas-exemplo.json` (colaborador, período e lista de despesas; `moeda` opcional,
`BRL` se ausente). A saída traz o resumo e um item por despesa, na ordem da entrada. Campos, tipos e modelos
de justificativa estão na [spec, seção 4](specs/001-motor-reembolso/spec.md). As regras de negócio estão na
seção 5 da mesma spec; este README não as repete.

### Arquivo de política (`--politica`)

Exemplo real, `exemplos/politica-padrao.json` (só o `padrao` do enunciado: 60, 80 e 250, nota acima de 100, 50% em viagem):

```json
{
  "versao": "v4",
  "vigencia": "2026-01-01",
  "moeda_base": "BRL",
  "padrao": {
    "alimentacao": { "limite": 60.00, "periodicidade": "dia" },
    "transporte_urbano": { "limite": 80.00, "periodicidade": "dia" },
    "hospedagem": { "limite": 250.00, "periodicidade": "diaria" }
  },
  "nota_fiscal_obrigatoria_acima_de": 100.00,
  "acrescimo_em_viagem_percentual": 50
}
```

`Envelope-02/politica-v4.json` acrescenta `centros_custo`: para cada centro, os limites por categoria dele.
Categoria omitida no centro cai no `padrao`; centro sem entrada usa o `padrao`.

```json
"centros_custo": {
  "CC-COMERCIAL": {
    "alimentacao": { "limite": 90.00, "periodicidade": "dia" },
    "hospedagem": { "limite": 400.00, "periodicidade": "diaria" },
    "representacao": { "limite": 300.00, "periodicidade": "dia" }
  },
  "CC-ENG-PLATAFORMA": {
    "hospedagem": { "limite": 0.00, "periodicidade": "diaria", "observacao": "nao reembolsavel" }
  }
}
```

| Campo                              | Significado                                                                            |
| ---------------------------------- | -------------------------------------------------------------------------------------- |
| `versao`                           | Rótulo da política; vai para a saída                                                   |
| `vigencia`                         | Primeiro dia em que a política vale                                                    |
| `moeda_base`                       | Deve ser `BRL`                                                                         |
| `padrao`                           | Limites por categoria, para quem não tem entrada própria                               |
| `centros_custo`                    | Opcional; para cada centro de custo, os limites por categoria dele                     |
| `<categoria>.limite`               | Limite em BRL; `0` = categoria não reembolsável                                        |
| `<categoria>.periodicidade`        | `dia` (soma do dia) ou `diaria` (por diária; só para `hospedagem`, que exige `diaria`) |
| `<categoria>.observacao`           | Opcional; ignorado                                                                     |
| `nota_fiscal_obrigatoria_acima_de` | Piso da nota fiscal em BRL                                                             |
| `acrescimo_em_viagem_percentual`   | Acréscimo dos limites diários em viagem                                                |

Os nomes das categorias são os já padronizados (`alimentacao`, `transporte_urbano`, `hospedagem`,
`representacao`...). Detalhes em [spec, seção 4.1.1](specs/001-motor-reembolso/spec.md).

### Arquivo de câmbio (`--cambio`)

Exemplo real, `Envelope-02/cambio.json` (trecho):

```json
{
  "moeda_base": "BRL",
  "fonte": "Banco Central - PTAX de fechamento",
  "observacao": "Cotacoes publicadas apenas em dias uteis bancarios.",
  "taxas": {
    "2026-07-13": { "USD": 5.42, "EUR": 5.91 },
    "2026-07-14": { "USD": 5.44, "EUR": 5.93 }
  }
}
```

| Campo        | Significado                                                                 |
| ------------ | --------------------------------------------------------------------------- |
| `moeda_base` | Deve ser `BRL`                                                              |
| `taxas`      | Para cada data `AAAA-MM-DD`, um objeto `{ "<moeda>": <reais por unidade> }` |

A taxa é em reais por unidade da moeda e deve ser maior que zero; `fonte` e `observacao` são ignorados. O
sistema não busca cotações: converte só com este arquivo. Detalhes em
[spec, seção 4.1.2](specs/001-motor-reembolso/spec.md).

## Como testar

```bash
dotnet test
```

Para rodar só os testes de uma regra (por exemplo, a RN-010):

```bash
dotnet test --filter "FullyQualifiedName~RN010"
```

Os testes seguem o padrão `RNxxx_Descricao`, o número da regra da spec que cada um cobre.

## Formatação

```bash
dotnet format --verify-no-changes
```

## Estrutura de pastas

```
src/Reembolso.Core/        regra de negócio pura (sem JSON, arquivo, console nem cultura)
src/Reembolso.Cli/         argumentos, leitura/validação do JSON e gravação do resultado
tests/Reembolso.Tests/     testes xUnit
exemplos/                  entrada e política de referência (despesas-exemplo.json, politica-padrao.json)
Envelope-02/               fixtures do envelope: despesas, política v4 e câmbio
specs/001-motor-reembolso/ spec.md, plan.md, tasks.md e DECISIONS.md
docs/                      relatório e registros das sessões de trabalho
```

## Como a política muda

Os números da política (limites por categoria e por centro de custo, piso da nota fiscal, acréscimo de
viagem) vivem só no arquivo passado em `--politica`; não há política no código. Para mudar a política,
edite o arquivo, ou crie outro e informe-o. Veja o [plano, seção 4](specs/001-motor-reembolso/plan.md).

## Fluxo de trabalho (SDD)

1. A [`spec.md`](specs/001-motor-reembolso/spec.md) define **o que** o sistema faz; é a fonte da verdade.
2. O [`plan.md`](specs/001-motor-reembolso/plan.md) define **como**; o [`tasks.md`](specs/001-motor-reembolso/tasks.md) define **em que ordem**.
3. Cada task vira um commit referenciando seu número (`feat(T-003): ...`). Se o código e a spec discordam,
   corrige-se a spec primeiro e registra-se em [`DECISIONS.md`](specs/001-motor-reembolso/DECISIONS.md).

As convenções para agentes estão em [`CLAUDE.md`](CLAUDE.md).
