---
theme: default
title: "Entregue código, controle funcionalidades"
colorSchema: auto
transition: slide-left
routerMode: hash   # GitHub Pages has no SPA fallback: /slides/12 would 404, /slides/#/12 works
fonts:
  sans: Inter
  mono: JetBrains Mono
  weights: '400,600,800'
drawings:
  persist: false
layout: default
class: title-slide
---

<div
  class="flex flex-col gap-[0.8rem]"
  v-motion
  :initial="{ y: 30, opacity: 0 }"
  :enter="{ y: 0, opacity: 1, transition: { delay: 150 } }"
>
<h1>Entregue código,<br><span class="accent">controle</span> funcionalidades</h1>
</div>

<p class="byline">Rodrigo Nascimento</p>

<!--
Sem agenda e sem definição. Vai direto para a história.
-->

---

# A branch que esperou

<p class="lead">Um parceiro novo vai mandar pedidos para a nossa API.</p>

<div class="grid grid-cols-3 gap-5 mt-8">
<div class="card">

### Dois meses

Construindo<br>`POST /partner/orders`

</div>
<div v-click class="card">

### Mais dois meses

Pronto, esperando o contrato ser assinado

</div>
<div v-click class="card card-accent">

### Dia do merge

Quatro meses de `main` pela frente

</div>
</div>

<!--
Um parceiro novo quer mandar pedidos. A gente cria o endpoint numa branch: validação, mapeamento, persistência, notificações. Dois meses de trabalho.
[click] Ficou pronto. E aí espera, porque o contrato não foi assinado. Mais dois meses.
[click] O contrato saiu. Agora é só fazer o merge.
-->

---

# A `main` não esperou

<v-clicks>

- Conflito em arquivo que você **nem tocou**
- Um pull request que ninguém consegue **revisar de verdade**
- Quatro meses de trabalho em **um deploy só**

</v-clicks>

<p v-click class="lead big !mt-8">Todo mundo aqui já teve uma branch assim.</p>

<!--
Enquanto a branch esperava, a main andou: dezenas de merges, uma classe renomeada, uma regra de validação nova.
[click] Conflito em arquivo que você nem tocou.
[click] Um pull request que ninguém consegue revisar de verdade.
[click] E tudo sai em um deploy só.
[click] Afirma, não pergunta.
Transição: "E o merge nem é a parte que dá medo. A parte que dá medo é o deploy."
-->

---

# Quanto maior o deploy, maior o estrago

<p class="lead">Um deploy, três mudanças:</p>

<div class="grid grid-cols-3 gap-5 mt-4">
<div class="card card-accent">

### Pedidos do parceiro

<span v-click="1">✘ Quebrou</span>

</div>
<div class="card">

### Correção no login

<span v-click="2">↺ Volta junto</span>

</div>
<div class="card">

### Relatório mais rápido

<span v-click="2">↺ Volta junto</span>

</div>
</div>

<p v-click="3" class="lead !mt-8">E quem criou uma branch a partir da <code>main</code> nesse meio-tempo<br>carrega commits que não existem mais lá.</p>

<!--
Quanto mais coisa sai junto, mais coisa pode quebrar junto. Em inglês chamam de "blast radius", o raio da explosão: o quanto é afetado quando algo dá errado.
[click] O endpoint do parceiro quebrou.
[click] O deploy inteiro volta. A correção no login e o relatório não tinham nada a ver, e voltam junto.
[click] E quem criou uma branch a partir da main nesse meio-tempo ficou com commits que não existem mais lá.
Falar em termos gerais.
-->

---
class: title-slide
---

# Deploys pequenos<br><span class="accent">quebram menos</span>.

<p class="lead big">E quando quebram, você sabe o que foi.</p>

<p v-click class="lead big !mt-6">Mas como entregar uma funcionalidade pela metade?</p>

<!--
Então a gente quer deploys pequenos.
[click] Só que a funcionalidade não está pronta. Como é que se entrega metade?
Deixa a pergunta no ar um instante.
-->

---

