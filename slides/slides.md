---
theme: default
title: "Deploy Is Not Release: turning features off without a deploy"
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
<h1>Deploy Is Not Release: turning features off without a deploy</h1>
</div>

<p class="byline">Rodrigo Nascimento</p>

<!--
Slides are written in phase 4 (pt-BR). See .claude/skills/talk/phases/4-slides.md.
-->
