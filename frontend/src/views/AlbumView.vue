<script setup lang="ts">
import { computed, onMounted, ref } from 'vue'
import { RouterLink } from 'vue-router'
import { useAlbumPage } from '@/composables/useAlbumPage'
import { useReveal } from '@/composables/useReveal'
import { formatDate, pluralRu } from '@/utils/format'
import PhotoTile from '@/components/media/PhotoTile.vue'
import Lightbox from '@/components/media/Lightbox.vue'
import BaseButton from '@/components/ui/BaseButton.vue'
import BasePagination from '@/components/ui/BasePagination.vue'
import ErrorState from '@/components/ui/ErrorState.vue'
import EmptyState from '@/components/ui/EmptyState.vue'
import SkeletonBlock from '@/components/ui/SkeletonBlock.vue'

const props = defineProps<{ id: number }>()
const albumId = computed(() => props.id)
const page = useAlbumPage(albumId)
const { refs, album, state, event, photos, photosPage, photosTotal, photosPages, photosFailed, nextEvent, typeName, dateLabel } = page
const root = ref<HTMLElement | null>(null)
useReveal(root)
onMounted(() => { refs.loadAll(); page.load() })

const lightboxIndex = ref<number | null>(null)
const variant = computed(() => {
  const code = event.value ? (refs.eventTypes.find((t) => t.id === event.value?.eventTypeId)?.code ?? '') : ''
  if (code === 'Climb') return 'ridge'
  if (code === 'Training') return 'cliff'
  if (code === 'Competition') return 'map'
  if (code === 'Lecture') return 'backpack'
  return 'karelia'
})
const openLightbox = (i: number) => { lightboxIndex.value = i }
</script>
<template>
  <div ref="root" class="mx-auto max-w-6xl px-6 py-8">
    <div v-if="state === 'loading'" class="flex flex-col gap-6">
      <SkeletonBlock h="h-5" class="w-72" />
      <SkeletonBlock h="h-12" class="w-2/3" />
      <SkeletonBlock h="h-24" />
      <div class="grid grid-cols-3 gap-6"><SkeletonBlock v-for="i in 6" :key="i" h="h-56" /></div>
    </div>

    <EmptyState v-else-if="state === 'empty'" title="Альбом не найден"
      text="Возможно, он снят с публикации или ссылка устарела.">
      <RouterLink to="/media" class="mt-4 inline-flex h-10 items-center gap-2 rounded-control border border-pine/40 px-4 text-sm font-semibold text-pine hover:bg-pine/10">Все альбомы ↗</RouterLink>
    </EmptyState>

    <ErrorState v-else-if="state === 'error'" message="Не удалось загрузить альбом" @retry="page.load" />

    <template v-else-if="album">
      <nav aria-label="Хлебные крошки" class="text-sm text-muted">
        <RouterLink to="/" class="hover:text-pine">Главная</RouterLink>
        <span aria-hidden="true"> / </span>
        <RouterLink to="/media" class="hover:text-pine">Медиа</RouterLink>
        <span aria-hidden="true"> / </span>
        <span class="text-text">{{ album.title }}</span>
      </nav>

      <div class="mt-6 flex flex-wrap items-start justify-between gap-6">
        <div class="max-w-3xl">
          <h1>{{ album.title }}</h1>
          <p class="mt-3 text-muted">
            {{ dateLabel }}<template v-if="typeName"> · {{ typeName }}</template> · {{ album.photosCount }} {{ pluralRu(album.photosCount, 'фотография', 'фотографии', 'фотографий') }}
          </p>
          <p class="mt-3 text-sm text-muted">
            Фотографии и отчёт: {{ album.createdByName ?? 'клуб' }} · опубликовано {{ formatDate(album.uploadDate) }}
          </p>
        </div>
        <RouterLink v-if="event" :to="`/events/${event.id}`"
          class="inline-flex h-11 shrink-0 items-center gap-2 rounded-control border border-pine/40 px-5 font-semibold text-pine transition-colors hover:bg-pine/10">
          К прошедшему событию <span aria-hidden="true">↗</span>
        </RouterLink>
      </div>

      <section class="reveal mt-8 max-w-3xl" data-reveal>
        <h2>Тишина, которую мы взяли с собой</h2>
        <p class="mt-4 text-muted">{{ album.description }}</p>
      </section>

      <section class="mt-10">
        <div class="flex items-baseline justify-between gap-4">
          <h2>Фотографии</h2>
          <p class="text-sm text-muted">По ходу маршрута ↓</p>
        </div>
        <div class="mt-6">
          <div v-if="photosFailed"><ErrorState message="Не удалось загрузить фотографии" @retry="() => page.loadPhotos(photosPage)" /></div>
          <div v-else-if="!photos" class="grid grid-cols-3 gap-6">
            <SkeletonBlock v-for="i in 6" :key="i" h="h-56" />
          </div>
          <EmptyState v-else-if="photos.length === 0" title="В альбоме пока нет фотографий"
            text="Снимки появятся после обработки руководителем выезда." />
          <div v-else class="grid grid-cols-3 gap-6">
            <PhotoTile v-for="(p, i) in photos" :key="p.id" :photo="p" :variant="variant" @open="openLightbox(i)" />
          </div>
        </div>
        <div v-if="photosPages > 1" class="mt-8 flex items-center justify-between gap-6 border-t border-muted/20 pt-5">
          <p class="text-sm text-muted">
            {{ (photosPage - 1) * 6 + 1 }}–{{ Math.min(photosPage * 6, photosTotal) }} из {{ photosTotal }} {{ pluralRu(photosTotal, 'фотографии', 'фотографий', 'фотографий') }} · {{ photosPages }} {{ pluralRu(photosPages, 'страница', 'страницы', 'страниц') }}
          </p>
          <BasePagination :page="photosPage" :total-pages="photosPages" @change="page.loadPhotos" />
        </div>
        <p class="mt-6 text-xs text-muted">Фотографии участников клуба. При использовании укажите автора и «Вне тропы».</p>
      </section>

      <section class="reveal mt-12 flex flex-wrap items-center justify-between gap-6 rounded-card bg-band px-6 py-8" data-reveal>
        <div>
          <h2>Хочешь оказаться в следующем альбоме?</h2>
          <p v-if="nextEvent" class="mt-2 text-sm text-muted">Ближайший поход: «{{ nextEvent.title }}», {{ formatDate(nextEvent.eventDate) }}.</p>
          <p v-else class="mt-2 text-sm text-muted">Следите за календарём — новые маршруты публикуются каждый сезон.</p>
        </div>
        <RouterLink to="/events"
          class="inline-flex h-11 items-center gap-2 rounded-control bg-pine px-5 font-semibold text-white shadow-lg transition-all hover:-translate-y-0.5 hover:bg-pineDeep">
          Выбрать событие <span aria-hidden="true">↗</span>
        </RouterLink>
      </section>

      <Lightbox :photos="photos ?? []" :index="lightboxIndex" @close="lightboxIndex = null" @move="(i: number) => (lightboxIndex = i)" />
    </template>
  </div>
</template>