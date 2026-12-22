# Relatório — Desafio SDD

**Aluno:** `Pedro Henrique Silva Gusmão` · **Repositório:** `https://github.com/PGusmao/sdd-desafio` · **Data:** `18/12/2026`

> Isto não é redação. São **evidências**. Toda afirmação deve vir acompanhada de
> arquivo, hash de commit ou trecho de sessão exportada. Um parágrafo bonito sem
> evidência vale menos que uma frase curta com um hash.
>
> Vale 20 dos 100 pontos, e é a seção que mais separa notas.

---

## Delegação

_O que você fez, o que o Claude fez, e por que dividiu assim._

**A divisão:**

| Atividade                | Quem        | Por quê                                                                                                                                                                                                                                                                                  |
| ------------------------ | ----------- | ---------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------- |
| Identificar ambiguidades | Eu e Claude | Fiz uma analise inicial para identificar e definir um ponto de partida e deleguei ao claude analisar e tentar extrair outras ambiguidades que não encontrei na analise inicial. Resultado: 24 AMBs na spec; D-001 (3 buracos) e D-002 (7 lacunas, G1 a G7) vieram de levantamentos dele. |
| Decidir as ambiguidades  | EU          | Eu decidi todas as regras e revisei as propostas pelo claude para seguir o entendimento das regras. Exemplos: G1 a G7 respondi item a item (`05-revisao-refinamento-spec-ambiguidade.md`, linhas 133-146); os gaps da D-005 (`08-correcao-RNs-referente-diaria.md`, linhas 119-133).     |
| Escrever a spec          | Claude e Eu | O claude definiu a estrutura e eu fui corrigindo e revisando os detalhes. A spec passou por 5 versões (1.1 a 1.5) antes do envelope e por mais 4 depois (2.0 a 2.3), todas com entrada no `DECISIONS.md` (13 decisões, D-001 a D-013).                                                   |
| Desenhar a arquitetura   | Claude      | Defini apenas a stack e deixei livre a definição, pois tenha skill de arquitetura. Saiu o `plan.md` com 9 decisões técnicas (DT-001 a DT-009), cada uma com a alternativa descartada.                                                                                                    |
| Implementar              | Claude      | Com toda a definição já feita, e o uso de agentes seguindo tudo o que já estava descrito, implementar fica bem rapido. As tasks T-004 a T-019 foram commitadas entre 22:20 e 22:33 de 17/12 (`git log e92d9eb^..d2bd846`).                                                               |
| Escrever testes          | Claude      | Durante a implementação, já implementou os testes validando os use cases/ edge cases. São 566 testes (424 antes do envelope); os valores esperados vêm das tabelas de aceite da spec.                                                                                                    |
| Absorver o envelope      | Eu e Claude | Eu decidi as regras novas (D-006 a D-013) depois de revisar as propostas; o Claude reescreveu spec, plano e tasks e, com agentes em paralelo, executou as tasks T-021 a T-041. Resultado: spec 2.3, 41 tasks, 644 testes.                                                                |

**Onde deleguei e me arrependi:** <!-- REVISAR: rascunho montado a partir dos commits; ajuste ao que você sentiu -->
Pedi a mudança da RN-008 (D-004) diretamente, a partir de uma intuição minha ("retirar a leitura de noites" e
"validar zero e negativo", `07-implementacao-demais-tasks.md`, linha 2608), e deixei o Claude aplicar nos
quatro documentos na hora (`50e8ecd`, 17/12 23:06). No mesmo dia eu mesmo vi que tirar `noite` era um erro
e que a falha real era outra, e a D-005 reverteu parte da D-004 (`6d257d0`, 18/12 00:11, 65 minutos depois do commit da D-004).
Custo: a T-020 foi escrita duas vezes (a versão da spec 1.4 nunca chegou a ser executada) e o aceite dela
mudou de novo.

