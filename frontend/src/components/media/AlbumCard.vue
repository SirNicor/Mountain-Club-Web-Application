<script setup lang="ts">
import { ref } from 'vue'
import { RouterLink } from 'vue-router'
import type { PhotoAlbumDto } from '@/api/types'
import SceneArt from '@/components/art/SceneArt.vue'

defineProps<{
  album: PhotoAlbumDto
  typeName: string
  dateLabel: string
  variant: string
}>()
const imgFailed = ref(false)
</script>
<template>
  <RouterLink :to="`/media/${album.id}`"
    class="group flex flex-col overflow-hidden rounded-card border border-black/5 bg-surface shadow-sm transition-all duration-300 hover:-translate-y-1 hover:shadow-[0_18px_40px_rgba(18,59,44,0.14)]">
    <div class="relative h-44 overflow-hidden">
      <SceneArt :variant="variant" :seed="album.id" class="absolute inset-0 h-full w-full" />
      <img v-if="album.coverPhotoUrl && !imgFailed" :src="album.coverPhotoUrl" :alt="album.title"
        loading="lazy" @error="imgFailed = true"
        class="absolute inset-0 h-full w-full object-cover transition-transform duration-500 group-hover:scale-105" />
      <span class="absolute right-3 top-3 rounded-control bg-surface/90 px-2 py-0.5 text-xs font-medium text-pine backdrop-blur">
        {{ album.photosCount }} фото
      </span>
    </div>
    <div class="flex flex-1 flex-col p-4">
      <span v-if="typeName" class="self-start rounded-control bg-band px-2.5 py-0.5 text-xs font-medium text-pine">{{ typeName }}</span>
      <h3 class="mt-3 text-[17px] font-semibold leading-snug transition-colors group-hover:text-pine">
        {{ album.title }} <span aria-hidden="true" class="inline-block text-muted transition-transform duration-300 group-hover:translate-x-0.5 group-hover:-translate-y-0.5">↗</span>
      </h3>
      <p class="mt-2 text-sm text-muted">{{ dateLabel }}<template v-if="album.createdByName"> · {{ album.createdByName }}</template></p>
      <p class="mt-auto pt-3 text-xs font-medium text-secondary">Фотоальбом и отчёт ↗</p>
    </div>
  </RouterLink>
</template>