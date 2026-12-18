<script setup lang="ts">
import { computed } from 'vue'
import { RouterLink, useRoute } from 'vue-router'
import { findDirection } from '@/constants/directions'
const route = useRoute()
const code = computed(() => String(route.params.direction ?? ''))
const info = computed(() => findDirection(code.value))
</script>
<template>
  <div>
    <section v-if="info" class="relative overflow-hidden bg-[#12291C] text-white">
      <div class="relative mx-auto max-w-6xl px-6 pb-20 pt-20">
        <nav aria-label="Хлебные крошки" class="text-sm text-white/60">
          <RouterLink to="/" class="hover:text-white">Главная</RouterLink>
          <span aria-hidden="true"> / </span>
          <RouterLink to="/about" class="hover:text-white">О клубе</RouterLink>
          <span aria-hidden="true"> / </span>
          <span class="text-white">{{ info.name }}</span>
        </nav>
        <h1 class="mt-6 text-[44px] font-bold leading-tight">{{ info.name }}</h1>
        <p class="mt-6 max-w-2xl text-[17px] leading-relaxed text-white/80">{{ info.long }}</p>
      </div>
    </section>
    <p v-else class="mx-auto max-w-6xl px-6 pt-10 text-sm text-muted">
      Направление не найдено. <RouterLink to="/about" class="text-pine underline underline-offset-4">Все направления</RouterLink>
    </p>
    <section v-if="info" class="mx-auto max-w-6xl px-6 py-16">
      <div class="flex flex-wrap gap-4">
        <RouterLink to="/events" class="rounded-control bg-pine px-6 py-3 font-semibold text-white hover:bg-pine/90">Все события ↗</RouterLink>
        <RouterLink to="/about" class="rounded-control border border-pine/30 px-6 py-3 font-semibold text-pine hover:bg-pine/10">← Все направления</RouterLink>
      </div>
    </section>
  </div>
</template>