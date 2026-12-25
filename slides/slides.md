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
**Entregue código, controle funcionalidades.**

Vou começar com uma história.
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
**A branch que esperou.**

**Um parceiro novo vai mandar pedidos para a nossa API.**

**Dois meses construindo `POST /partner/orders`.**

Validação, mapeamento, persistência e notificações.

[click] **Mais dois meses: pronto, esperando o contrato ser assinado.**

[click] **Dia do merge: quatro meses de `main` pela frente.**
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
**A `main` não esperou.**

Foram dezenas de merges, uma classe renomeada, uma regra de validação nova.

[click] **Conflito em arquivo que você nem tocou.**

[click] **Um pull request que ninguém consegue revisar de verdade.**

[click] **Quatro meses de trabalho em um deploy só.**

[click] **Todo mundo aqui já teve uma branch assim.**

E o merge nem é a parte que dá medo. A parte que dá medo é o deploy.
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
**Quanto maior o deploy, maior o estrago.**

Em inglês, isso se chama "blast radius", o raio da explosão: tudo o que é afetado quando algo dá errado.

**Um deploy, três mudanças: pedidos do parceiro, correção no login, relatório mais rápido.**

[click] **Quebrou.**

[click] **Volta junto. Volta junto.**

O login e o relatório não tinham nada a ver com o problema.

[click] **E quem criou uma branch a partir da `main` nesse meio-tempo carrega commits que não existem mais lá.**
-->

---
class: title-slide
---

# Deploys pequenos<br><span class="accent">quebram menos</span>.

<p class="lead big">E quando quebram, você sabe o que foi.</p>

<p v-click class="lead big !mt-6">Mas como entregar uma funcionalidade pela metade?</p>

<!--
**Deploys pequenos quebram menos.**

**E quando quebram, você sabe o que foi.**

[click] **Mas como entregar uma funcionalidade pela metade?**
-->

---

# Um `bool` no `appsettings` já ajuda

<<< @/../examples/01-hand-rolled-flag/src/HandRolledFlag/appsettings.json json {all|3}

<p v-click class="lead big !mt-6">O código vai para produção <em>desligado</em>.</p>

<!--
**Um `bool` no `appsettings` já ajuda.**

É a solução mais simples, e ela leva a gente longe.

[click] `PartnerOrdersReleased`, false.

[click] **O código vai para produção desligado.**

A branch não precisa mais esperar: dá para fazer o merge do endpoint pela metade.
-->

---

# Só que ligar é um deploy

<div class="cols">
<div class="card">

### Contrato assinado

Ligar o endpoint

<p v-click="1" class="lead">é outro deploy</p>

</div>
<div v-click="2" class="card">

### Deu problema

Desligar o endpoint

<p class="lead">é outro deploy</p>

</div>
</div>

<p v-click="3" class="lead big !mt-8">O valor viaja <em>junto com o código</em>.</p>

<!--
**Só que ligar é um deploy.**

**Contrato assinado: ligar o endpoint**

[click] **é outro deploy.**

[click] **Deu problema: desligar o endpoint é outro deploy.**

[click] **O valor viaja junto com o código.**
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

<p v-click class="lead big !mt-8">Se a mudança <em>deve</em> passar por um deploy, é configuração.</p>

<!--
**Configuração ou flag?**

**Configuração muda com o deploy: SSL, proxy, endereço do banco.**

Ela descreve o ambiente. Para isso, o `appsettings` é a ferramenta certa.

[click] **Flag muda com a aplicação rodando. Pedidos do parceiro: ligado ou desligado.**

Ela descreve uma decisão.

[click] **Se a mudança deve passar por um deploy, é configuração.**

E se o valor não viajasse junto com o código?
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
**Deploy não é release.**

[click] **Deploy: colocar o código nos servidores.**

[click] **Release: colocar a funcionalidade na mão de quem usa.**

São duas decisões, e elas podem acontecer em momentos diferentes.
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
**A mesma funcionalidade, em partes.**

**Deploy 1: validação.**

**Flag desligada: responde `404`, como se não existisse.**

[click] **Deploy 2: mapeamento. Deploy 3: persistência. Deploy 4: notificações.**

Cada parte é pequena, revisada, e já está em produção.

[click] **Contrato: liga a flag. Ligada: `202`.**

202 quer dizer pedido aceito. E ninguém fez deploy para isso.

[click] **Não existe dia do merge.**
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
**O que a flag não esconde.**

**Banco de dados: a tabela muda para todo mundo, com a flag ligada ou não.**

[click] **Contrato da API: quem já usa a API não pode quebrar.**

