# Log de Decisões e Mudanças de Spec

> Uma entrada **toda vez** que a spec mudar. Este arquivo é a prova de que a spec
> foi tratada como artefato vivo e não como cerimônia de abertura.
>
> Spec que não muda em dois dias é spec que ninguém consultou. Mudança não é
> demérito — mudança não registrada é.

Ordem cronológica inversa: a mais recente primeiro.

---

## D-013 — Lacunas da revisão adversarial: centavos do limite ampliado, faixas, política, duplicata, competência, câmbio e CLI (spec 2.2 → 2.3) · `2026-12-22`

**Gatilho:** o autor pediu para procurar lacunas e contraexemplos antes de dar o desafio por concluído. Uma revisão
adversarial do código e da spec 2.2 achou sete problemas; o autor aprovou corrigir todos ("Aprovo a correção dos bugs e
lacunas, documente na spec, plan e task e decision"). Esta decisão agrupa os sete, que nascem da mesma revisão; cada um
tem a sua AMB (038 a 044).

**O que mudou na spec:**

| Regra                                        | De                                                                                                                                      | Para                                                                                                                                                                                                    |
| -------------------------------------------- | --------------------------------------------------------------------------------------------------------------------------------------- | ------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------- |
| RN-001, RN-010, 4.1.1 (AMB-038, **nova**)    | O limite ampliado em viagem (`limite × (1 + p/100)`) não era arredondado: 30,01 a 50% dava 45,015 e o total deixava de somar            | O limite ampliado é arredondado pela RN-001 antes de uso, de `limite_aplicado` e da justificativa (45,02; 80,00); `limite` e `nota_fiscal_obrigatoria_acima_de` têm no máximo duas casas                |
| RN-012, 4.1.3 (**nova**), AMB-039 (**nova**) | Valor, taxa e data sem faixa: `valor` de 10²⁸ ou data em `9999-12-31` podiam estourar a conta; falha inesperada podia sair como exceção | Faixas: valor e limite até 10¹², percentual até 1.000, taxa até 10⁶, datas de 1900 a 2100; fora delas, código 1 citando o campo. Qualquer falha inesperada sai com código 1 e mensagem                  |
| RN-002, RN-012, 4.1.1 (AMB-040, **nova**)    | Chave de categoria ou de centro de custo da política que padroniza para vazio era aceita; chave repetida só era vedada no código        | Chave vazia ou repetida depois de padronizada torna o arquivo inválido, citando o campo; a categoria vazia de **despesa** continua fora da política                                                     |
| RN-003, RN-006, seção 8 (AMB-041, **nova**)  | Despesa `ignorado` entrava na detecção de duplicata; 0,0004 USD podia ser a mantida e recusar o 0,004 USD (R$ 0,02) como cópia          | `ignorado` não entra na duplicata, nem como mantida nem como cópia; a chave segue usando o valor original arredondado                                                                                   |
| RN-012, 4.1 (AMB-042, **nova**)              | `periodo.competencia` era qualquer texto, e a spec dizia só "informativo"                                                               | Deve ser `AAAA-MM` (mês 01 a 12), senão código 1; não precisa coincidir com `inicio` e `fim`                                                                                                            |
| RN-014, 4.1.2 (AMB-043, **nova**)            | A última cotação anterior valia sem que a spec dissesse até quando                                                                      | Sem prazo máximo, por decisão consciente; a `data_taxa` da saída é o registro de auditoria                                                                                                              |
| Seção 4, RN-012, AMB-037, AMB-044 (**nova**) | `--output` podia ser o próprio arquivo de entrada; erro de arquivo sem rótulo; `--opcao=valor` e a ordem das opções não estavam na spec | `SAIDA_IGUAL_A_ENTRADA` (código 2); mensagens `Política inválida:`, `Câmbio inválido:`, `Solicitação inválida:`; `--opcao=valor` é uso incorreto; ordem `--input`, `--output`, `--politica`, `--cambio` |

Também entraram 19 linhas na seção 7, dois critérios novos na seção 9, duas perguntas ao RH na seção 10 e a seção 4.1.3.
Na seção 9 foram marcados os critérios que os testes existentes já demonstram, com o nome do teste.

**Por quê:** cada item tinha um contraexemplo em que a spec deixava o resultado ao acaso do código: um total que não
soma os itens, uma exceção com _stack trace_, uma despesa válida recusada por duplicata de uma despesa sem valor, um
arquivo de política sobrescrito pela própria saída. A spec é quem decide (CLAUDE.md); o que o código já fazia de
razoável (a ordem das opções, chaves repetidas) só passa a estar escrito.

**O que isso invalidou:** nada que já passe nos testes: as tabelas 9.1 a 9.4 não mudam, pois nenhum fixture tem limite
com mais de duas casas, valor fora da faixa, `ignorado` com chave igual a outra despesa ou `competencia` fora do
formato. Muda o código: `AplicadorLimites` (arredondamento), os quatro leitores (casas, faixas, chaves vazias,
competência), `ResolvedorDuplicatas` e `ComandoCalcular` (rótulos, saída igual à entrada, falha inesperada).

**Revisado e confirmado pelo autor em 2026-12-22:** os valores das faixas (10¹², 1.000, 10⁶, 1900 a 2100) e os nomes dos rótulos e de
`SAIDA_IGUAL_A_ENTRADA` foram propostos pelo Claude, não escolhidos pelo autor, e passaram a valer com a revisão. As datas ficam em 1900 a 2100 porque
`0001..9998` ainda deixa `data + diárias` estourar num período longo. Eram _A revisar_ nas AMB-039, 037 e 044; agora estão _Decidida_.

**Tasks afetadas:** T-036 a T-041 (novas, `fix`/`feat`): limite ampliado e duas casas (T-036), faixas e falha
inesperada (T-037), chaves vazias da política (T-038), `ignorado` fora da duplicata (T-039), competência e cotação sem
prazo (T-040) e detalhes da CLI (T-041). A tabela de cobertura volta a `[ ]` nas regras tocadas.

**Custo:** 4 arquivos de documentação (`spec.md`, `plan.md`, `tasks.md`, `DECISIONS.md`) e, nas seis tasks, cerca de 10
arquivos de código e teste.

---

## D-012 — A "política v3" deixa de existir; política é sempre arquivo (spec 2.1 → 2.2) · `2026-12-22`

**Gatilho:** ao analisar o envelope, o autor notou que a v3 era uma regra fixa no código e que agora a política é um
arquivo à parte; o que era a v3 é o `padrao` da v4. Resposta do autor: "a V3 deixou de existir pois era uma regra
fixa [...] o parâmetro política se torna obrigatório".

**O que mudou na spec:**

| Regra                               | De                                                                                            | Para                                                                                                               |
| ----------------------------------- | --------------------------------------------------------------------------------------------- | ------------------------------------------------------------------------------------------------------------------ |
| Seção 4, 4.1.1, AMB-031             | `--politica` obrigatório, mas o enunciado ainda falava em "política v3" como política própria | Definição: não existe política v3 nem política embutida; a política é sempre arquivo; a "v3" é só a seção `padrao` |
| Seção 4.2 (exemplo), 9, 9.1, aceite | `exemplos/politica-v3.json`, `"versao": "v3"`, "Exemplo com a política v3"                    | `exemplos/politica-padrao.json` (mesmo conteúdo, `versao` `v4`): "política só com `padrao`, sem `centros_custo`"   |

As menções ao texto original do RH ("política v3, item 6") nas AMBs ficam, entre aspas: são o requisito de origem.

**Por quê:** manter "política v3" na spec sugeria uma segunda política, com status próprio, quando ela é só um
arquivo sem `centros_custo`. A v4 do envelope traz o mesmo `padrao`, e o arquivo de exemplo só precisa de um nome que
diga o que ele é.

**O que isso invalidou:** nada no comportamento. Os totais (R$ 815,43) e as tabelas 9.1 a 9.4 não mudam. Muda
o nome do arquivo de exemplo, que já era usado por testes, README e CLAUDE.md.

**Tasks afetadas:** T-035 (nova): renomear o arquivo, ajustar testes, README e CLAUDE.md.

**Custo:** 4 arquivos de documentação (`spec.md`, `plan.md`, `tasks.md`, `DECISIONS.md`) e, na T-035, o arquivo
de exemplo, testes, README e CLAUDE.md.

---

## D-011 — Duas casas decimais para percentual, taxa e arredondamento; ordem de leitura da CLI (spec 2.1 → 2.2) · `2026-12-22`

**Gatilho:** respostas do autor às perguntas abertas do envelope: "sobre o percentual, taxa de câmbio e
arredondamento, vamos definir no plan só trabalhar com 2 casas decimais" e "a ordem da leitura do CLI pode ser esta
proposta mesmo" (política, câmbio, solicitação).

**O que mudou na spec:**

| Regra                                    | De                                                                              | Para                                                                                                                             |
| ---------------------------------------- | ------------------------------------------------------------------------------- | -------------------------------------------------------------------------------------------------------------------------------- |
| RN-012, 4.1.1, 4.1.2 (AMB-035, **nova**) | Só os valores monetários tinham duas casas; percentual e taxa não tinham limite | Percentual e taxa têm no máximo duas casas; mais que isso invalida o arquivo (mensagem cita o campo); zeros à direita não contam |
| Seção 4.2, 4.3 (AMB-035)                 | `taxa_cambio` e `{percentual}` sem formato definido                             | `taxa_cambio` com duas casas; `{percentual}` com até duas, vírgula, sem zeros à direita (`50%`, `12,5%`, `12,25%`)               |
| Seção 4, RN-012 (AMB-037, **nova**)      | A ordem de leitura estava só no código                                          | Opções, política, câmbio, solicitação; o primeiro erro é o informado                                                             |

Também entraram cinco linhas na seção 7 (percentual e taxa com três casas, taxa com uma casa, acréscimo
fracionário, política e solicitação inválidas ao mesmo tempo).

**Por quê:** sem limite de casas, a taxa `5.9314` obrigaria a escolher entre arredondar a entrada (e esconder o
valor real) ou aceitar a precisão cheia; duas casas fecham a conta, e o valor mostrado é o usado. A ordem de leitura
já era a do código e é determinística; faltava estar na spec.

**O que isso invalidou:** as taxas do envelope (`5.93`, `5.96`, ...) e o 50% da política já têm no máximo duas
casas: nenhum fixture muda e os totais da seção 9 também não. Mudam o plano (DT-013) e o código dos leitores e do
escritor.

**Tasks afetadas:** T-034 (nova): leitores rejeitam mais de duas casas, escritor emite `taxa_cambio` com duas casas,
`Formato.Percentual` com até duas. A ordem de leitura já está implementada; nenhuma task, só teste de
confirmação dentro da T-034.

**Custo:** 4 arquivos de documentação e, na T-034, `LeitorPolitica`, `LeitorCambio`, escritor e `ModelosJustificativa`.

---

## D-010 — Acréscimo de viagem zero omite o trecho da justificativa (spec 2.1 → 2.2) · `2026-12-22`

**Gatilho:** o autor, sobre o texto "ampliado em 0% por viagem": "ajuste a spec para omitir o trecho".

**O que mudou na spec:**

| Regra                                                  | De                                                                                  | Para                                                                                    |
| ------------------------------------------------------ | ----------------------------------------------------------------------------------- | --------------------------------------------------------------------------------------- |
| Seção 4.3 (`{limite_txt}`), RN-010 (AMB-036, **nova**) | Em viagem: `{limite} (ampliado em {percentual}% por viagem)`, mesmo com acréscimo 0 | Com acréscimo 0: só `{limite}`; o limite, o `em_viagem` e o `limite_aplicado` não mudam |

**Por quê:** dizer que o limite foi ampliado em 0% é ruído e confunde quem lê a justificativa; o limite não foi
ampliado.

**O que isso invalidou:** nenhum valor nem totais. Só o texto da justificativa quando a política traz
`acrescimo_em_viagem_percentual` 0, o que nenhum fixture atual faz. O teste `RN010_AcrescimoZero_NaoAmplia` (T-026)
continua valendo para o limite.

**Tasks afetadas:** T-033 (nova): `ModelosJustificativa` e testes.

**Custo:** 4 arquivos de documentação e, na T-033, `ModelosJustificativa` e seus testes.

---

## D-009 — Viagem amplia também a `representacao` (spec 2.0 → 2.1) · `2026-12-22`

**Gatilho:** o autor releu o requisito ("Colaborador em viagem tem limites ampliados em 50%") e voltou atrás
da decisão da D-006, que mantinha `representacao` sem ampliação.

**O que mudou na spec:**

| Regra             | De                                                              | Para                                                                        |
| ----------------- | --------------------------------------------------------------- | --------------------------------------------------------------------------- |
| RN-010, AMB-027   | Só alimentação e transporte urbano ampliam; `representacao` não | Toda categoria de periodicidade `dia` amplia; a hospedagem (`diaria`) nunca |
| AMB-008           | "só alimentação e transporte urbano"                            | Os limites diários; a hospedagem continua de fora                           |
| Seção 7, seção 10 | `representacao` R$ 340,00 em viagem → `parcial`, R$ 300,00      | `aprovado`, R$ 340,00, `limite_aplicado` R$ 450,00                          |

**Por quê:** o texto do RH fala em "limites" sem restringir categorias, e a lista de duas categorias só existia
por herança da v3. Usar a periodicidade que o arquivo já traz tira a lista do código: uma categoria diária nova
na política passa a ser ampliada sem alterar o `Core`.

**O que isso invalidou:** nada que já exista em código. As tabelas 9.1 a 9.4 **não mudam**: nenhuma
`representacao` do envelope cai em dia de viagem (e-001 é de 13/07; e-006 não tem taxa; f-003 é recusada).
O plano 2.1 tira de `CategoriasPolitica` a lista de categorias ampliadas.

**Risco aceito:** toda categoria `dia` futura é ampliada por padrão; se o RH quiser uma exceção, o arquivo
precisará de um campo próprio (seção 10).

**Tasks afetadas:** T-026 (aceite: `RN010_Representacao_EmViagem_Amplia` e `RN010_Hospedagem_NuncaAmplia`);
nenhuma outra, pois a T-026 ainda não foi executada.

**Custo:** 4 arquivos de documentação (`spec.md`, `plan.md`, `tasks.md`, `DECISIONS.md`).

---

## D-008 — Envelope, item C (aprovação acima de R$ 500) não entra (spec 1.5 → 2.0) · `2026-12-21`

**Gatilho:** o item C do envelope do Dia 2 é opcional: itens com valor reembolsável acima de R$ 500
ficariam pendentes de aprovação do gestor, e o resultado ganharia um estado por item.

**Decisão:** não implementar. A spec 2.0 diz isso na seção 3 e a seção 10 guarda as perguntas que o item
deixa em aberto.

**Por quê:** o envelope diz que não chegar ao item C não perde ponto e que deixar a spec inconsistente para
chegar a ele perde. O item pede o que a spec proíbe hoje ("todo item sai decidido"): um `status` novo, um
`total_pendente` e quatro decisões sem resposta (`>` ou `≥`; base de comparação, antes ou depois do limite;
se o item pendente consome o limite do dia; se entra em `total_reembolsavel`). Os itens A e B já mexem em
política, entrada, saída e justificativas; somar um terceiro tipo de mudança no mesmo ciclo arriscaria a
consistência dos dois.

**O que isso invalidou:** nada; a spec continua sem fluxo de aprovação (seção 3).

**Tasks afetadas:** nenhuma.

**Custo:** esta entrada e uma linha na seção 3 e na seção 10 da spec.

---

## D-007 — Moeda estrangeira e câmbio da data da despesa (spec 1.5 → 2.0) · `2026-12-21`

**Gatilho:** item B do envelope: a entrada pode trazer `moeda` (ISO 4217, ausente = `BRL`); a conversão usa
a taxa da data da despesa, em `cambio.json`; os limites são sempre em BRL. O Claude analisou o envelope em
2026-12-18, levantou 15 pontos (a "taxa da data da despesa" esconde várias decisões) e o autor aprovou
todos em 2026-12-21, com os acertos registrados abaixo.

**O que mudou na spec:**

| Regra                           | De                                    | Para                                                                                                                                        |
| ------------------------------- | ------------------------------------- | ------------------------------------------------------------------------------------------------------------------------------------------- |
| Seção 3                         | "Não converte moedas"                 | O sistema converte com a tabela de câmbio informada; não busca taxas                                                                        |
| Seção 4.1                       | `valor` em reais                      | `moeda` opcional (ausente ou nula = `BRL`); `valor` na moeda da despesa                                                                     |
| Seção 4.2                       | `valor_solicitado` = valor da entrada | `valor_solicitado` em BRL; novos `moeda`, `valor_original`, `taxa_cambio`, `data_taxa`                                                      |
| RN-014 (**nova**), AMB-028, 029 | —                                     | Conversão antes de qualquer regra, com a taxa do dia; sem cotação no dia, a última cotação anterior da moeda; sem nenhuma, `MOEDA_SEM_TAXA` |
| RN-001                          | arredonda o valor                     | Também o valor convertido, uma vez, sobre o produto exato                                                                                   |
| RN-003, RN-007, RN-010, RN-011  | valor da entrada                      | Valor em BRL depois da conversão (piso da nota e limites comparam em BRL, AMB-030)                                                          |
| RN-006                          | mesmo valor arredondado               | Mesma moeda e mesmo valor original arredondado                                                                                              |
| RN-009                          | —                                     | Hospedagem sem taxa não comprova viagem (AMB-034, _A revisar_)                                                                              |
| Seção 4.3                       | 10 motivos                            | Modelo novo de `MOEDA_SEM_TAXA`                                                                                                             |

**Por quê:** a conversão acontece antes de tudo porque todas as regras comparam reais. Sem isso, 40,00 USD
sem nota (R$ 220,00) passariam do piso da nota sem serem vistos. Usar a última cotação anterior é a
convenção da PTAX, que só publica em dia útil; a tabela do envelope não traz o sábado 18/07 (e-004), e
recusar a despesa puniria quem gastou num fim de semana. Moeda sem nenhuma taxa (GBP em e-006) recusa só o
item, pelo mesmo raciocínio da AMB-023: rejeitar a solicitação inteira puniria as outras despesas. A
hospedagem converte numa taxa só, a do check-in, a `data` que a spec já usa para ela.

**O que isso invalidou:** a seção 3 e o texto "todos os valores são em reais"; os tipos `Despesa` e
`DespesaNormalizada` (T-002, T-003), `RegraDuplicata` e `ResolvedorDuplicatas` (T-010), `RegraNotaFiscal`
(T-009), `Motor` (T-015), `LeitorSolicitacao` (T-004), `EscritorResultado` (T-005), `ComandoCalcular` (T-016).

**Risco aceito:** o item sem taxa fica fora dos totais (`valor_solicitado` nulo), então `total_solicitado`
não o soma; a seção 10 pergunta ao RH.

**Tasks afetadas:** T-021, T-024, T-025, T-027, T-028, T-029, T-031 (novas).

**Custo:** previsto: 5 arquivos de documentação e cerca de 10 de código e teste.

---

## D-006 — Política lida de arquivo, por centro de custo, com vigência (spec 1.5 → 2.0) · `2026-12-21`

**Gatilho:** item A do envelope: os limites variam por centro de custo, a tabela muda sem aviso e "o motor
precisa ler a política de fora, não de dentro do código". Os alunos devem tratar também as ambiguidades do
comunicado ("aplica-se a política padrão" esconde pelo menos uma decisão). O autor aprovou as propostas do
Claude em 2026-12-21; os itens 11, 12 e 14 ele decidiu de outro modo.

**O que mudou na spec:**

| Regra                           | De                                           | Para                                                                                                                                                            |
| ------------------------------- | -------------------------------------------- | --------------------------------------------------------------------------------------------------------------------------------------------------------------- |
| Seção 3                         | "Não diferencia limites por centro de custo" | Limites por centro de custo (RN-013); continua sem cargo e cidade                                                                                               |
| Seção 4, comando                | `calcular --input --output`                  | `--politica` e `--cambio` **obrigatórios**; sem `--politica`, `POLITICA_NAO_INFORMADA`; sem `--cambio`, `CAMBIO_NAO_INFORMADO` (_A revisar_); código 2          |
| Seção 4.1.1 e 4.1.2 (**novas**) | —                                            | Formato dos arquivos de política e de câmbio                                                                                                                    |
| RN-013 (**nova**), AMB-025      | limites fixos no código                      | Política efetiva por categoria: o centro de custo, senão o `padrao`; centro de custo sem entrada usa o `padrao`; categoria de nenhum dos dois não é da política |
| RN-005, AMB-026                 | categoria fora das três                      | Também categoria com limite 0,00: `CATEGORIA_NAO_REEMBOLSAVEL` (não `parcial`), e a hospedagem ainda comprova viagem                                            |
| RN-010, RN-011, AMB-027         | R$ 60, R$ 80, R$ 250, 50% no código          | Valores da política aplicada; o acréscimo (50%) vem do arquivo e amplia só alimentação e transporte urbano; `representacao` **não** é ampliada                  |
| RN-007                          | R$ 100,00 fixo                               | `nota_fiscal_obrigatoria_acima_de` do arquivo                                                                                                                   |
| RN-015 (**nova**), AMB-032      | —                                            | Despesa anterior à vigência: `LANCAMENTO_FORA_DA_POLITICA_VIGENTE`; a partir da vigência, regras normais                                                        |
| RN-012                          | só a solicitação                             | Também política e câmbio inválidos (sem resultado, código 1)                                                                                                    |
| Seção 4.2                       | —                                            | Bloco `politica` na saída: versão, vigência, centro de custo, origem e os limites efetivos por categoria                                                        |
| Seções 8 e 9                    | tabela única, 815,43 com limites fixos       | O exemplo roda com `exemplos/politica-v3.json` (mesmos 815,43) e ganha um resultado com a política v4; mais duas tabelas, as do envelope                        |

**Por quê:** o exemplo do enunciado é de Marina, de `CC-ENG-PLATAFORMA`, que na v4 não reembolsa
hospedagem e tem alimentação de R$ 75,00; rodado com `politica-v4.json`, o total deixa de ser R$ 815,43.
A tabela da seção 9 é do enunciado e não pode mudar, então ela passa a valer com uma política v3 em arquivo,
cujos números são os do padrão. Quando um centro de custo conhecido omite uma categoria (`CC-ADM` sem
hospedagem), cai no padrão: o financeiro escreveu `0.00` explícito para proibir a hospedagem de
`CC-ENG-PLATAFORMA`, o que só faz sentido se omitir não proibisse. Categoria que o padrão também não tem
(`representacao` fora do `CC-COMERCIAL`) não é da política, para que f-003 (R$ 190,00, Dani) não herde o limite
de outro centro de custo. A política e o câmbio são obrigatórios porque o envelope exige ler de fora; um
valor padrão embutido seria uma segunda fonte da política, o que a DT-002 já temia.

**O que isso invalidou:** DT-002 do plano (política como dado em código) e `Politica.V3` como única fonte;
`Politica`, `CategoriaPolitica`, `CategoriasPolitica` (T-002), `RegraCategoriaDaPolitica` (T-008),
`RegraNotaFiscal` (T-009), `AplicadorLimites` (T-013, T-014), `Motor` (T-015), `ComandoCalcular` (T-016),
`EscritorResultado` (T-005), e os testes que usam `Politica.V3`. O exemplo da T-017 e os casos da T-018 passam a
rodar com `exemplos/politica-v3.json`.

**Risco aceito:** o critério de ampliar só alimentação e transporte urbano continua vindo do código e não do
arquivo (o arquivo traz só o percentual; revisto na D-009); a vigência não tem data de fim.

**Tasks afetadas:** T-021 a T-032 (novas); T-002, T-003, T-004, T-005, T-008, T-009, T-010, T-013, T-014,
T-015, T-016, T-017 e T-018 têm código ou testes alterados.

**Custo:** previsto: 6 arquivos de documentação (`spec.md`, `plan.md`, `tasks.md`, `DECISIONS.md`,
`CLAUDE.md`, `README.md`) e cerca de 15 de código e teste. A contagem real vai para o `RELATORIO.md`.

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

**Revisado e confirmado pelo autor em 2026-12-22:** o critério do sinal de menos foi proposto pelo Claude, não escolhido pelo
autor. O sinal só conta colado ao número e não a uma palavra anterior, para que `Hotel Rio - 2 diarias`
(exemplo da própria spec) e `Hotel-2 diarias` continuem valendo 2. Estava como _A revisar_ na AMB-023; agora está _Decidida_.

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

| Regra           | De                                                 | Para                                                                    |
| --------------- | -------------------------------------------------- | ----------------------------------------------------------------------- |
| RN-001, AMB-016 | "Metade para cima"; sem dizer nada sobre negativos | O meio centavo vai para o centavo de maior módulo, também nos negativos |
| RN-001 (aceite) | `33.333` → 33,33 e `33.335` → 33,34                | Também `0.005` → 0,01 e `-45.005` → −45,01                              |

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

| Regra                              | De                                                                                              | Para                                                                                                                                                                 |
| ---------------------------------- | ----------------------------------------------------------------------------------------------- | -------------------------------------------------------------------------------------------------------------------------------------------------------------------- |
| RN-002 (AMB-020, **nova**)         | Ignorava caixa, acento e espaços nas pontas; `transporte urbano` era categoria fora da política | Espaços e caracteres que não são letra nem dígito, no meio do texto, viram `_`; `transporteurbano` continua fora da política. O padrão exato fica no `plan.md` (4.1) |
| RN-004, RN-011 (AMB-021, **nova**) | Hospedagem com check-in no período e diárias além de `fim` não estava registrada                | Vale a data do check-in: paga as diárias inteiras. Registrada como caso de borda e pergunta ao RH                                                                    |
| RN-008 (AMB-022, **nova**)         | "Número imediatamente antes de diaria(s) ou noite(s)"                                           | Número inteiro, espaços opcionais, palavra inteira `diária`, `noite` ou `pernoite`; decimal, número colado em letra e palavra maior não valem. Tabela de 15 exemplos |
| RN-006 (AMB-011)                   | Fornecedor comparado só sem caixa e espaços nas pontas; categoria sem padronizar                | Categoria e fornecedor comparados já padronizados (RN-002)                                                                                                           |
| RN-011, seção 4.2                  | `limite_aplicado` da hospedagem não definido                                                    | R$ 250,00 × diárias (`d-010` → 500,00)                                                                                                                               |
| Seção 9                            | Só `status`, `motivo` e valores                                                                 | Duas colunas novas: `em_viagem` e `limite_aplicado` (`d-010`, `d-011` e `d-013` em viagem)                                                                           |
| Seção 4.3 (**nova**)               | `justificativa` livre, com um exemplo                                                           | Um modelo de texto exato por `motivo`; a justificativa do `d-002` passou a citar a categoria                                                                         |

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

| Regra            | De                                                                     | Para                                                     |
| ---------------- | ---------------------------------------------------------------------- | -------------------------------------------------------- |
| RN-009 (AMB-018) | Toda hospedagem válida comprovava viagem, inclusive uma cópia recusada | Entre duplicadas, só a mantida comprova                  |
| RN-008 (AMB-019) | Qualquer número de diárias era aceito                                  | Número maior que os dias do período vale 1               |
| RN-012           | Não dizia se texto vazio era válido                                    | `id` vazio é inválido; os demais textos podem ser vazios |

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
