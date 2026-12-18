<script setup lang="ts">
import { onMounted, ref, watch } from 'vue'
import { RouterLink, useRoute } from 'vue-router'
import { ALBUM_PAGE_SIZE, useAlbumPage } from '@/composables/useAlbumPage'
import { formatDate } from '@/utils/format'

const route = useRoute()
const {
  album, photos, loading, failed, notFound, page, totalPages, visible,
  lightIndex, current, nextEvent, load, openLight, closeLight, step
} = useAlbumPage(() => Number(route.params.id))

const imgFailed = ref(false)
watch(lightIndex, () => { imgFailed.value = false })
watch(() => route.params.id, () => { void load() })
onMounted(() => { void load() })

const baseIndex = () => (page.value - 1) * ALBUM_PAGE_SIZE
</script>
<template>
  <div class="mx-auto max-w-6xl px-6 pt-10 pb-16">
    <nav aria-label="Хлебные крошки" class="text-sm text-muted">
      <RouterLink to="/" class="hover:text-pine">Главная</RouterLink>
      <span aria-hidden="true"> / </span>
      <RouterLink to="/media" class="hover:text-pine">Медиа</RouterLink>
      <span aria-hidden="true"> / </span>
      <span class="text-text">{{ album?.title ?? 'Альбом' }}</span>
    </nav>

    <div v-if="loading" class="mt-8">
      <div class="h-10 w-2/3 animate-pulse rounded-card bg-black/5"></div>
      <div class="mt-6 grid grid-cols-3 gap-6">
        <div v-for="i in 6" :key="i" class="h-48 animate-pulse rounded-card bg-black/5"></div>
      </div>
    </div>

    <div v-else-if="notFound" class="mt-10 rounded-card border border-black/5 bg-surface px-6 py-16 text-center">
      <h1 class="text-[26px] font-bold">Альбом не найден</h1>
      <p class="mt-3 text-muted">Возможно, он снят с публикации или удалён.</p>
      <RouterLink to="/media" class="mt-6 inline-block rounded-control bg-pine px-5 py-2.5 font-semibold text-white hover:bg-pine/90">К медиатеке ↗</RouterLink>
    </div>

    <div v-else-if="failed" class="mt-10 rounded-card border border-black/5 bg-surface px-6 py-16 text-center">
      <h1 class="text-[26px] font-bold">Не удалось загрузить альбом</h1>
      <button class="mt-6 inline-block rounded-control bg-pine px-5 py-2.5 font-semibold text-white hover:bg-pine/90" @click="load()">Повторить</button>
    </div>

    <template v-else>
      <div class="mt-6 flex flex-wrap items-end justify-between gap-6">
        <div>
          <h1 class="text-[34px] font-bold leading-tight">{{ album?.title ?? 'Альбом' }}</h1>
          <p class="mt-2 text-sm text-muted">
            {{ photos.length }} фото · {{ album ? formatDate(album.uploadDate) : '' }}
            <template v-if="album?.createdByName"> · {{ album.createdByName }}</template>
          </p>
          <p v-if="album?.description" class="mt-3 max-w-2xl text-muted">{{ album.description }}</p>
        </div>
        <RouterLink v-if="album?.eventId" :to="`/events/${album.eventId}`"
          class="rounded-control border border-pine/30 px-4 py-2 text-sm font-medium text-pine hover:bg-pine/10">К событию альбома ↗</RouterLink>
      </div>

      <p v-if="visible.length === 0" class="mt-10 rounded-card border border-black/5 bg-surface px-6 py-16 text-center text-sm text-muted">
        В альбоме пока нет фотографий.
      </p>
      <div v-else class="mt-8 grid grid-cols-3 gap-6">
        <button v-for="(p, i) in visible" :key="p.id" type="button"
          class="group overflow-hidden rounded-card border border-black/5 bg-surface text-left focus-visible:ring-2 focus-visible:ring-pine"
          @click="openLight(baseIndex() + i)">
          <span class="block h-48 overflow-hidden bg-band">
            <img :src="p.thumbnailUrl || p.fileUrl" :alt="p.description || p.fileName" loading="lazy"
              class="h-full w-full object-cover transition-transform duration-300 group-hover:scale-[1.03]" />
          </span>
          <span class="block px-4 py-3">
            <span class="block truncate text-sm font-medium text-text">{{ p.description || p.fileName }}</span>
            <span class="mt-1 block text-[12px] text-muted">{{ formatDate(p.uploadDate) }}</span>
          </span>
        </button>
      </div>

      <div v-if="totalPages > 1" class="mt-8 flex items-center justify-between text-sm text-muted">
        <span>Страница {{ page }} из {{ totalPages }}</span>
        <div class="flex gap-2">
          <button class="rounded-control border border-black/10 px-3 py-1 text-text hover:bg-black/5 disabled:opacity-50" :disabled="page <= 1" @click="page--">←</button>
          <button class="rounded-control border border-black/10 px-3 py-1 text-text hover:bg-black/5 disabled:opacity-50" :disabled="page >= totalPages" @click="page++">→</button>
        </div>
      </div>

      <RouterLink v-if="nextEvent" :to="`/events/${nextEvent.id}`"
        class="mt-10 flex items-center justify-between gap-6 rounded-card border border-black/5 bg-surface px-6 py-5 hover:border-pine/30">
        <span>
          <span class="block text-xs uppercase tracking-[0.2em] text-pine">Ближайший выезд</span>
          <span class="mt-1 block font-semibold text-text">{{ nextEvent.title }}</span>
        </span>
        <span class="text-sm text-muted">{{ formatDate(nextEvent.eventDate) }} ↗</span>
      </RouterLink>
    </template>

    <div v-if="current" class="fixed inset-0 z-50 flex items-center justify-center bg-black/80 p-6" role="dialog" aria-modal="true" @click.self="closeLight()">
      <button class="absolute right-6 top-6 rounded-control px-3 py-1 text-white/80 hover:bg-white/10" aria-label="Закрыть" @click="closeLight()">✕</button>
      <button class="absolute left-4 top-1/2 -translate-y-1/2 rounded-full bg-white/10 px-4 py-3 text-white hover:bg-white/20" aria-label="Предыдущее" @click="step(-1)">‹</button>
      <figure class="max-h-full max-w-4xl text-center">
        <div v-if="imgFailed" class="rounded-card bg-white/10 px-10 py-16 text-sm text-white/70">Не удалось загрузить изображение</div>
        <img v-else :src="current.fileUrl" :alt="current.description || current.fileName"
          class="max-h-[72vh] max-w-full rounded-card object-contain shadow-2xl" @error="imgFailed = true" />
        <figcaption class="mt-4 text-sm text-white/80">
          {{ current.description || current.fileName }} · {{ (lightIndex ?? 0) + 1 }} / {{ photos.length }}
        </figcaption>
      </figure>
      <button class="absolute right-4 top-1/2 -translate-y-1/2 rounded-full bg-white/10 px-4 py-3 text-white hover:bg-white/20" aria-label="Следующее" @click="step(1)">›</button>
    </div>
  </div>
</template>