[click] **Cada deploy precisa ser compatível com o anterior.**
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
**Uma pergunta, a cada requisição.**

**"Essa flag está ligada?"**

Aqui é uma flag feita à mão, sem biblioteca. Essa interface é tudo o que a aplicação conhece.

[click] **A resposta vem da configuração:**

É a configuração do próprio .NET.

[click] O valor é lido de novo a cada requisição. Se ele ficasse guardado num campo, só mudaria reiniciando a aplicação.

[click] Uma flag que ninguém configurou está desligada. Esquecer uma flag nunca expõe uma funcionalidade.
-->

---

# O endpoint só diz de qual flag precisa

<<< @/../examples/01-hand-rolled-flag/src/HandRolledFlag/PartnerOrders.cs#MapPartnerOrders cs {all|3}

<p v-click class="lead big !mt-8">Nenhum <code>if</code> no código do pedido.<br>Tirar a flag do endpoint é <em>apagar uma linha</em>.</p>

<!--
**O endpoint só diz de qual flag precisa.**

[click] Esta é a flag de release. Desligada, o endpoint responde 404. A linha de baixo a gente vai usar daqui a pouco, no sábado.

[click] **Nenhum `if` no código do pedido.**

**Tirar a flag do endpoint é apagar uma linha.**
-->

---

# Um lugar só confere as flags

<<< @/../examples/01-hand-rolled-flag/src/HandRolledFlag/FeatureFlagGate.cs#UseFeatureFlags cs {all|5-6|8-9|10-11}

<!--
**Um lugar só confere as flags.**

É como um porteiro: roda antes do endpoint, em toda requisição.

[click] Primeiro, ele vê quais flags este endpoint exige.

[click] Se alguma está desligada, responde com o status dela, e a requisição para aqui.

[click] Se todas estão ligadas, a requisição segue.
-->

---

# Teste também com a flag desligada

<<< @/../examples/01-hand-rolled-flag/tests/HandRolledFlag.Tests/PartnerOrdersTests.cs#Released_endpoint_accepts_orders cs

<div v-click>

<<< @/../examples/01-hand-rolled-flag/tests/HandRolledFlag.Tests/PartnerOrdersTests.cs#Unreleased_endpoint_looks_like_it_does_not_exist cs {4,6}

</div>

<!--
**Teste também com a flag desligada.**

Com a flag ligada, o pedido é aceito.

[click] Com ela desligada, 404. Esse teste é tão importante quanto o outro: até o dia do release, desligada é o que roda em produção.
-->

---

# A biblioteca da Microsoft faz o mesmo

````md magic-move
<<< @/../examples/01-hand-rolled-flag/src/HandRolledFlag/PartnerOrders.cs#MapPartnerOrders cs
<<< @/../examples/02-feature-management/src/LibraryFlag/PartnerOrders.cs#MapPartnerOrders cs
````

<p v-click class="lead !mt-8"><code>Microsoft.FeatureManagement</code> substitui o nosso porteiro.<br>A ideia não muda: uma flag, conferida em um lugar só.</p>

<!--
**A biblioteca da Microsoft faz o mesmo.**

Este é o nosso, feito à mão.

[click] E este usa a biblioteca. O exemplo ficou só com a flag de release, para ser menor.

[click] **`Microsoft.FeatureManagement` substitui o nosso porteiro.**

**A ideia não muda: uma flag, conferida em um lugar só.**
-->

---

# A flag muda sem reiniciar a aplicação

<<< @/../examples/02-feature-management/tests/LibraryFlag.Tests/RuntimeSwitchTests.cs#Flag_changes_while_the_app_is_running cs {4-6|8|10-11|13-14}

<!--
**A flag muda sem reiniciar a aplicação.**

Neste teste, a aplicação sobe uma vez só.

[click] A flag começa desligada: 404.

[click] Liga a flag, e a próxima requisição já é aceita.

[click] Desliga, e volta para 404. Sem reiniciar e sem deploy.

O feito à mão também lê o valor toda vez. O que importa é onde o valor mora.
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

<p v-click="5" class="lead !mt-10"><b>E se a central cair?</b> A aplicação usa o último valor que conhece,<br>ou um padrão seguro. Decida antes qual dos dois.</p>

<!--
**O valor da flag mora fora do deploy.**

**Pessoa: decide.**

[click] **Tela: liga e desliga.**

[click] **Central: guarda o valor.**

A central é um serviço de configuração, ou um serviço de flags.

[click] **Aplicação: guarda uma cópia.**

Assim ela não precisa perguntar pela rede a cada requisição.

[click] **Requisição: `202` ou `404`.**

A aplicação não sabe quem mudou o valor, nem de onde.

