<script setup lang="ts">
import { computed, onMounted } from 'vue'
import { RouterLink } from 'vue-router'
import { useHomeFeed } from '@/composables/useHomeFeed'
import { useHomeMedia } from '@/composables/useHomeMedia'
import { useDirectionEvents } from '@/composables/useDirectionEvents'
import { useReferencesStore } from '@/stores/references'
import { formatDate } from '@/utils/format'
import { difficultyColor } from '@/constants/ui'
import MountainArt from '@/components/ui/MountainArt.vue'
import HomePhoto from '@/components/ui/HomePhoto.vue'

const refs = useReferencesStore()
const { upcoming, past, loading, failed, load, coverOf } = useHomeFeed()
const { items: mediaItems, loading: mediaLoading, failed: mediaFailed, load: loadMedia } = useHomeMedia()
const dir = useDirectionEvents()
const firstFor = dir.firstFor

const directions = computed(() => refs.sportCategories ?? [])
const hasUpcoming = computed(() => (upcoming.value ?? []).length > 0)
const hasPast = computed(() => (past.value ?? []).length > 0)

onMounted(() => {
  void refs.loadAll()
  void load()
  void dir.load()
  void loadMedia()
})
</script>
<template>
  <div>
    <section class="relative overflow-hidden bg-[#12291C] text-white">
      <HomePhoto name="hero" eager img-class="absolute inset-0 h-full w-full object-cover">
        <MountainArt variant="hero" />
        <template #overlay>
          <div class="absolute inset-0 bg-gradient-to-r from-[#12291C]/85 via-[#12291C]/45 to-[#12291C]/15"></div>
        </template>
      </HomePhoto>
      <div class="relative mx-auto max-w-6xl px-6 pb-28 pt-24">
        <p class="text-xs uppercase tracking-[0.2em] text-white/60">Новочеркасск, клуб с 1937 года</p>
        <h1 class="mt-6 max-w-3xl text-[56px] font-bold leading-[1.05]">Жизнь начинается в горах.</h1>
        <p class="mt-6 max-w-xl text-[17px] leading-relaxed text-white/75">Идём в горы, открываем новые маршруты и находим своих. Вместе — дальше.</p>
        <div class="mt-10 flex flex-wrap gap-4">
          <RouterLink to="/events" class="rounded-control bg-surface px-6 py-3 font-semibold text-pine hover:bg-bg">Записаться на мероприятие ↗</RouterLink>
          <RouterLink to="/about" class="rounded-control border border-white/35 px-6 py-3 font-semibold text-white hover:bg-white/10">Познакомиться с клубом ↗</RouterLink>
        </div>
      </div>
    </section>

    <section class="mx-auto max-w-6xl px-6 py-16">
      <div class="grid grid-cols-2 items-center gap-12">
        <div>
          <p class="text-xs uppercase tracking-[0.2em] text-pine">01 / Люди важнее вершин</p>
          <h2 class="mt-4">Не просто секция. Команда единомышленников.</h2>
          <p class="mt-4 text-muted">Горный клуб НПИ — спортивный клуб для тех, кто любит движение и настоящую природу.</p>
          <p class="mt-3 text-muted">Опыт не обязателен. Достаточно желания. Всему остальному научим.</p>
        </div>
        <div class="rounded-card bg-gradient-to-br from-pine/15 via-band to-secondary/15 p-10">
          <HomePhoto name="about" img-class="max-h-72 w-full rounded-control object-contain">
            <MountainArt variant="card" />
          </HomePhoto>
          <p class="mt-6 text-center text-sm font-medium text-pine">Горный клуб НПИ им. В. Овсянникова</p>
        </div>
      </div>
    </section>

    <section class="border-y border-black/5 bg-surface">
      <div class="mx-auto max-w-6xl px-6 py-16">
        <div class="flex items-end justify-between gap-6">
          <div>
            <p class="text-xs uppercase tracking-[0.2em] text-pine">02 / Календарь выездов</p>
            <h2 class="mt-4">Ближайшие выезды и тренировки</h2>
          </div>
          <RouterLink to="/events" class="rounded-control border border-pine/30 px-4 py-2 text-sm font-medium text-pine hover:bg-pine/10">Все события ↗</RouterLink>
        </div>

        <div v-if="loading" class="mt-8 grid grid-cols-3 gap-6">
          <div v-for="i in 3" :key="i" class="h-64 animate-pulse rounded-card bg-black/5"></div>
        </div>
        <div v-else-if="failed" class="mt-8 rounded-card border border-black/5 bg-bg p-8 text-center">
          <p class="text-text">Не удалось загрузить события.</p>
          <button class="mt-3 rounded-control bg-pine px-4 py-2 text-sm font-semibold text-white" @click="load()">Повторить</button>
        </div>
        <p v-else-if="!hasUpcoming" class="mt-8 rounded-card border border-black/5 bg-bg px-5 py-10 text-center text-sm text-muted">
          Ближайших выездов пока нет — загляните в календарь позже.
        </p>
        <div v-else class="mt-8 grid grid-cols-3 gap-6">
          <RouterLink v-for="e in upcoming" :key="e.id" :to="`/events/${e.id}`"
            class="flex flex-col overflow-hidden rounded-card border border-black/5 bg-bg transition-colors hover:border-pine/30">
            <span class="relative flex h-36 items-end justify-center overflow-hidden bg-gradient-to-br from-pine/25 via-band to-secondary/20">
              <img v-if="coverOf(e)" :src="coverOf(e)" :alt="e.title" loading="lazy" class="absolute inset-0 h-full w-full object-cover" />
              <MountainArt v-else variant="tile" />
            </span>
            <span class="flex flex-1 flex-col p-5">
              <span class="text-[12px] uppercase tracking-wide text-muted">{{ formatDate(e.eventDate) }}</span>
              <span class="mt-2 text-[18px] font-semibold leading-snug text-text">{{ e.title }}</span>
              <span v-if="refs.difficulty(e.difficultyLevelId)" class="mt-3 flex items-center gap-2 text-[12px] text-muted">
                <span class="h-2.5 w-2.5 rounded-full"
                  :style="{ backgroundColor: difficultyColor(refs.difficulty(e.difficultyLevelId)?.colorCode, refs.difficulty(e.difficultyLevelId)?.code) }"></span>
                {{ refs.difficulty(e.difficultyLevelId)?.name }}
              </span>
              <span class="mt-auto pt-4 text-[12px] text-muted">{{ e.currentParticipants }} / {{ e.maxParticipants }} мест</span>
            </span>
          </RouterLink>
        </div>

        <div v-if="hasPast" class="mt-10">
          <h3 class="text-[19px] font-semibold">Прошедшие выезды</h3>
          <ul class="mt-4 space-y-2">
            <li v-for="e in past" :key="e.id" class="flex items-center justify-between gap-4 rounded-control border border-black/5 bg-bg px-4 py-3 text-sm">
              <RouterLink :to="`/events/${e.id}`" class="font-medium text-text hover:text-pine">{{ e.title }}</RouterLink>
              <span class="text-muted">{{ formatDate(e.eventDate) }}</span>
            </li>
          </ul>
        </div>
      </div>
    </section>

    <section class="mx-auto max-w-6xl px-6 py-16">
      <p class="text-xs uppercase tracking-[0.2em] text-pine">03 / Направления</p>
      <h2 class="mt-4">Выбирай свою высоту</h2>
      <div class="mt-8 grid grid-cols-4 gap-4">
        <div v-for="c in directions" :key="c.id" class="rounded-card border border-black/5 bg-surface p-5">
          <h3 class="font-semibold text-pine">{{ c.name }}</h3>
          <RouterLink v-if="firstFor(c.code)" :to="`/events/${firstFor(c.code).id}`"
            class="mt-3 block text-[13px] text-secondary underline-offset-4 hover:underline">
            Ближайший выезд: {{ firstFor(c.code).title }}
          </RouterLink>
          <p v-else class="mt-3 text-[13px] text-muted">Ближайших выездов пока нет.</p>
        </div>
      </div>
    </section>

    <section class="bg-band">
      <div class="mx-auto grid max-w-6xl grid-cols-2 items-center gap-12 px-6 py-16">
        <div>
          <p class="text-xs uppercase tracking-[0.2em] text-pine">04 / Медиатека</p>
          <h2 class="mt-4">Кадры, которые хочется пересматривать</h2>
          <p class="mt-4 text-muted">Фотоальбомы выездов, отчёты и обложки — всё собрано в медиатеке клуба.</p>
          <RouterLink to="/media" class="mt-6 inline-block rounded-control border border-pine/30 px-5 py-2.5 font-medium text-pine hover:bg-pine/10">Открыть медиатеку ↗</RouterLink>
        </div>
        <div class="grid grid-cols-2 gap-4">
          <template v-if="mediaLoading">
            <div class="h-40 animate-pulse rounded-card bg-black/5"></div>
            <div class="h-40 animate-pulse rounded-card bg-black/5"></div>
          </template>
          <template v-else-if="mediaFailed || mediaItems.length === 0">
            <div class="flex h-40 items-end justify-center rounded-card bg-gradient-to-br from-pine/25 via-surface to-secondary/20">
              <MountainArt variant="tile" />
            </div>
            <div class="flex h-40 items-end justify-center rounded-card bg-gradient-to-br from-secondary/20 via-surface to-pine/25">
              <MountainArt variant="tileAlt" />
            </div>
          </template>
          <RouterLink v-for="(item, i) in mediaItems" :key="item.id" :to="`/media/${item.id}`"
            class="relative overflow-hidden rounded-card border border-black/5 bg-surface transition-colors hover:border-pine/30">
            <img v-if="item.coverUrl" :src="item.coverUrl" :alt="item.title" loading="lazy" class="h-40 w-full object-cover" />
            <div v-else class="flex h-40 items-end justify-center bg-gradient-to-br"
              :class="i === 0 ? 'from-pine/25 via-surface to-secondary/20' : 'from-secondary/20 via-surface to-pine/25'">
              <MountainArt :variant="i === 0 ? 'tile' : 'tileAlt'" />
            </div>
            <div class="absolute bottom-0 left-0 right-0 bg-gradient-to-t from-black/60 to-transparent p-3">
              <p class="text-xs font-medium text-white truncate">{{ item.title }}</p>
            </div>
          </RouterLink>
        </div>
      </div>
    </section>

    <section class="mx-auto max-w-6xl px-6 py-16">
      <p class="text-xs uppercase tracking-[0.2em] text-pine">05 / Библиотека знаний</p>
      <h2 class="mt-4">Статьи клуба: методика, безопасность, отчёты</h2>
      <p class="mt-4 max-w-2xl text-muted">Материалы клуба собраны в библиотеке знаний — читайте перед первым выездом.</p>
      <RouterLink to="/glossary" class="mt-6 inline-block rounded-control bg-pine px-6 py-3 font-semibold text-white hover:bg-pine/90">Открыть библиотеку ↗</RouterLink>
    </section>

    <section class="bg-[#12291C] text-white">
      <div class="mx-auto max-w-6xl px-6 py-16 text-center">
        <p class="text-xs uppercase tracking-[0.2em] text-white/60">06 / Начнём с знакомства</p>
        <h2 class="mt-4 text-[32px] font-bold">Зарегистрируйтесь в клубе</h2>
        <p class="mx-auto mt-4 max-w-xl text-white/70">Аккаунт нужен, чтобы записываться на выезды и видеть свои заявки в личном кабинете.</p>
        <RouterLink to="/register" class="mt-8 inline-block rounded-control bg-accent px-7 py-3 font-semibold text-white hover:bg-accent/90">Создать аккаунт ↗</RouterLink>
      </div>
    </section>
  </div>
</template>