**Onde não deleguei e deveria ter delegado:** <!-- REVISAR: rascunho -->
O levantamento de casos de borda antes de mexer na regra. Na D-004 o Claude levantou três pontos antes de
editar; na D-005 eu pedi explicitamente "verifique se há outros gaps como este [...] só depois atualizaremos a
spec" (`08-correcao-RNs-referente-diaria.md`, linhas 18-19) e ele trouxe uma lista de oito itens (zero e negativo, absurdo ao lado
de válido, estouro de `int`, duplicata de hospedagem, sinal de menos Unicode e outros). Esse levantamento teria
antecipado, na primeira vez, boa parte do que a D-005 teve de corrigir.

**Usei subagentes / skills / MCP / hooks?** Usei agentes para a implementação das tarefas que permitiam ser paralelo,
solicitei ao claude para distribuir as tarefas para os agentes e valeu a pena pois adiantou muito da implementação.
Tenho algumas skills de arquitetura que auxiliaram na implementação. Em concreto: a onda 1 (T-004 a T-011 e
T-013, nove tasks) rodou em worktrees paralelos e foi integrada por cherry-pick na ordem dos números, com
`dotnet test` a cada uma (commits `e92d9eb` a `96a92ec`, 22:23 a 22:26; sessão `07-implementacao-demais-tasks.md`).
O `CLAUDE.md` do repositório fixa as convenções lidas em toda sessão.

---

## Descrição

_Como você transformou requisito ambíguo em requisito verificável._

Requisito escolhido: **"Hospedagem tem limite de R$ 250 por diária"** (política do RH, item 3). A entrada não
traz a quantidade de diárias; ela só existe na descrição em texto livre (RN-008).

**Versão 1 (minha primeira escrita):** primeira versão commitada, spec 1.1, `95b0674`.

> ```
> RN-008. Regra: numa despesa de hospedagem, a quantidade de diárias é o número em algarismos escrito
> imediatamente antes de "diaria(s)" ou "noite(s)" na descrição (ignorando maiúsculas e acentos).
> Sem esse padrão, com número zero ou com número maior que a quantidade de dias do período
> (de `inicio` a `fim`, inclusive), é 1. Havendo mais de um, vale o primeiro.
> Aceite: "Hotel Rio - 2 diarias" → 2; "Airbnb 3 noites" → 3; "Hotel centro" → 1;
> "Duas noites" → 1; num período de 31 dias, "31 noites" → 31 e "99999999 noites" → 1.
> ```

**Versão final:** spec 1.5, `6d257d0` (RN-008, `specs/001-motor-reembolso/spec.md`).

> ```
> RN-008. Regra: numa despesa de hospedagem, a quantidade de diárias é lida da descrição. Uma
> ocorrência é um número inteiro, em algarismos, seguido de uma destas palavras inteiras: diária,
> noite ou pernoite, no singular ou no plural, ou diariamente (ignorando maiúsculas e acentos). Os
> espaços entre o número e a palavra são opcionais. O número não pode fazer parte de uma palavra nem
> de um número decimal, e a palavra não pode continuar em outra letra. O número pode vir com sinal de
> menos colado a ele (-2), desde que o sinal não esteja colado à palavra anterior: `Hotel -2 diarias`
> é negativo; `Hotel-2 diarias` e `Hotel - 2 diarias` não.
>
> Sem nenhuma ocorrência na descrição, a quantidade é 1. Havendo ocorrências, cada uma só vale se
> for de 1 até a quantidade de dias do período: zero, negativo e acima disso são descartados, e vale
> a maior das que sobram. Havendo ocorrências e nenhuma valendo, a quantidade é inválida: a hospedagem
> é recusada (DIARIAS_INVALIDAS), não comprova viagem (RN-009) e não chega ao limite (RN-011).
> ```
>
> O aceite passou de 6 exemplos para uma tabela de 27 linhas, que viram `[Theory]`
> (`CalendarioViagemDiariasTests.RN008_ExemplosDaTabelaDaSpec`).