[click] **E se a central cair? A aplicação usa o último valor que conhece, ou um padrão seguro. Decida antes qual dos dois.**
-->

---
class: title-slide
---

# Apps de celular<br>fazem isso <span class="accent">há anos</span>.

<p class="lead big">Versão nova: a loja aprova, o usuário atualiza.<br>Funcionalidade nova: <em>é só ligar</em>.</p>

<!--
**Apps de celular fazem isso há anos.**

**Versão nova: a loja aprova, o usuário atualiza.**

**Funcionalidade nova: é só ligar.**

Então o nosso endpoint foi para o ar, e o parceiro está feliz. Até que chega um sábado.
-->

---
class: title-slide
---

<p class="eyebrow">Sábado</p>

# 23:40

<p v-click class="lead big">Milhares de pedidos falsos em <code>POST /partner/orders</code>.</p>

<p v-click class="lead big">Só resta <em>desligar o endpoint</em>.</p>

<!--
**Sábado, 23:40.**

[click] **Milhares de pedidos falsos em `POST /partner/orders`.**

O limite de requisições por cliente não segurou. O firewall também não.

[click] **Só resta desligar o endpoint.**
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
**Quem consegue desligar o endpoint?**

**Valor junto com o código:**

[click] **Acordar um desenvolvedor.**

[click] **Commit.**

[click] **Pipeline.**

[click] **Aprovações.**

[click] **Deploy.**

E cada minuto disso é mais um minuto de ataque.

[click] **Valor fora do deploy: desligar a flag.**
-->

---

# O botão de emergência já estava lá

<<< @/../examples/01-hand-rolled-flag/src/HandRolledFlag/PartnerOrders.cs#MapPartnerOrders cs {all|4}

<p v-click class="lead big !mt-8"><em>Kill switch</em>: desliga na hora, sem deploy.</p>

<!--
**O botão de emergência já estava lá.**

É o mesmo código de antes.

[click] Esta é a segunda flag. Desligada, o endpoint responde 503: ele existe, mas agora não.

[click] **Kill switch: desliga na hora, sem deploy.**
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
**Duas flags, duas vidas.**

**Flag de release: esconde o que não está pronto. Vive semanas e depois é apagada. Quem muda: o time, no lançamento.**

[click] **Kill switch: desliga numa emergência. Vive enquanto o endpoint viver. Quem muda: quem está cuidando da emergência.**

Por isso, cada uma pede um cuidado diferente.

[click] **Também existem flags de experimento (qual versão funciona melhor?) e de permissão (quem pode usar?).**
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
**Desligada, o que a API responde?**

São quatro opções, e nenhuma é a certa para tudo.

**404: não existe. Conta menos ao atacante. Parece definitivo.**

É natural para o que ainda não foi lançado. Numa emergência, quem chama pode achar que o endpoint acabou.

[click] **503: agora não. Avisa que é temporário. O monitoramento vê.**

Dá para dizer até quando tentar de novo, com o cabeçalho `Retry-After`.

[click] **O comportamento antigo: a versão anterior responde. Ninguém percebe.**

Funciona quando a flag protege uma versão nova de algo que já existia.

[click] **Uma resposta parcial: responde sem a parte desligada.**

[click] **Qual você prefere? Decida antes do sábado.**

E a escolha pode ser diferente para cada flag.
-->

---
class: title-slide
---

<p class="eyebrow">Sábado, 23:41</p>

# A segurança desliga o endpoint <span class="accent">por uma tela</span>.

<p v-click class="lead big">E ninguém liga para o desenvolvedor.</p>

<!--
**Sábado, 23:41.**

**A segurança desliga o endpoint por uma tela.**

Imaginem que essa tela existe. Quem está de plantão abre, desliga, e pronto: segundos.

[click] **E ninguém liga para o desenvolvedor.**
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
**De onde vem essa tela?**

**Pronta: vem com um serviço de flags.**

**Costuma ter permissões e histórico.**

**Mais um serviço para pagar ou hospedar.**

O que vem incluído varia de serviço para serviço, e de plano para plano.

[click] **Nossa: uma página interna que grava na central.**

**Só o que a gente precisa.**

**Login, permissões e histórico por nossa conta.**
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
**A tela precisa explicar a flag.**

**São 23:40, e quem está de plantão nunca viu o código.**

**O que esta flag controla? Receber pedidos do parceiro, e não `PartnerOrdersAccepting`.**

[click] **O que acontece se eu desligar? O parceiro recebe "tente mais tarde".**

[click] **Quem responde por ela? Time de segurança.**

[click] **Quem mexeu por último? Ana, 12 de março, 10:15.**

