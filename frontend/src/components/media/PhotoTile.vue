<script setup lang="ts">
import { ref } from 'vue'
import type { PhotoDto } from '@/api/types'
import SceneArt from '@/components/art/SceneArt.vue'

defineProps<{ photo: PhotoDto; variant: string }>()
const imgFailed = ref(false)
</script>
<template>
  <button type="button" class="group block w-full text-left focus-visible:ring-2 focus-visible:ring-pine rounded-card"
    @click="$emit('open')">
    <figure>
      <div class="relative h-56 overflow-hidden rounded-card">
        <SceneArt :variant="variant" :seed="photo.id" class="absolute inset-0 h-full w-full" />
        <img v-if="!imgFailed" :src="photo.thumbnailUrl ?? photo.fileUrl" :alt="photo.description || photo.fileName"
          loading="lazy" @error="imgFailed = true"
          class="absolute inset-0 h-full w-full object-cover transition-transform duration-500 group-hover:scale-105" />
      </div>
      <figcaption class="mt-2 text-xs text-muted">{{ photo.description || photo.fileName }}</figcaption>
    </figure>
  </button>
</template>
<script lang="ts">
export default { inheritAttrs: false }
</script>