# Um `bool` no `appsettings` já ajuda

<<< @/../examples/01-hand-rolled-flag/src/HandRolledFlag/appsettings.json json {all|3}

<p v-click class="lead big !mt-6">O código vai para produção <em>desligado</em>.</p>

<!--
A solução óbvia, e ela leva a gente longe. O outro valor do arquivo fica para depois.
[click] PartnerOrdersReleased, false.
[click] Dá para fazer o merge do endpoint pela metade, e ele vai para produção desligado. A branch não precisa mais esperar.
-->

---

# Só que ligar é um deploy

<div class="cols">
<div class="card">

### Contrato assinado

Ligar o endpoint

<p v-click="1" class="lead">→ outro deploy</p>

</div>
<div class="card">

### Deu problema

Desligar o endpoint

<p v-click="2" class="lead">→ outro deploy</p>

</div>
</div>

<p v-click="3" class="lead big !mt-8">O valor viaja <em>junto com o código</em>.</p>

<!--
Onde isso para de funcionar. O contrato foi assinado, hora de ligar.
[click] É um deploy.
[click] Deu problema, hora de desligar. Outro deploy.
[click] Porque o arquivo com o valor vai junto com o código.
-->

---

# Configuração ou flag?

<div class="cols">
<div class="card">

### Configuração

Muda **com o deploy**

SSL, proxy, endereço do banco

</div>
<div v-click class="card card-accent">

### Flag

Muda **com a aplicação rodando**

Pedidos do parceiro: ligado ou desligado

</div>
</div>

<p v-click class="lead big !mt-8">Se mudar <em>deve</em> passar por um deploy, é configuração.</p>

<!--
Configuração muda com o deploy. SSL, proxy: lidos uma vez, quando a aplicação sobe. Mudar isso deve mesmo passar por um deploy. É a ferramenta certa para isso.
[click] Uma flag muda com a aplicação rodando. Ela não descreve o ambiente, ela descreve uma decisão.
[click] Um jeito de separar as duas.
Sem julgamento sobre como fazemos hoje.
Transição: "E se o valor não viajasse junto com o código?"
-->

---
class: title-slide
---

# Deploy não é <span class="accent">release</span>.

<div class="cols mt-6">
<div v-click class="card">

### Deploy

Colocar o **código** nos servidores

</div>
<div v-click class="card card-accent">

### Release

Colocar a **funcionalidade** na mão de quem usa

</div>
</div>

<!--
Devagar. Pausa depois da frase.
[click] Deploy é colocar código nos servidores.
[click] Release é colocar a funcionalidade na mão de quem usa.
São duas decisões, e podem acontecer em dois momentos.
-->

---

# A mesma funcionalidade, em partes

<div class="grid grid-cols-5 gap-3 mt-6">
<div class="card">

### Deploy 1

Validação

</div>
<div v-click="1" class="card">

### Deploy 2

Mapeamento

</div>
<div v-click="1" class="card">

### Deploy 3

Persistência

</div>
<div v-click="1" class="card">

### Deploy 4

Notificações

</div>
<div v-click="2" class="card card-accent">

### Contrato

Liga a flag

</div>
</div>

<div class="grid grid-cols-5 gap-3 mt-3 text-center">
<div class="card !py-2 col-span-4">Flag <b>desligada</b>: responde <code>404</code>, como se não existisse</div>
<div v-click="2" class="card card-accent !py-2 !px-2"><b>Ligada</b>: <code>202</code></div>
</div>

<p v-click="3" class="lead big !mt-6">Não existe dia do merge.</p>

<!--
A mesma história do começo, de outro jeito. A primeira parte, a validação, entra na main e vai para produção. A flag está desligada: quem chamar o endpoint recebe 404, como se ele não existisse.
[click] As outras partes, do mesmo jeito. Cada uma pequena, cada uma revisada, cada uma em produção.
[click] O contrato foi assinado. Alguém liga a flag, e o endpoint passa a responder 202: pedido aceito. Nenhum deploy.
[click] Não existe dia do merge.
-->

---

