<script setup lang="ts">
import { computed, onMounted, ref, watch } from 'vue'
import { useRoute, RouterLink } from 'vue-router'
import { useReferencesStore } from '@/stores/references'
import { useDirectionEvents } from '@/composables/useDirectionEvents'
import { usePageContent } from '@/composables/usePageContent'
import { useReveal } from '@/composables/useReveal'
import { isStaticPageKey } from '@/content/pageKeys'
import { ABOUT_COPY } from '@/content/aboutCopy'
import EventCard from '@/components/events/EventCard.vue'
import SceneArt from '@/components/art/SceneArt.vue'
import ErrorState from '@/components/ui/ErrorState.vue'
import EmptyState from '@/components/ui/EmptyState.vue'
import SkeletonBlock from '@/components/ui/SkeletonBlock.vue'

const route = useRoute()
const refs = useReferencesStore()
const dir = useDirectionEvents()
const staticPage = usePageContent()
const root = ref<HTMLElement | null>(null)
useReveal(root)

const param = computed(() => String(route.params.direction ?? ''))
const category = computed(() =>
  refs.sportCategories.find((c) => c.code.toLowerCase() === param.value.toLowerCase()) ?? null)
const mode = computed<'loading' | 'direction' | 'static' | 'unknown'>(() => {
  if (!refs.loaded && !refs.failed) return 'loading'
  if (category.value) return 'direction'
  if (isStaticPageKey(param.value)) return 'static'
  return 'unknown'
})
const copy = computed(() => (category.value ? ABOUT_COPY.directions[category.value.name] : undefined))
const events = computed(() => (category.value ? dir.listFor.value(category.value.name, 3) : []))
const sceneOf = (code: string) => {
  const c = code.toLowerCase()
  if (c.includes('climb') || c.includes('скало')) return 'cliff'
  if (c.includes('orienteer') || c.includes('ориент')) return 'map'
  if (c.includes('mount') || c.includes('альп')) return 'ridge'
  return 'forest'
}
const paragraphs = computed(() =>
  staticPage.page.value ? staticPage.page.value.content.split(/\n{2,}/).map((s) => s.trim()).filter(Boolean) : [])

async function resolve() {
  await refs.loadAll()
  if (mode.value === 'static') await staticPage.load(param.value)
  if (mode.value === 'direction') await dir.load()
}
onMounted(resolve)
watch(param, resolve)
</script>
<template>
  <div ref="root" class="mx-auto max-w-6xl px-6 py-10">
    <nav aria-label="Хлебные крошки" class="text-sm text-muted">
      <RouterLink to="/" class="hover:text-pine">Главная</RouterLink>
      <span aria-hidden="true"> / </span>
      <RouterLink to="/about" class="hover:text-pine">О клубе</RouterLink>
      <span aria-hidden="true"> / </span>
      <span class="text-text">{{ category?.name ?? staticPage.page.value?.title ?? param }}</span>
    </nav>

    <div v-if="mode === 'loading'" class="mt-8 flex flex-col gap-8">
      <SkeletonBlock h="h-12" />
      <SkeletonBlock h="h-64" />
      <SkeletonBlock h="h-40" />
    </div>

    <template v-else-if="mode === 'direction' && category">
      <p class="reveal text-xs uppercase tracking-[0.18em] text-pine" data-reveal>{{ copy?.keywords ?? category.code }}</p>
      <h1 class="reveal mt-4" data-reveal>{{ category.name }}</h1>
      <div class="reveal mt-8 grid grid-cols-2 items-start gap-12" data-reveal style="--d:120ms">
        <div class="h-[300px] overflow-hidden rounded-card shadow-[0_18px_40px_rgba(18,59,44,0.12)]">
          <SceneArt :variant="sceneOf(category.code)" :seed="category.id" />
        </div>
        <div>
          <p class="text-muted">{{ copy?.theory ?? category.description }}</p>
          <p class="mt-5 inline-flex rounded-control bg-band px-3 py-1.5 text-xs font-medium text-pine">
            {{ copy?.season ?? 'Сезон уточняется' }}
          </p>
          <p v-if="category.mapUrl" class="mt-4 text-sm text-muted">Точка встречи уточняется у руководителя направления.</p>
        </div>
      </div>

      <section class="mt-16">
        <h2 class="reveal" data-reveal>Ближайшие события направления</h2>
        <div class="mt-8">
          <div v-if="dir.failed"><ErrorState message="Не удалось загрузить события направления" @retry="dir.load" /></div>
          <div v-else-if="!dir.pool" class="grid grid-cols-3 gap-6">
            <SkeletonBlock v-for="i in 3" :key="i" h="h-80" />
          </div>
          <EmptyState v-else-if="events.length === 0" title="Пока нет событий этого направления"
            text="Загляните в общий календарь — новые выезды появляются каждый сезон.">
            <RouterLink to="/events" class="mt-4 inline-flex h-10 items-center gap-2 rounded-control border border-pine/40 px-4 text-sm font-semibold text-pine hover:bg-pine/10">
              Все события ↗
            </RouterLink>
          </EmptyState>
          <div v-else class="grid grid-cols-3 gap-6">
            <div v-for="(e, i) in events" :key="e.id" class="reveal" data-reveal :style="{ '--d': `${i * 110}ms` }">
              <EventCard :event="e" />
            </div>
          </div>
        </div>
      </section>
    </template>

    <template v-else-if="mode === 'static'">
      <div v-if="staticPage.state === 'loading'" class="mt-8 flex flex-col gap-6">
        <SkeletonBlock h="h-12" />
        <SkeletonBlock h="h-48" />
      </div>
      <EmptyState v-else-if="staticPage.state === 'empty'" title="Страница ещё не опубликована"
        text="Клуб готовит этот раздел. Загляните позже или напишите нам." />
      <ErrorState v-else-if="staticPage.state === 'error'" message="Не удалось загрузить страницу" @retry="staticPage.load(param)" />
      <article v-else class="reveal mt-8 max-w-3xl" data-reveal>
        <h1>{{ staticPage.page.value?.title }}</h1>
        <div class="mt-6 flex flex-col gap-4 text-muted">
          <p v-for="(p, i) in paragraphs" :key="i">{{ p }}</p>
        </div>
      </article>
    </template>

    <EmptyState v-else title="Раздел не найден" text="Такого направления или страницы нет. Вернитесь к разделу о клубе.">
      <RouterLink to="/about" class="mt-4 inline-flex h-10 items-center gap-2 rounded-control border border-pine/40 px-4 text-sm font-semibold text-pine hover:bg-pine/10">
        О клубе ↗
      </RouterLink>
    </EmptyState>
  </div>
</template>