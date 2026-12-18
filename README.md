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
dotnet run --project src/Reembolso.Cli -- calcular --input exemplos/despesas-exemplo.json --output resultado.json
```

Com o arquivo de exemplo, o `resultado.json` traz 14 itens e `total_reembolsavel` de **R$ 815,43**.

### Códigos de saída

| Código | Quando                                                                                              |
| ------ | --------------------------------------------------------------------------------------------------- |
| `0`    | Sucesso; o resultado foi gravado em `--output`.                                                     |
| `1`    | Entrada inválida ou ilegível, ou falha ao gravar o resultado. Nada é gravado em `--output`.          |
| `2`    | Uso incorreto: subcomando ausente ou desconhecido, opção desconhecida, repetida ou sem valor, ou falta de `--input`/`--output`. |

A mensagem de erro vai para `stderr`. A gravação é feita em arquivo temporário e renomeada ao final,
então um `--output` anterior nunca fica pela metade. Falha ao gravar (pasta inexistente, destino
impedido) sai com código 1; opção repetida ou valor começando por `--` sai com código 2.

### Formato da entrada e da saída

A entrada segue `exemplos/despesas-exemplo.json` (colaborador, período e lista de despesas). A saída traz
o resumo e um item por despesa, na ordem da entrada. Campos, tipos e modelos de justificativa estão na
[spec, seção 4](specs/001-motor-reembolso/spec.md). As regras de negócio estão na seção 5 da mesma spec;
este README não as repete.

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
exemplos/                  arquivo de entrada de referência
specs/001-motor-reembolso/ spec.md, plan.md, tasks.md e DECISIONS.md
docs/                      relatório e registros das sessões de trabalho
```

## Como a política muda

Todos os números da política (limites diários, limite de hospedagem, piso da nota fiscal, fator de
viagem) vivem em um só lugar: `Politica.V3`, em `src/Reembolso.Core/Politica.cs`. Nenhuma regra usa valor
literal. Veja o [plano, seção 4](specs/001-motor-reembolso/plan.md).

## Fluxo de trabalho (SDD)

1. A [`spec.md`](specs/001-motor-reembolso/spec.md) define **o que** o sistema faz; é a fonte da verdade.
2. O [`plan.md`](specs/001-motor-reembolso/plan.md) define **como**; o [`tasks.md`](specs/001-motor-reembolso/tasks.md) define **em que ordem**.
3. Cada task vira um commit referenciando seu número (`feat(T-003): ...`). Se o código e a spec discordam,
   corrige-se a spec primeiro e registra-se em [`DECISIONS.md`](specs/001-motor-reembolso/DECISIONS.md).

As convenções para agentes estão em [`CLAUDE.md`](CLAUDE.md).