# O que a flag não esconde

<div class="cols">
<div class="card">

### Banco de dados

A tabela muda para todo mundo, com a flag ligada ou não

</div>
<div v-click class="card">

### Contrato da API

Quem já usa a API não pode quebrar

</div>
</div>

<p v-click class="lead big !mt-8">Cada deploy precisa ser <em>compatível com o anterior</em>.</p>

<!--
Uma ressalva rápida, para quem já pensou nisso. Mudança de banco não fica atrás de flag: a tabela muda para todo mundo.
[click] E o contrato público da API também não.
[click] Então cada deploy pequeno continua precisando ser compatível com o anterior.
-->

---

# Uma pergunta, a cada requisição

<p class="lead big !mb-2">"Essa flag está <em>ligada</em>?"</p>

<<< @/../examples/01-hand-rolled-flag/src/HandRolledFlag/FeatureFlags.cs#IFeatureFlags cs

<div v-click="1">

<p class="lead !mt-3 !mb-2">A resposta vem da configuração:</p>

<<< @/../examples/01-hand-rolled-flag/src/HandRolledFlag/FeatureFlags.cs#ConfigurationFeatureFlags cs {all|3,5-6|4,6}{at:2}

</div>

<!--
Uma flag feita à mão, sem biblioteca. A aplicação só sabe fazer uma pergunta: essa flag está ligada?
[click] A resposta vem da configuração do .NET.
[click] O detalhe que importa: lê de novo a cada requisição. Se guardasse o valor num campo, só mudaria reiniciando.
[click] E flag que ninguém configurou está desligada. Esquecer uma flag nunca expõe uma funcionalidade.
-->

---

# O endpoint só diz de qual flag precisa

<<< @/../examples/01-hand-rolled-flag/src/HandRolledFlag/PartnerOrders.cs#MapPartnerOrders cs {all|3}

<p v-click class="lead big !mt-8">Nenhum <code>if</code> no código do pedido.<br>Tirar a flag do endpoint é <em>apagar uma linha</em>.</p>

<!--
Aqui o endpoint.
[click] A flag de release: desligada, responde 404. A outra linha a gente vai precisar no sábado.
[click] O método que trata o pedido não sabe que flags existem. E no dia de tirar a flag daqui, é uma linha.
-->

---

# Um lugar só confere as flags

<<< @/../examples/01-hand-rolled-flag/src/HandRolledFlag/FeatureFlagGate.cs#UseFeatureFlags cs {all|5-6|8-9|10-11}

<!--
O porteiro: roda antes do endpoint, em toda requisição.
[click] Quais flags este endpoint exige?
[click] Alguma está desligada? Responde com o status dela, e acabou.
[click] Todas ligadas: a requisição segue.
Se perguntarem por que não um endpoint filter: ele roda depois de ler o corpo. Com JSON inválido, o endpoint desligado responderia 400 e mostraria que existe.
-->

---

# Teste também com a flag desligada

<<< @/../examples/01-hand-rolled-flag/tests/HandRolledFlag.Tests/PartnerOrdersTests.cs#Released_endpoint_accepts_orders cs

<div v-click>

<<< @/../examples/01-hand-rolled-flag/tests/HandRolledFlag.Tests/PartnerOrdersTests.cs#Unreleased_endpoint_looks_like_it_does_not_exist cs {4,6}

</div>

<!--
Com a flag ligada, o pedido é aceito.
[click] E com ela desligada, 404. Esse teste é tão importante quanto o outro: desligado é o que roda em produção até o dia do release.
-->

---

# A biblioteca da Microsoft faz o mesmo

````md magic-move
<<< @/../examples/01-hand-rolled-flag/src/HandRolledFlag/PartnerOrders.cs#MapPartnerOrders cs
<<< @/../examples/02-feature-management/src/LibraryFlag/PartnerOrders.cs#MapPartnerOrders cs
````

<p v-click class="lead !mt-8"><code>Microsoft.FeatureManagement</code> substitui o nosso porteiro.<br>A ideia não muda: uma flag, conferida em um lugar só.</p>

