<script setup lang="ts">
import { computed, onMounted, ref } from 'vue'
import { RouterLink } from 'vue-router'
import { useReferencesStore } from '@/stores/references'
import { useHomeEvents } from '@/composables/useHomeEvents'
import { useReveal } from '@/composables/useReveal'
import EventCard from '@/components/events/EventCard.vue'
import SceneArt from '@/components/art/SceneArt.vue'
import ErrorState from '@/components/ui/ErrorState.vue'
import EmptyState from '@/components/ui/EmptyState.vue'
import SkeletonBlock from '@/components/ui/SkeletonBlock.vue'

const refs = useReferencesStore()
const { upcoming, past, upcomingFailed, pastFailed, load, loadUpcoming, loadPast } = useHomeEvents(3)
const root = ref<HTMLElement | null>(null)
useReveal(root)
onMounted(load)

const stats = computed(() => [
  { value: '12', label: 'лет на маршрутах' },
  { value: '240+', label: 'участников' },
  { value: String(refs.sportCategories.length || 4), label: 'направления' },
  { value: '60+', label: 'выездов в год' }
])
const directions = computed(() =>
  [...refs.sportCategories].sort((a, b) => a.displayOrder - b.displayOrder).slice(0, 4))
const dirScene = (code: string) => {
  const c = code.toLowerCase()
  if (c.includes('climb') || c.includes('скало')) return 'cliff'
  if (c.includes('orienteer') || c.includes('ориент')) return 'map'
  if (c.includes('mount') || c.includes('альп')) return 'ridge'
  return 'forest'
}
const values = [
  { title: 'Безопасность — сначала', text: 'Проверяем снаряжение, следим за погодой. Руководитель может изменить маршрут.', paths: ['M12 3l7 3v5c0 4.5-3 7.5-7 9-4-1.5-7-4.5-7-9V6l7-3z', 'M9 12l2 2 4-4'] },
  { title: 'Никого не оставляем', text: 'Темп выбираем по группе. Объясняем новичкам и помогаем на сложных участках.', paths: ['M9 11a3 3 0 100-6 3 3 0 000 6z', 'M17 11a2.5 2.5 0 100-5 2.5 2.5 0 000 5z', 'M3 20c0-3.3 2.7-6 6-6s6 2.7 6 6', 'M15 14c2.8 0 5 2.2 5 5'] },
  { title: 'После нас — только следы', text: 'Уносим мусор, бережём стоянки и уважаем тишину природных мест.', paths: ['M5 19C5 9 13 5 20 5c0 8-4 14-13 14', 'M5 19c3-5 7-8 11-9'] }
]
</script>
<template>
  <div ref="root">
    <section class="relative overflow-hidden bg-hero text-white">
      <div class="drift absolute inset-0 opacity-40">
        <SceneArt variant="karelia" :seed="7" />
      </div>
      <div class="absolute inset-0 bg-gradient-to-r from-hero via-hero/85 to-hero/30" />
      <div class="relative mx-auto max-w-6xl px-6 py-24 lg:py-28">
        <p class="hero-rise text-xs uppercase tracking-[0.2em] text-footertext" style="--d:0ms">Новочеркасск · клуб с 2014 года</p>
        <h1 class="hero-rise mt-6 max-w-3xl text-[56px] font-bold leading-[1.04]" style="--d:120ms">Жизнь начинается<br />вне тропы.</h1>
        <p class="hero-rise mt-6 max-w-xl text-lg text-footertext" style="--d:240ms">Идём в горы, открываем новые маршруты и находим своих. Вместе — дальше.</p>
        <div class="hero-rise mt-10 flex flex-wrap items-center gap-4" style="--d:360ms">
          <RouterLink to="/events"
            class="inline-flex h-12 items-center gap-2 rounded-control bg-surface px-6 font-semibold text-pineDeep shadow-lg transition-all hover:-translate-y-0.5 hover:bg-white hover:shadow-xl">
            Записаться на мероприятие <span aria-hidden="true">↗</span>
          </RouterLink>
          <RouterLink to="/about"
            class="inline-flex h-12 items-center gap-2 rounded-control border border-white/30 px-6 font-semibold text-white transition-colors hover:bg-white/10">
            Познакомиться с клубом <span aria-hidden="true">↗</span>
          </RouterLink>
        </div>
        <div class="hero-rise mt-20 flex items-center justify-between text-xs uppercase tracking-[0.15em] text-footertext/70" style="--d:480ms">
          <span>47°25′ N · 40°06′ E</span>
          <span>Карелия / осень 2026</span>
        </div>
      </div>
    </section>

    <section class="border-b border-black/5 bg-surface">
      <div class="mx-auto grid max-w-6xl grid-cols-4 gap-6 px-6 py-10">
        <div v-for="(s, i) in stats" :key="s.label" class="reveal" data-reveal :style="{ '--d': `${i * 90}ms` }">
          <p class="text-[40px] font-bold leading-none text-pine">{{ s.value }}</p>
          <p class="mt-2 text-sm text-muted">{{ s.label }}</p>
        </div>
      </div>
    </section>

    <section class="mx-auto max-w-6xl px-6 py-20">
      <div class="grid grid-cols-2 items-center gap-12">
        <div class="reveal" data-reveal>
          <p class="text-xs uppercase tracking-[0.2em] text-pine">01 / Люди важнее вершин</p>
          <h2 class="mt-4">Не турфирма. Команда единомышленников.</h2>
          <p class="mt-6 text-muted">«Вне тропы» — спортивный клуб для тех, кто любит движение и настоящую природу. Учимся, делимся опытом и ходим на маршруты, на которые хочется возвращаться. Опыт не обязателен: достаточно любопытства и желания идти вместе.</p>
          <RouterLink to="/about"
            class="mt-8 inline-flex h-11 items-center gap-2 rounded-control border border-pine/40 px-5 font-semibold text-pine transition-colors hover:bg-pine/10">
            История и команда <span aria-hidden="true">↗</span>
          </RouterLink>
        </div>
        <div class="reveal h-[320px] overflow-hidden rounded-card shadow-[0_18px_40px_rgba(18,59,44,0.12)]" data-reveal style="--d:150ms">
          <SceneArt variant="team" :seed="3" />
        </div>
      </div>
    </section>

    <section class="bg-band py-20">
      <div class="mx-auto max-w-6xl px-6">
        <div class="reveal flex items-end justify-between gap-6" data-reveal>
          <div>
            <p class="text-xs uppercase tracking-[0.2em] text-pine">02 / Календарь приключений</p>
            <h2 class="mt-4">Следующий шаг — наружу</h2>
          </div>
          <RouterLink to="/events"
            class="inline-flex h-11 shrink-0 items-center gap-2 rounded-control border border-pine/40 bg-surface/60 px-5 font-semibold text-pine transition-colors hover:bg-pine/10">
            Все события <span aria-hidden="true">↗</span>
          </RouterLink>
        </div>
        <div class="mt-10">
          <div v-if="upcomingFailed"><ErrorState message="Не удалось загрузить ближайшие события" @retry="loadUpcoming" /></div>
          <div v-else-if="!upcoming" class="grid grid-cols-3 gap-6">
            <SkeletonBlock v-for="i in 3" :key="i" h="h-80" />
          </div>
          <EmptyState v-else-if="upcoming.length === 0" title="Пока нет предстоящих событий" text="Загляните позже — календарь пополняется." />
          <div v-else class="grid grid-cols-3 gap-6">
            <div v-for="(e, i) in upcoming" :key="e.id" class="reveal" data-reveal :style="{ '--d': `${i * 110}ms` }">
              <EventCard :event="e" />
            </div>
          </div>
        </div>
      </div>
    </section>

    <section class="mx-auto max-w-6xl px-6 py-20">
      <div class="reveal" data-reveal>
        <p class="text-xs uppercase tracking-[0.2em] text-pine">03 / Найти своё</p>
        <h2 class="mt-4">Четыре пути к приключению</h2>
      </div>
      <div class="mt-10">
        <div v-if="refs.failed"><ErrorState message="Не удалось загрузить направления" @retry="refs.loadAll(true)" /></div>
        <div v-else-if="!refs.loaded" class="grid grid-cols-4 gap-6">
          <SkeletonBlock v-for="i in 4" :key="i" h="h-64" />
        </div>
        <EmptyState v-else-if="directions.length === 0" title="Направления пока не заданы" />
        <div v-else class="grid grid-cols-4 gap-6">
          <RouterLink v-for="(c, i) in directions" :key="c.id" :to="`/about/${c.code}`"
            class="group reveal block" data-reveal :style="{ '--d': `${i * 100}ms` }">
            <div class="h-40 overflow-hidden rounded-card shadow-sm">
              <SceneArt :variant="dirScene(c.code)" :seed="c.id"
                class="h-full w-full transition-transform duration-500 group-hover:scale-105" />
            </div>
            <h3 class="mt-4 text-[20px] font-semibold leading-snug transition-colors group-hover:text-pine">
              {{ c.name }} <span aria-hidden="true" class="inline-block text-muted transition-transform duration-300 group-hover:translate-x-0.5 group-hover:-translate-y-0.5">↗</span>
            </h3>
            <p class="mt-1 text-sm text-muted">{{ c.description }}</p>
            <p class="mt-2 text-xs text-muted/80">О клубе / {{ c.name }}</p>
          </RouterLink>
        </div>
      </div>
    </section>

    <section class="bg-sand py-20">
      <div class="mx-auto max-w-6xl px-6">
        <div class="reveal flex items-end justify-between gap-6" data-reveal>
          <div>
            <p class="text-xs uppercase tracking-[0.2em] text-pine">04 / Уже в нашей истории</p>
            <h2 class="mt-4">Маршруты, которые мы прошли</h2>
          </div>
          <RouterLink to="/events"
            class="inline-flex h-11 shrink-0 items-center gap-2 rounded-control border border-pine/40 bg-surface/60 px-5 font-semibold text-pine transition-colors hover:bg-pine/10">
            Все прошедшие события <span aria-hidden="true">↗</span>
          </RouterLink>
        </div>
        <div class="mt-10">
          <div v-if="pastFailed"><ErrorState message="Не удалось загрузить прошедшие события" @retry="loadPast" /></div>
          <div v-else-if="!past" class="grid grid-cols-3 gap-6">
            <SkeletonBlock v-for="i in 3" :key="i" h="h-80" />
          </div>
          <EmptyState v-else-if="past.length === 0" title="Прошедших событий пока нет" text="Первые отчёты появятся после ближайших выездов." />
          <div v-else class="grid grid-cols-3 gap-6">
            <div v-for="(e, i) in past" :key="e.id" class="reveal" data-reveal :style="{ '--d': `${i * 110}ms` }">
              <EventCard :event="e" past />
            </div>
          </div>
        </div>
      </div>
    </section>

    <section class="mx-auto max-w-6xl px-6 py-20">
      <div class="reveal" data-reveal>
        <p class="text-xs uppercase tracking-[0.2em] text-pine">05 / Как мы идём</p>
        <h2 class="mt-4">Приключения без лишнего риска</h2>
      </div>
      <div class="mt-10 grid grid-cols-3 gap-10">
        <div v-for="(v, i) in values" :key="v.title" class="reveal border-t border-muted/30 pt-6" data-reveal :style="{ '--d': `${i * 120}ms` }">
          <svg viewBox="0 0 24 24" class="h-7 w-7 text-pine" fill="none" stroke="currentColor" stroke-width="1.8" stroke-linecap="round" stroke-linejoin="round" aria-hidden="true">
            <path v-for="(d, j) in v.paths" :key="j" :d="d" />
          </svg>
          <h3 class="mt-4 text-[20px] font-semibold leading-snug">{{ v.title }}</h3>
          <p class="mt-3 text-sm text-muted">{{ v.text }}</p>
        </div>
      </div>
    </section>

    <section class="bg-mist py-20">
      <div class="mx-auto grid max-w-6xl grid-cols-2 items-center gap-12 px-6">
        <div class="reveal" data-reveal>
          <p class="text-xs uppercase tracking-[0.2em] text-pine">06 / Учимся вместе</p>
          <h2 class="mt-4">Хороший поход начинается с правильного рюкзака</h2>
          <p class="mt-6 text-muted">Что взять в осенний поход на два дня — без лишнего веса и забытых вещей.</p>
          <RouterLink to="/glossary"
            class="mt-8 inline-flex h-11 items-center gap-2 rounded-control border border-pine/40 bg-surface/70 px-5 font-semibold text-pine transition-colors hover:bg-pine/10">
            Читать в библиотеке <span aria-hidden="true">↗</span>
          </RouterLink>
        </div>
        <div class="reveal h-[280px] overflow-hidden rounded-card shadow-[0_18px_40px_rgba(18,59,44,0.12)]" data-reveal style="--d:150ms">
          <SceneArt variant="backpack" :seed="5" />
        </div>
      </div>
    </section>

    <section class="mx-auto max-w-4xl px-6 py-24">
      <div class="reveal" data-reveal>
        <p class="text-xs uppercase tracking-[0.2em] text-pine">07 / Свои люди</p>
        <blockquote class="mt-6 text-[32px] font-semibold leading-snug">«Я пришла в свой первый поход одна. Вернулась с друзьями и планами на следующую вершину.»</blockquote>
        <p class="mt-6 text-sm text-muted">Анна Морозова · участница клуба с 2023 года · 8 маршрутов</p>
      </div>
    </section>

    <section class="bg-gradient-to-br from-pineDeep via-pine to-pineBright py-20 text-white">
      <div class="mx-auto flex max-w-6xl items-center justify-between gap-10 px-6">
        <div class="reveal" data-reveal>
          <p class="text-xs uppercase tracking-[0.2em] text-footertext">08 / Начнём с знакомства</p>
          <h2 class="mt-4 text-white">Твоё место — в команде.</h2>
          <p class="mt-4 max-w-xl text-footertext">Опыт не обязателен. Достаточно любопытства, удобной обуви и желания идти вместе.</p>
        </div>
        <div class="reveal flex shrink-0 flex-col items-end gap-4" data-reveal style="--d:150ms">
          <RouterLink to="/register"
            class="inline-flex h-12 items-center gap-2 rounded-control bg-surface px-6 font-semibold text-pineDeep shadow-lg transition-all hover:-translate-y-0.5 hover:bg-white hover:shadow-xl">
            Присоединиться к клубу <span aria-hidden="true">↗</span>
          </RouterLink>
          <a href="mailto:hello@vnetropy.ru" class="text-sm text-footertext underline-offset-4 hover:text-white hover:underline">
            Есть вопросы? hello@vnetropy.ru <span aria-hidden="true">↗</span>
          </a>
        </div>
      </div>
    </section>
  </div>
</template>