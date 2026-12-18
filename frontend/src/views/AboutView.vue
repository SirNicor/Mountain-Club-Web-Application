<script setup lang="ts">
import { RouterLink } from "vue-router"
import EmptyState from "@/components/ui/EmptyState.vue"
</script>
<template>
  <div class="mx-auto max-w-6xl px-6 pt-10 pb-16">
    <nav aria-label="Хлебные крошки" class="text-sm text-muted">
      <RouterLink to="/" class="hover:text-pine">Главная</RouterLink>
      <span aria-hidden="true"> / </span>
      <span class="text-text">О клубе</span>
    </nav>
    <h1 class="mt-6">О клубе</h1>
    <p class="mt-4 text-muted">Горный клуб ЮРГПУ(НПИ) им. В. Овсянникова — студенческое сообщество, объединяющее любителей активного отдыха и горного туризма.</p>
    <div class="mt-10">
      <EmptyState title="Здесь будет описание" text="Мы ещё пишем этот раздел — загляните позже: расскажем об истории, людях и традициях клуба." />
    </div>
    <div class="mt-10">
      <h2 class="text-[24px] font-semibold">Направления</h2>
      <div class="mt-4 grid grid-cols-2 gap-4">
        <RouterLink to="/about/RockClimbing" class="rounded-card border border-black/5 bg-surface p-6 hover:bg-black/5">
          <h3 class="font-semibold text-pine">Скалолазание</h3>
          <p class="mt-2 text-sm text-muted">Здесь будет описание направления.</p>
        </RouterLink>
        <RouterLink to="/about/Hiking" class="rounded-card border border-black/5 bg-surface p-6 hover:bg-black/5">
          <h3 class="font-semibold text-pine">Пеший туризм</h3>
          <p class="mt-2 text-sm text-muted">Здесь будет описание направления.</p>
        </RouterLink>
        <RouterLink to="/about/Mountaineering" class="rounded-card border border-black/5 bg-surface p-6 hover:bg-black/5">
          <h3 class="font-semibold text-pine">Альпинизм</h3>
          <p class="mt-2 text-sm text-muted">Здесь будет описание направления.</p>
        </RouterLink>
        <RouterLink to="/about/Orienteering" class="rounded-card border border-black/5 bg-surface p-6 hover:bg-black/5">
          <h3 class="font-semibold text-pine">Ориентирование</h3>
          <p class="mt-2 text-sm text-muted">Здесь будет описание направления.</p>
        </RouterLink>
      </div>
    </div>
  </div>
</template>