<!--
O nosso, feito à mão.
[click] E com a biblioteca da Microsoft. Sem a segunda flag, para o exemplo ficar menor.
[click] Ela substitui o código que a gente acabou de ver. Nada de novo na ideia.
Se o tempo estiver curto, encurtar aqui e no próximo slide, nunca nos testes.
-->

---

# A flag muda sem reiniciar a aplicação

<<< @/../examples/02-feature-management/tests/LibraryFlag.Tests/RuntimeSwitchTests.cs#Flag_changes_while_the_app_is_running cs {4-6|8|10-11|13-14}

<!--
O teste que mais importa hoje. A aplicação sobe uma vez só.
[click] Flag desligada: 404.
[click] Liga a flag. A próxima requisição já é aceita.
[click] Desliga, e volta para 404. Sem reiniciar e sem deploy.
Quem torna isso possível não é a biblioteca. O feito à mão também lê o valor toda vez. O que importa é onde o valor mora.
-->

---

# O valor da flag mora fora do deploy

<div class="flex items-stretch gap-2 mt-8">
<div class="card flex-1">

### Pessoa

Decide

</div>
<div class="self-center lead">→</div>
<div v-click="1" class="card flex-1">

### Tela

Liga e desliga

</div>
<div v-click="2" class="self-center lead">→</div>
<div v-click="2" class="card card-accent flex-1">

### Central

Guarda o valor

</div>
<div v-click="3" class="self-center lead">→</div>
<div v-click="3" class="card flex-1">

### Aplicação

Guarda uma cópia

</div>
<div v-click="4" class="self-center lead">→</div>
<div v-click="4" class="card flex-1">

### Requisição

`202` ou `404`

</div>
</div>

<p v-click="5" class="lead !mt-10"><b>E se a central cair?</b> A aplicação usa o último valor que conhece,<br>ou um padrão seguro. Decida qual antes.</p>

<!--
Uma pessoa decide.
[click] Muda numa tela. Já volto nela.
[click] A tela grava numa central: um serviço de configuração ou de flags. É aqui que o valor mora, fora do deploy.
[click] A aplicação busca o valor e guarda uma cópia, para não perguntar pela rede a cada requisição.
[click] E a próxima requisição já responde diferente. A aplicação não sabe quem mudou o valor, nem de onde.
[click] E se a central cair? Último valor conhecido ou padrão seguro. É uma decisão para tomar antes.
-->

---
class: title-slide
---

# Apps de celular<br>fazem isso <span class="accent">há anos</span>.

<p class="lead big">Uma versão nova depende da loja e de o usuário atualizar.<br>Ligar uma funcionalidade não precisa depender.</p>

<!--
Isso não é novidade. A funcionalidade vai desligada, liga quando o negócio pede, desliga quando algo quebra.
Dá para citar o pessoal de mobile em voz alta.
Transição: "Então o endpoint foi para o ar. O parceiro está feliz. Até que, num sábado..."
-->

---
class: title-slide
---

<p class="eyebrow">Sábado</p>

# 23:40

<p v-click class="lead big">Milhares de pedidos falsos em <code>POST /partner/orders</code>.</p>

<p v-click class="lead big">Só resta <em>desligar o endpoint</em>.</p>

<!--
Muda o ritmo: é uma história de novo.
[click] Alguém está inundando o endpoint do parceiro com pedidos falsos.
O rate limiting, que é um limite de requisições por cliente, não segurou. O firewall também não.
[click] Só resta desligar.
-->

---

# Quem consegue desligar o endpoint?

<div class="cols">
<div class="card">

### Valor junto com o código

<v-clicks at="1">

1. Acordar um desenvolvedor
2. Commit
3. Pipeline
4. Aprovações
5. Deploy

</v-clicks>

</div>
<div v-click="6" class="card card-accent">

### Valor fora do deploy

1. Desligar a flag

</div>
</div>