[click] **A tela torna fácil desligar. Falta tornar seguro.**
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
**Quatro condições para uma flag segura.**

[click] **Permissão e histórico: quem pode mudar, quem mudou.**

[click] **Um significado só, para sempre.**

Daqui a pouco eu conto uma história sobre isso.

[click] **O caminho desligado é testado.**

São os testes que a gente viu agora há pouco.

[click] **Flag de release tem data para sair.**
-->

---
class: title-slide
---

<p class="eyebrow">Permissão e histórico</p>

# "Isso não é um jeito de fugir da aprovação do deploy?"

<p v-click class="lead big">Não: a flag tem a <em>aprovação dela</em>,<br>do tamanho do que ela consegue fazer.</p>

<!--
**Permissão e histórico.**

**"Isso não é um jeito de fugir da aprovação do deploy?"**

[click] **Não: a flag tem a aprovação dela, do tamanho do que ela consegue fazer.**

Para desligar um endpoint numa emergência, basta uma pessoa autorizada, e fica registrado. Para algo mais arriscado, podem ser duas pessoas.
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
**Uma flag antiga ganhou outro significado.**

**Knight Capital, corretora americana, 1º de agosto de 2012.**

É uma história real, documentada pela SEC, o órgão que fiscaliza o mercado financeiro dos Estados Unidos.

[click] **Código novo reaproveita uma flag antiga.**

[click] **O código antigo dela, sem uso desde 2003, ainda estava lá.**

[click] **Um dos oito servidores fica sem o código novo.**

O deploy era manual, e ninguém conferiu.

[click] **A flag é ligada. Naquele servidor, ela quer dizer a coisa antiga.**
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
**45 min até parar.**

[click] **4 milhões de operações.**

[click] **US$ 460 mi de prejuízo.**

[click] **Uma flag que mudou de significado. Um código morto que ninguém apagou.**

O deploy incompleto foi metade da causa. Esta é a outra metade.
-->

---

# Flag de release nasce com data para sair

<<< @/../examples/03-flag-expiry/src/FlagExpiry/Flags.cs#Flags cs {all|6|7}

<!--
**Flag de release nasce com data para sair.**

Todas as flags ficam numa lista só.

[click] A flag de release tem `RemoveBy`, a data para sair. Sem a data, o código nem compila.

[click] O kill switch não tem data, porque ele fica. O que ele tem é um dono.
-->

---

# Passou da data? O build falha.

<<< @/../examples/03-flag-expiry/tests/FlagExpiry.Tests/FlagExpiryTests.cs#No_release_flag_is_overdue cs

<p v-click class="lead big !mt-8">Apagar a flag ou mudar a data é uma <em>decisão revisada</em>,<br>não um esquecimento.</p>

<!--
**Passou da data? O build falha.**

Este teste procura flags de release vencidas.

[click] **Apagar a flag ou mudar a data é uma decisão revisada, não um esquecimento.**

As duas saídas valem.
-->

---

# Nem toda mudança precisa de uma flag

<p class="lead">Dispense a flag quando:</p>

<v-clicks>

- A mudança cabe em uma **branch curta**
- O valor só precisa mudar **com um deploy**
- O deploy já é **rápido e barato o bastante**

</v-clicks>

<p v-click class="lead big !mt-8">"Ainda não precisamos de flags" é uma resposta <em>válida</em>.</p>

<!--
**Nem toda mudança precisa de uma flag.**

Toda flag tem um custo: mais um caminho para testar, mais uma coisa para apagar.

**Dispense a flag quando:**

[click] **A mudança cabe em uma branch curta.**

Um ou dois dias, por exemplo.

[click] **O valor só precisa mudar com um deploy.**

É o caso do SSL e do proxy.

[click] **O deploy já é rápido e barato o bastante.**

[click] **"Ainda não precisamos de flags" é uma resposta válida.**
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
**As duas histórias, de novo.**

**A funcionalidade não esperou em uma branch. Esperou na `main`, desligada.**

[click] **Sábado, 23:40: o telefone não tocou.**
-->

---
class: title-slide
---

# O deploy entrega código.<br>A flag controla<br>a <span class="accent">funcionalidade</span>.

<p v-click class="lead big">Entregue em partes pequenas, antes de ficar pronto.<br>Desligue em segundos, quando der errado.</p>

<!--
**O deploy entrega código. A flag controla a funcionalidade.**

[click] **Entregue em partes pequenas, antes de ficar pronto. Desligue em segundos, quando der errado.**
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
**Vamos conversar.**

**O que você gostaria de poder desligar sem um deploy?**

O artigo e o repositório estão aqui na tela. Cada exemplo do repositório tem um tutorial no README.
-->