**O que estava ambíguo:** quatro coisas, cada uma uma AMB própria: (1) o que conta como "N diárias" (`2diarias`,
`3 pernoites`, `1,5 diarias`, `2 diariamente`: AMB-022); (2) o que fazer com zero, negativo e número absurdo
(AMB-019, AMB-023); (3) o que fazer quando a descrição tem mais de uma quantidade (`5 noites (2 diarias)`); (4) o que
fazer quando duas cópias da mesma hospedagem dizem quantidades diferentes (AMB-024). A versão 1 resolvia (3) com
"vale o primeiro", e por isso `0 noites e 2 diarias` pagava 1 diária mesmo declarando 2.

**Como percebi:** não foi teste quebrando nem pergunta espontânea do Claude. Foram três releituras minhas contra o
`despesas-exemplo.json` e a política: (a) ao cruzar o exemplo com as AMBs, o Claude apontou que `pernoite` e `2diarias`
não estavam cobertos (G7 da D-002, `3967580`); (b) ao reler a política vi que não há como pagar 0 diárias (D-004,
`50e8ecd`); (c) ao revisar o `d-013` ("Airbnb 3 noites") vi que o erro da D-004 era outro, e pedi o levantamento de gaps
(D-005; `08-correcao-RNs-referente-diaria.md`, linhas 9-19).

**Commit da mudança:** `95b0674` (v1) → `3967580` (spec 1.2, AMB-022) → `50e8ecd` (spec 1.4, D-004) → `6d257d0`
(spec 1.5, D-005) → `e0f3523` (código da T-020).

---

## Discernimento

_Onde o Claude errou e você pegou._

### Caso 1

**O que ele propôs:** que um número absurdo de diárias valesse 1 diária. Está na D-001 (`95b0674`, AMB-019: "número maior
que os dias do período vale 1"), e ele repetiu o mesmo padrão no levantamento da sessão 08: "`0 diarias e 99999999
pernoites` também vale 1, porque o 99999999 é positivo, só que absurdo" (`08-correcao-RNs-referente-diaria.md`, item 3 da
análise).

**Por que estava errado:** pagar 1 diária (até R$ 250,00) por uma descrição que se contradiz é supor o que o colaborador
não declarou. E o `vale o primeiro` da v1 fazia o contrário: ignorava um dado válido que estava na descrição (`0 noites e
2 diarias` pagava 1, não 2). Na versão final, o número inválido é descartado antes de escolher a maior, e se nada
sobra a hospedagem é recusada (`AMB-019` e `AMB-023` atuais).

**Como eu detectei:** li de novo o exemplo `d-013` ("Airbnb 3 noites") contra a regra e achei a falha ao pensar em
`0 diarias e 2 pernoites`. Na resposta ao levantamento do Claude escrevi: "quando Diarias_invalidas não deve valer
nenhuma diaria, pois são dados invalidos [...] (9999999999, -1, 0)" (linhas 119-133). Nota de honestidade: eu mesmo
tinha aceito a proposta na D-001 ("Aceitei as três propostas") e a D-004 foi uma correção minha que também estava
errada, então a detecção levou duas rodadas. Numa das respostas pedi que `Apto2 diarias` e `Duas diarias` também fossem
inválidas e voltei atrás duas mensagens depois (linhas 122-125 e 205-207, "sem diarias contaram como 1 por padrão").

**O que eu fiz:** abri a D-005, reescrevi RN-008, RN-006, RN-007 e RN-009 na spec 1.5 (`6d257d0`) e executei a T-020 (`e0f3523`):
`ExtrairDiarias` passou a devolver `int?`, nova `RegraDiariasValidas` e a mantida de hospedagem duplicada passou a ser a
de diárias válidas, com a nota da outra. O exemplo do enunciado não mudou (R$ 815,43).