<!--
Com o valor viajando junto com o código:
[click] acorda um desenvolvedor,
[click] commit,
[click] pipeline,
[click] aprovações,
[click] deploy. E cada minuto disso é um minuto de ataque.
[click] Com o valor fora do deploy: desliga a flag.
-->

---

# O botão de emergência já estava lá

<<< @/../examples/01-hand-rolled-flag/src/HandRolledFlag/PartnerOrders.cs#MapPartnerOrders cs {all|4}

<p v-click class="lead big !mt-8"><em>Kill switch</em>: desliga na hora, sem deploy.</p>

<!--
Lembram desse código? A linha que eu pulei.
[click] A segunda flag. Desligada, o endpoint responde 503: existe, mas não agora.
[click] Isso é um kill switch, um botão de emergência.
-->

---

# Duas flags, duas vidas

<div class="cols">
<div class="card">

### Flag de release

Esconde o que não está pronto

**Vive semanas** e depois é apagada

Quem muda: o time, no lançamento

</div>
<div v-click class="card card-accent">

### Kill switch

Desliga numa emergência

**Vive enquanto o endpoint viver**

Quem muda: quem está cuidando da emergência

</div>
</div>

<p v-click class="lead !mt-8">Também existem flags de <b>experimento</b> (qual versão funciona melhor?)<br>e de <b>permissão</b> (quem pode usar?).</p>

<!--
A flag de release escondeu o endpoint. Vive semanas, e depois do lançamento é apagada.
[click] O kill switch vive enquanto o endpoint viver.
Tempos de vida diferentes, pessoas diferentes. Por isso, cuidados diferentes.
[click] Existem outros dois tipos: experimento e permissão. Ficam para outro dia.
-->

---

# Desligada, o que a API responde?

<div class="grid grid-cols-2 gap-4">
<div class="card">

### 404: não existe

Conta menos ao atacante. Parece definitivo.

</div>
<div v-click class="card">

### 503: agora não

Avisa que é temporário. O monitoramento vê.

</div>
<div v-click class="card">

### O comportamento antigo

A versão anterior responde. Ninguém percebe.

</div>
<div v-click class="card">

### Uma resposta parcial

Responde sem a parte desligada.

</div>
</div>

<p v-click class="lead big !mt-6">Qual você prefere? Decida <em>antes do sábado</em>.</p>

<!--
Quatro opções, sem certo ou errado. 404: natural para o que ainda não foi lançado. Num ataque, conta menos ao atacante, mas quem chama pode achar que é definitivo, e o monitoramento não vê nada de errado.
[click] 503: diz que é temporário. Com o cabeçalho Retry-After, diz até quando tentar de novo. E o monitoramento vê.
[click] Voltar ao comportamento antigo: quando a flag protege uma versão nova de algo que já existia.
[click] Resposta parcial: responde sem um campo, ou com dados guardados em cache.
[click] Qual combina com as nossas APIs? Dá para decidir flag por flag, mas antes de precisar.
Silêncio curto. Deixar pensarem.
Transição: "Eu falei em desligar a flag. Mas de quem é a mão?"
-->

---
class: title-slide
---

<p class="eyebrow">Sábado, 23:41</p>

# A segurança desliga o endpoint <span class="accent">por uma tela</span>.

<p v-click class="lead big">E ninguém liga para o desenvolvedor.</p>

<!--
A mesma noite, imaginando que essa tela existe. Quem está de plantão na segurança abre a tela e desliga. Segundos.
[click] E ninguém liga para o desenvolvedor.
Falar como possibilidade, não como plano.
-->

---

# De onde vem essa tela?

<div class="cols">
<div class="card">

### Pronta

Vem com um serviço de flags

✓ Costuma ter permissões e histórico

✘ Mais um serviço para pagar ou hospedar

</div>
<div v-click class="card">

### Nossa

Uma página interna que grava na central

✓ Só o que a gente precisa

✘ Login, permissões e histórico por nossa conta

</div>
</div>

