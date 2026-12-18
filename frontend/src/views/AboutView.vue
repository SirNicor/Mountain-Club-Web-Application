<script setup lang="ts">
import { computed, onMounted, ref } from 'vue'
import { RouterLink } from 'vue-router'
import { useReferencesStore } from '@/stores/references'
import { useDirectionEvents } from '@/composables/useDirectionEvents'
import { useReveal } from '@/composables/useReveal'
import { ABOUT_COPY, initialsOf } from '@/content/aboutCopy'
import { formatDate } from '@/utils/format'
import SceneArt from '@/components/art/SceneArt.vue'
import SkeletonBlock from '@/components/ui/SkeletonBlock.vue'

const refs = useReferencesStore()
const dir = useDirectionEvents()
const root = ref<HTMLElement | null>(null)
useReveal(root)
onMounted(() => { dir.load(); refs.loadAll() })

const directions = computed(() =>
  [...refs.sportCategories].sort((a, b) => a.displayOrder - b.displayOrder))
const sceneOf = (code: string) => {
  const c = code.toLowerCase()
  if (c.includes('climb') || c.includes('скало')) return 'cliff'
  if (c.includes('orienteer') || c.includes('ориент')) return 'map'
  if (c.includes('mount') || c.includes('альп')) return 'ridge'
  return 'forest'
}
const copyOf = (code: string) => ABOUT_COPY.directions[code]
</script>
<template>
  <div ref="root">
    <section class="mx-auto max-w-6xl px-6 pt-10 pb-16">
      <nav aria-label="Хлебные крошки" class="text-sm text-muted">
        <RouterLink to="/" class="hover:text-pine">Главная</RouterLink>
        <span aria-hidden="true"> / </span>
        <span class="text-text">Свои люди. Настоящие маршруты.</span>
      </nav>
      <h1 class="reveal mt-6" data-reveal>{{ ABOUT_COPY.lead }}</h1>
      <p class="reveal mt-4 text-muted" data-reveal style="--d:120ms">{{ ABOUT_COPY.sub }}</p>
      <div class="reveal mt-10 h-[360px] overflow-hidden rounded-card shadow-[0_18px_40px_rgba(18,59,44,0.12)]" data-reveal style="--d:200ms">
        <SceneArt variant="team" :seed="11" />
      </div>
    </section>

    <section class="mx-auto max-w-6xl px-6 pb-20">
      <div class="grid grid-cols-2 gap-12">
        <div class="reveal" data-reveal>
          <p class="text-xs uppercase tracking-[0.2em] text-pine">С 2014 года</p>
          <h2 class="mt-4">{{ ABOUT_COPY.historyTitle }}</h2>
          <p class="mt-6 text-muted">{{ ABOUT_COPY.historyText }}</p>
        </div>
        <ul class="reveal" data-reveal style="--d:150ms">
          <li v-for="t in ABOUT_COPY.timeline" :key="t.year"
            class="flex items-baseline gap-6 border-b border-muted/20 py-4 last:border-0">
            <span class="w-14 shrink-0 text-[20px] font-semibold text-pine">{{ t.year }}</span>
            <span class="text-sm text-text">{{ t.text }}</span>
          </li>
        </ul>
      </div>
    </section>

    <section class="bg-band py-20">
      <div class="mx-auto max-w-6xl px-6">
        <p class="reveal text-xs uppercase tracking-[0.2em] text-pine" data-reveal>Люди клуба</p>
        <h2 class="reveal mt-4" data-reveal>{{ ABOUT_COPY.peopleTitle }}</h2>
        <div class="mt-10 grid grid-cols-3 gap-6">
          <article v-for="(p, i) in ABOUT_COPY.people" :key="p.name"
            class="reveal rounded-card border border-black/5 bg-surface p-6 shadow-sm transition-all duration-300 hover:-translate-y-1 hover:shadow-[0_18px_40px_rgba(18,59,44,0.12)]"
            data-reveal :style="{ '--d': `${i * 110}ms` }">
            <span class="flex h-12 w-12 items-center justify-center rounded-full bg-band text-sm font-semibold text-pine" aria-hidden="true">
              {{ initialsOf(p.name) }}
            </span>
            <h3 class="mt-5 text-[20px] font-semibold">{{ p.name }}</h3>
            <p class="mt-1 text-sm font-medium text-pine">{{ p.role }}</p>
            <p class="mt-3 text-sm text-muted">{{ p.note }}</p>
          </article>
        </div>
      </div>
    </section>

    <section class="mx-auto max-w-6xl px-6 py-20">
      <p class="reveal text-xs uppercase tracking-[0.2em] text-pine" data-reveal>Наши направления</p>
      <h2 class="reveal mt-4" data-reveal>{{ ABOUT_COPY.directionsTitle }}</h2>
      <div v-if="!refs.loaded && !refs.failed" class="mt-10 flex flex-col gap-10">
        <SkeletonBlock v-for="i in 4" :key="i" h="h-56" />
      </div>
      <div v-else class="mt-10 flex flex-col gap-14">
        <article v-for="(c, i) in directions" :key="c.id"
          class="reveal grid grid-cols-2 items-center gap-12" data-reveal :style="{ '--d': `${(i % 2) * 120}ms` }">
          <RouterLink :to="`/about/${c.code}`"
            class="group block h-[240px] overflow-hidden rounded-card shadow-sm" :class="i % 2 === 1 ? 'order-2' : ''">
            <SceneArt :variant="sceneOf(c.code)" :seed="c.id"
              class="h-full w-full transition-transform duration-500 group-hover:scale-105" />
          </RouterLink>
          <div :class="i % 2 === 1 ? 'order-1' : ''">
            <p class="text-xs uppercase tracking-[0.18em] text-pine">{{ copyOf(c.code)?.keywords ?? c.code }}</p>
            <h3 class="mt-3">
              <RouterLink :to="`/about/${c.code}`" class="transition-colors hover:text-pine">{{ c.name }}</RouterLink>
            </h3>
            <p class="mt-4 text-muted">{{ copyOf(c.code)?.theory ?? c.description }}</p>
            <p class="mt-4 inline-flex rounded-control bg-band px-3 py-1.5 text-xs font-medium text-pine">
              {{ copyOf(c.code)?.season ?? 'Сезон уточняется' }}
            </p>
            <p v-if="dir.firstFor.value(c.code)" class="mt-4 text-sm text-muted">
              <RouterLink :to="`/events/${dir.firstFor.value(c.code)!.id}`" class="font-medium text-text underline-offset-4 hover:text-pine hover:underline">
                {{ dir.firstFor.value(c.code)!.title }} · {{ formatDate(dir.firstFor.value(c.code)!.eventDate) }} ↗
              </RouterLink>
            </p>
          </div>
        </article>
      </div>
    </section>

    <section class="bg-sand py-20">
      <div class="mx-auto grid max-w-6xl grid-cols-2 items-center gap-12 px-6">
        <div class="reveal" data-reveal>
          <p class="text-xs uppercase tracking-[0.2em] text-pine">Стать частью команды</p>
          <h2 class="mt-4">{{ ABOUT_COPY.membershipTitle }}</h2>
          <p class="mt-6 text-muted">{{ ABOUT_COPY.membershipText }}</p>
        </div>
        <div class="reveal flex flex-col items-stretch gap-4" data-reveal style="--d:150ms">
          <RouterLink to="/register"
            class="inline-flex h-12 items-center justify-center gap-2 rounded-control bg-pine px-6 font-semibold text-white shadow-lg transition-all hover:-translate-y-0.5 hover:bg-pineDeep hover:shadow-xl">
            Создать аккаунт <span aria-hidden="true">↗</span>
          </RouterLink>
          <p class="text-sm text-muted">Есть вопросы об опыте или подготовке? Напиши hello@vnetropy.ru.</p>
          <RouterLink to="/about/safety" class="text-sm font-medium text-text underline-offset-4 hover:text-pine hover:underline">
            Правила клуба и безопасность ↗
          </RouterLink>
        </div>
      </div>
    </section>
  </div>
</template>