**Onde está a evidência:** `docs/sessions/08-correcao-RNs-referente-diaria.md`, linhas 9-19 (gatilho), 119-133 e 205-208
(minhas decisões); `specs/001-motor-reembolso/DECISIONS.md`, D-005; `spec.md`, AMB-019 ("A versão 1.4 e as anteriores
liam esse caso como 1 diária (revisto em D-005)").

### Caso 2 _(opcional)_

**Padrão que eu notei:**
o Claude preenche lacunas da spec com um default no código ou no plano, sem avisar que era decisão. Três vezes isso apareceu
no registro: no D-003 o código já arredondava negativos "afastando-se de zero", e a spec dizia só "metade para cima"
("era regra decidida no código, não na spec", `513b088`); na T-004 o `id` repetido é comparado de forma exata (`D-1` ≠
`d-1`) e na T-016 a falha ao gravar sai com código 1, e nos dois casos o `tasks.md` registra "a spec não diz mais que
isso". Cada uma foi tratada pela regra 2 do desafio: levada à spec e ao `DECISIONS.md` (D-003) ou registrada como `Nota` da
task (T-004, T-016). Outro padrão: texto livre. Três das cinco mudanças de spec
(D-002, D-004, D-005) foram sobre como ler descrição em texto livre.

---

## Diligência

_O que você verificou antes de aceitar._

**Meu procedimento de verificação:** a cada task, `dotnet build` (avisos de compilação são erro, `TreatWarningsAsErrors`),
`dotnet test` e `dotnet format --verify-no-changes`, e uma mutação rápida no código para provar que o teste quebra
(registrado, por exemplo, em `06-implementacao-t001-t003.md`, T-003). Os valores esperados dos testes são copiados da
spec, nunca da saída do sistema (plano, seção 6; `T-017` compara o exemplo com a tabela da seção 9). Cada mudança de regra
é registrada no `DECISIONS.md` com o que ela invalidou, as tasks afetadas e o custo.

**Li o diff inteiro em que porcentagem das entregas?** Analisei, cerca de 60% das alterações de código e 85% dos diffs de spec: li e decidi cada mudança de spec (5 decisões, todas aprovadas por mim antes de
virarem texto); o diff de código das tasks paralelas foi integrado pelo Claude por cherry-pick, com `dotnet test` a cada
uma (sessão 07).

**O que aceitei sem verificar direito, e o que me custou:**
a regra "número absurdo vale 1" e "vale a primeira ocorrência" da v1 da RN-008 (D-001). Parecia razoável e a
suíte passava, porque o teste só repetia a regra. O custo foi a D-004 e a D-005: quatro documentos reescritos duas vezes
(`d2bd846..6d257d0`: 4 arquivos, +396/−104 linhas só em `specs/`) e a T-020 com 24 arquivos, +675/−98 (`e0f3523`), em
vez de a regra ter nascido certa.

**Testes: quem escreveu, e como você sabe que eles testam a coisa certa?** O Claude escreveu os testes, junto com o código,
e isso passa fácil. O que reduz o risco: (1) cada `RN-NNN` tem um teste com o caso do campo **Aceite** da spec, e as
tabelas da RN-002 e da RN-008 viram `[Theory]` linha a linha; (2) o teste de ponta a ponta compara o exemplo com a tabela
da seção 9 da spec (R$ 815,43); (3) mutação. O caso que provou o valor: na T-003 os testes passaram "de primeira", o Claude
mutou o arredondamento e só o caso extra `0,005` quebrou, porque o exemplo da spec (`33,335` → `33,34`) dá o mesmo
resultado em "metade para cima" e em "metade para par". Ou seja, o exemplo da **spec** era fraco, não só o teste. Resultado:
D-003, com `0,005` e `-45,005` no aceite (`513b088`, `fcfdb36`). Na T-020, 11 mutações no código novo (maior ocorrência,
zero, teto de dias, sinal de menos, `noite`, `diariamente`, nota herdada, ordem da regra, escolha da mantida, herança
da nota e dias de viagem) foram todas pegas pelos testes novos. Limite honesto: quem escreve código e teste é o mesmo agente, e as
mutações que ele escolhe são as que ele imagina.

**Revisão adversarial depois de "pronto" (D-013):** com o envelope absorvido e 566 testes verdes, pedi uma revisão que não
partisse do meu código: um agente separado, somente leitura, sem eu indicar os casos, comparou spec, enunciado lacrado e CLI e tentou quebrar a CLI com
entradas de borda (`7f0b8e6` tem o resultado em AMB-038 a AMB-044). Achou três bugs reproduzíveis que a suíte não via:
(1) o limite ampliado em viagem não era arredondado (limite 30,01 com 50% dava 45,015; cada item saía 45,02 e o
`total_reembolsavel` ficava 385,05 para itens que somavam 385,06, contra o critério "soma exata" da seção 9); (2) valor de 7e28 ou
check-in em `9999-12-31` derrubavam a CLI com stack trace em vez de código 1; (3) uma categoria de política que padroniza para vazio
fazia a categoria vazia de uma despesa ser paga. Mais quatro lacunas de spec (item `ignorado` virando "original" de duplicata,
`competencia` livre, cotação sem prazo, `--output` igual à entrada). A suíte verde não tinha pego nenhum, porque todos os testes
usavam limites "redondos" e valores comuns: o mesmo limite da lição do D-001. Corrigi na ordem do projeto: decisão D-013 e spec 2.3
primeiro, depois T-036 a T-041 (6 tasks, 7 arquivos de código, +150/−8 linhas; 7 de teste, +853). Os totais da seção 9 não
mudaram. Limite honesto: a revisão também foi feita por um agente de IA, e os tetos de valor e data (10¹², 1900 a 2100) e os nomes
dos códigos de erro foram escolhas do Claude que aprovei em bloco, sem consultar o RH; seguem na spec 2.3 como "A revisar" nas AMB-039, AMB-037 e AMB-044.

---

## O envelope

_A mudança de requisito do Dia 2._

O envelope pediu três coisas: (A) limites por centro de custo lidos de arquivo, (B) moeda estrangeira com câmbio da data da
despesa e (C) opcional, aprovação de itens acima de R$ 500. A (A) e a (B) entraram (D-006, D-007); a (C) não, por decisão minha
(D-008).

**Quantos arquivos toquei na mão:** 0 arquivos de código. Toda a mudança foi feita pelo Claude e pelos agentes; o que eu fiz foi
decidir (D-006 a D-012) e revisar. Fora isso, só este relatório.
**Quanto tempo levou:** spec, plano e tasks 2.0 commitados em 21/12 às 19:04 (`5400f5c`..`0c7a0c6`); código das T-021 a T-032
entre 00:39 e 00:51 de 22/12 (`d18cec4` a `92b58b9`), 12 minutos com agentes em paralelo. A spec 2.1 (D-009) saiu às 00:29 e a 2.2
(D-010 a D-012) às 01:15, e as T-033 a T-035 depois dela. A revisão adversarial (D-013) rodou à tarde: spec 2.3 às 17:35
(`7f0b8e6`) e as T-036 a T-041 entre 17:38 e 17:43.
**Diff de absorção:** 80 arquivos, +6.651/−612 linhas (`git diff 5400f5c^ HEAD --stat`). Divididos: código (`src/`) 29 arquivos,
+988/−173; testes 36 arquivos, +2.990/−115; spec, plano, tasks, `DECISIONS.md`, README e `CLAUDE.md` 6 arquivos, +1.276/−288 (o
restante são os fixtures do envelope, o exemplo de política e a sessão exportada). A suíte foi de 424 para 644 testes.

**Absorveu de graça:** as regras eliminatórias. `RegraMoedaComTaxa` e `RegraVigenciaDaPolitica` entraram como duas classes novas
que implementam `IRegraEliminatoria`, sem mexer nas outras; a ordem fica só no `Motor` (T-025, T-028). `RegraDuplicata` não mudou
(só o `ResolvedorDuplicatas` ganhou a moeda na chave, T-027). O arredondamento da RN-001 já existia e a conversão só o reaproveitou
(T-024). O texto de justificativa está todo em `ModelosJustificativa`, então os modelos novos e as mudanças de redação (D-009,
D-010) foram feitos em um lugar só. A hospedagem com limite zero e a ampliação em viagem passaram a valer por periodicidade
(`dia` ou `diaria`) em vez de por categoria, e uma categoria nova no arquivo (`representacao`) funcionou sem código novo.

**Resistiu:** a política fixa no código. `Politica.V3` e o `enum CategoriaPolitica` existiam em todo o `Core`, e a categoria passou
a ser texto lido de arquivo. Foi preciso um commit só para os contratos antes de paralelizar (T-021, `d18cec4`: 39 arquivos,
+412/−212, a maior parte migração mecânica de testes) e outro para integrar tudo no `Motor` (T-028, `64bcc08`). Essas duas tasks
não puderam ser paralelas. O `Motor` e a CLI precisaram de uma `PoliticaProvisoria` até a T-030 fechar o ciclo.

**Ordem em que fiz:** spec → plano → tasks → código, nesta ordem e em commits separados (`1e143a4`, `d0099fc`, `0c7a0c6`, depois
`d18cec4`). Depois do código ainda mudei de ideia duas vezes, e as duas vezes a spec foi corrigida antes do código: D-009
(a viagem também amplia a representação, `2fbedea`, antes da T-026 ser executada) e D-010 a D-012 (`d80983f`, spec 2.2, e só então
as T-033 a T-035) e D-013 (`7f0b8e6`, spec 2.3, e só então as T-036 a T-041). Nenhuma delas foi decidida no código.

**Se eu tivesse escrito a spec original sabendo desta mudança:**
Eu teria alterado algumas decisões para já iniciar o fluxo sem muitas alterações, como já deixar dinamico os centros_custo e deixar flexivel os valores das politicas.

**O que a spec me poupou, em concreto:** ela deu o critério de aceite de cada task (tabelas 9.1 a 9.4 e a seção 7) antes do código,
o que permitiu mandar cinco tasks em paralelo (T-022, T-023, T-024, T-027 e T-029) e depois duas (T-025 e T-026) sem que nenhum
agente precisasse perguntar nada; os esperados dos testes foram copiados da spec. Também apareceu uma dúvida que seria um bug
escondido: com acréscimo 0 a justificativa saía "ampliado em 0%". O agente da T-026 parou e relatou em vez de decidir, e eu
resolvi na spec (D-010). A mesma coisa com o formato da taxa (D-011).

**Referência já medida (não é o envelope):** a D-005 foi uma mudança de requisito que fiz em mim mesmo, depois do código
pronto, e dá uma ideia do custo. Spec, plano, tasks e `DECISIONS.md` primeiro (`6d257d0`, 18/12 00:11) e código depois
(`e0f3523`, 18/12 00:19). A absorção no código tocou 24 arquivos (+675/−98 linhas). Os totais da seção 9 não mudaram (R$ 815,43).

---

## Fechamento

**Para qual tamanho de projeto isto valeu a pena?** Para um problema com regras que interagem entre si e um exemplo de
referência, como este: 15 RNs, 44 AMBs, 13 decisões. A spec permitiu paralelizar nove tasks, com um único ajuste de contrato feito antes da
onda (`84428fc`), e achar sete lacunas antes de existir código (a D-002 não invalidou nenhuma linha). As mudanças que chegaram depois do código
(D-004 e D-005) custaram bem mais.

**Para qual não valeria?** Para um script de uma tarefa ou um protótipo descartável: toda mudança de regra tocou quatro
documentos (`spec.md`, `plan.md`, `tasks.md`, `DECISIONS.md`) antes de tocar uma linha de código.

**O que eu faria diferente:** pediria o levantamento de lacunas **antes** de editar a spec, desde a primeira mudança
(como fiz na D-005), e testaria cada regra de texto livre da spec com contraexemplos antes de aceitá-la, em vez de
descobrir pelo exemplo `d-013` depois do código pronto.

**A coisa mais desconfortável que aprendi sobre como eu trabalho com IA:** aceitei uma proposta do Claude porque ela parecia
razoável e o resultado que veio depois era consistente com ela (os testes passavam), e só percebi o erro ao reler um
exemplo do enunciado. A suíte verde não me protegeu, porque a regra errada estava na spec e o teste a repetia. E me mostrou que mesmo definindo ao maximo algumas coisas, é preciso tentar manter o maximo de controle sobre o que a IA pode trazer de forma "oculta" e que sem a devida atenção pode ser bastante prejudicial