<!--
Dois caminhos, cada um com o seu custo. Pronta: serviços de flags já vêm com a tela, e costumam ter permissões e histórico. O que vem exatamente varia de serviço para serviço, e de plano para plano. É mais um serviço para pagar ou hospedar.
Se pedirem nomes: LaunchDarkly, Unleash, Azure App Configuration. Sem recomendar nenhum.
[click] Ou a nossa: uma página interna pequena. Só o que a gente precisa, mas login, permissões e histórico a gente constrói.
-->

---

# A tela precisa explicar a flag

<p class="lead">São 23:40, e quem está de plantão nunca viu o código.</p>

<div class="card !mt-5">
<div class="grid grid-cols-[19rem_1fr] gap-y-4">
<div>O que esta flag controla?</div><div><b>Receber pedidos do parceiro</b><br>e não <code>PartnerOrdersAccepting</code></div>
<div v-click="1">O que acontece se eu desligar?</div><div v-click="1"><b>O parceiro recebe "tente mais tarde"</b></div>
<div v-click="2">Quem responde por ela?</div><div v-click="2"><b>Time de segurança</b></div>
<div v-click="3">Quem mexeu por último?</div><div v-click="3"><b>Ana, 12 de março, 10:15</b></div>
</div>
</div>

<p v-click="4" class="lead !mt-6">A tela torna fácil desligar. Falta tornar <em>seguro</em>.</p>

<!--
Pronta ou nossa, a tela é para quem está de plantão e nunca viu o código. Essa pessoa precisa decidir sozinha, às 23:40. A primeira pergunta: o que é isso? O nome em português claro, não o nome que está no código.
[click] O que acontece se eu desligar?
[click] Quem responde por ela?
[click] Quem mexeu por último, e quando?
[click] A tela torna fácil. Quatro coisas tornam seguro.
-->

---

# Quatro condições para uma flag segura

<v-clicks>

1. **Permissão e histórico:** quem pode mudar, quem mudou
2. **Um significado só**, para sempre
3. **O caminho desligado é testado**
4. **Flag de release tem data para sair**

</v-clicks>

<!--
[click] Quem pode mudar o quê, e quem mudou, quando.
[click] Cada flag significa uma coisa só, para sempre. Já conto uma história sobre isso.
[click] O caminho desligado é testado. A gente viu os testes.
[click] E a flag de release tem data para sair.
-->

---
class: title-slide
---

<p class="eyebrow">Permissão e histórico</p>

# "Isso não é um jeito de fugir da aprovação do deploy?"

<p v-click class="lead big">Não: a flag tem a <em>aprovação dela</em>,<br>do tamanho do que ela consegue fazer.</p>

<!--
A pergunta que alguém está pensando.
[click] Não. Mudar uma flag tem a própria aprovação, do tamanho do que ela faz. Desligar um endpoint numa emergência: uma pessoa autorizada, e fica registrado. Algo mais arriscado: duas pessoas.
-->

---

# Uma flag antiga ganhou outro significado

<p class="lead">Knight Capital, corretora americana, 1º de agosto de 2012</p>

<v-clicks>

- Código novo **reaproveita uma flag antiga**
- O código antigo dela, sem uso desde 2003, **ainda estava lá**
- Um dos oito servidores **fica sem o código novo**
- A flag é ligada. Naquele servidor, ela quer dizer **a coisa antiga**

</v-clicks>

<!--
Uma história real, documentada pela SEC, o órgão que fiscaliza o mercado financeiro dos Estados Unidos.
[click] Eles fazem deploy de código novo, que reaproveita uma flag antiga.
[click] Essa flag ligava uma função sem uso desde 2003. O código dela ainda estava lá.
[click] O deploy era manual. Um dos oito servidores ficou sem o código novo, e ninguém conferiu.
[click] Ligam a flag. Em sete servidores, ela quer dizer a coisa nova. No oitavo, a coisa antiga.
-->

---
class: title-slide
---

<div class="grid grid-cols-[1fr_1.35fr_1.6fr] gap-5 whitespace-nowrap">
<div>

# 45 min

<p class="lead">até parar</p>

</div>
<div v-click>

# 4 milhões

<p class="lead">de operações</p>

