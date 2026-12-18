<script setup lang="ts">
import { RouterLink } from 'vue-router'
import { DIRECTIONS } from '@/constants/directions'
const VK_URL = 'https://vk.com/mountain_club_weekdays'
</script>
<template>
  <div>
    <section class="relative overflow-hidden bg-[#12291C] text-white">
      <div class="relative mx-auto max-w-6xl px-6 pb-20 pt-20">
        <p class="text-xs uppercase tracking-[0.2em] text-white/60">Новочеркасск, клуб с 1937 года</p>
        <h1 class="mt-6 max-w-3xl text-[44px] font-bold leading-tight">Горный клуб НПИ им. В. Овсянникова</h1>
        <p class="mt-6 max-w-2xl text-[17px] leading-relaxed text-white/80">
          Студенческий клуб в Новочеркасске. Готовим к походам и восхождениям: техника, безопасность и команда.
          Четыре направления — от пешего туризма до альпинизма.
        </p>
      </div>
    </section>

    <section class="mx-auto max-w-6xl px-6 py-16">
      <p class="text-xs uppercase tracking-[0.2em] text-pine">Направления</p>
      <h2 class="mt-4">Чем занимаемся</h2>
      <div class="mt-8 grid grid-cols-2 gap-6">
        <RouterLink v-for="d in DIRECTIONS" :key="d.code" :to="`/about/${d.code}`"
          class="hover-lift flex flex-col rounded-card border border-black/5 bg-surface p-6 transition-colors hover:border-pine/30">
          <h3 class="text-[20px] font-semibold text-pine">{{ d.name }}</h3>
          <p class="mt-2 text-sm text-muted">{{ d.short }}</p>
          <span class="mt-auto pt-4 text-[13px] font-medium text-secondary">Подробнее ↗</span>
        </RouterLink>
      </div>
    </section>

    <section class="bg-band">
      <div class="mx-auto max-w-6xl px-6 py-16">
        <p class="text-xs uppercase tracking-[0.2em] text-pine">Клуб</p>
        <div class="mt-4 grid grid-cols-2 gap-8">
          <div>
            <h2 class="text-[20px] font-semibold">Адрес</h2>
            <p class="mt-2 text-sm text-muted">ЮРГПУ (НПИ) им. В. Овсянникова<br>г. Новочеркасск, пл. Гагарина, 1</p>
          </div>
          <div>
            <h2 class="text-[20px] font-semibold">Соцсети</h2>
            <p class="mt-2 text-sm text-muted">Жизнь клуба — во ВКонтакте:</p>
            <a :href="VK_URL" target="_blank" rel="noopener noreferrer" class="mt-1 inline-block text-sm font-medium text-secondary underline underline-offset-4 hover:text-pine">vk.com/mountain_club_weekdays ↗</a>
          </div>
        </div>
        <div class="mt-10 flex flex-wrap gap-4">
          <RouterLink to="/events" class="rounded-control bg-pine px-6 py-3 font-semibold text-white hover:bg-pine/90">Смотреть события ↗</RouterLink>
          <RouterLink to="/register" class="rounded-control border border-pine/30 px-6 py-3 font-semibold text-pine hover:bg-pine/10">Вступить в клуб ↗</RouterLink>
        </div>
      </div>
    </section>
  </div>
</template>