<script setup lang="ts">
import { computed } from 'vue'
import { useEntityImages, type EntityKind } from '@/composables/useEntityImages'
import SceneArt from '@/components/art/SceneArt.vue'

const props = withDefaults(defineProps<{
  kind: EntityKind
  entityId: number
  variant?: string
  seed?: number
  heightClass?: string
}>(), { variant: 'karelia', seed: 1, heightClass: 'h-[240px]' })

const idRef = computed(() => props.entityId)
const img = useEntityImages(props.kind, idRef)
const src = computed(() => {
  const c = img.cover.value
  return c ? (img.urlOf(c.fileUrl) ?? c.fileUrl) : null
})
</script>
<template>
  <div class="reveal mt-6 overflow-hidden rounded-card shadow-[0_18px_40px_rgba(18,59,44,0.12)]" :class="heightClass" data-reveal style="--d:200ms">
    <img v-if="src" :src="src" :alt="img.cover.value?.description || 'Обложка'" class="h-full w-full object-cover" />
    <SceneArt v-else :variant="variant" :seed="seed" />
  </div>
</template>