</div>
<div v-click>

# <span class="accent">US$ 460 mi</span>

<p class="lead">de prejuízo</p>

</div>
</div>

<p v-click class="lead big !mt-8">Uma flag que <em>mudou de significado</em>.<br>Um código morto que <em>ninguém apagou</em>.</p>

<p class="byline">Fonte: SEC, Release No. 34-70694, 2013. Valores aproximados.</p>

<!--
Devagar. Deixar cada número assentar.
Cerca de 45 minutos.
[click] Mais de 4 milhões de operações.
[click] Mais de 460 milhões de dólares.
[click] Sendo honesto: o deploy incompleto foi metade da causa. A nossa metade é esta: uma flag que mudou de significado, e um código morto que ninguém apagou.
-->

---

# Flag de release nasce com data para sair

<<< @/../examples/03-flag-expiry/src/FlagExpiry/Flags.cs#Flags cs {all|6|7}

<!--
Como não deixar uma flag esquecida. Todas ficam numa lista só.
[click] Flag de release tem RemoveBy, a data para sair. Sem a data, o código nem compila.
[click] O kill switch não tem data, porque ele fica. Tem um dono.
-->

---

# Passou da data? O build falha.

<<< @/../examples/03-flag-expiry/tests/FlagExpiry.Tests/FlagExpiryTests.cs#No_release_flag_is_overdue cs

<p v-click class="lead big !mt-8">Apagar a flag ou mudar a data: vira uma <em>decisão revisada</em>,<br>não um esquecimento.</p>

<!--
Um teste procura flags de release vencidas. Achou, o build falha.
[click] E aí o time tem duas saídas: apagar a flag, ou mudar a data num commit que alguém revisa. As duas valem.
-->

---

# Nem toda mudança precisa de uma flag

<p class="lead">Dispense a flag quando:</p>

<v-clicks>

- A mudança cabe em uma **branch curta**
- O valor só muda **com um deploy mesmo**
- O deploy já é **rápido e barato o bastante**

</v-clicks>

<p v-click class="lead big !mt-8">"Ainda não precisamos de flags" é uma resposta <em>válida</em>.</p>

<!--
Mudando de assunto: chega de data para sair. Agora, quando nem criar a flag. Toda flag tem custo: mais um caminho para testar, mais uma coisa para apagar.
[click] A mudança cabe numa branch de um ou dois dias? Não precisa.
[click] SSL, proxy: configuração. Não precisa.
[click] Se fazer deploy já é rápido e barato, talvez não precise.
[click] "Ainda não precisamos de flags" é uma resposta válida.
Transição: "Então vamos voltar para onde a gente começou."
-->

---

# As duas histórias, de novo

<div class="cols">
<div class="card">

### A funcionalidade

Não esperou em uma branch.

Esperou **na `main`, desligada**.

</div>
<div v-click class="card card-accent">

### Sábado, 23:40

O telefone **não tocou**.

</div>
</div>

<!--
O endpoint do parceiro não esperou o contrato numa branch. Esperou na main, desligado.
[click] E no sábado, às 23:40, o telefone não tocou.
-->

---
class: title-slide
---

# O deploy entrega código.<br>A flag controla<br>a <span class="accent">funcionalidade</span>.

<p v-click class="lead big">Entregue em partes pequenas, antes de ficar pronto.<br>Desligue em segundos, quando der errado.</p>

<!--
A mensagem final. Devagar.
[click] Separando os dois, dá para entregar em partes pequenas antes de ficar pronto, e desligar em segundos quando der errado.
Depois para de falar.
-->

---
class: title-slide
---

<p class="eyebrow">Vamos conversar</p>

# O que você gostaria de poder desligar sem um deploy?

<div class="mt-6">

**Artigo:** rodrigofnascimento.github.io/ship-code-switch-features<br>
**Repositório:** github.com/RodrigoFNascimento/ship-code-switch-features

</div>

<!--
Abre a conversa. Os exemplos do repositório servem de ponto de partida: cada um tem um tutorial no README.
-->
