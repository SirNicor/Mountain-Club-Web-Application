<script setup lang="ts">
import { computed, ref, watch } from 'vue'
import { useEntityImages, type EntityKind } from '@/composables/useEntityImages'
import { albumsApi } from '@/api/albums'
import { resolveMediaUrl } from '@/utils/media'
import SceneArt from '@/components/art/SceneArt.vue'

const props = withDefaults(defineProps<{
  kind: EntityKind
  entityId: number
  variant?: string
  seed?: number
}>(), { variant: 'karelia', seed: 1 })

const idRef = computed(() => props.entityId)
const img = useEntityImages(props.kind, idRef)
const albumCover = ref<string | null>(null)

watch(idRef, async (id) => {
  albumCover.value = null
  if (props.kind !== 'event' || id === null) return
  try {
    const { data } = await albumsApi.byEvent(id)
    const a = data.find((x) => !!x.coverPhotoUrl) ?? data[0]
    albumCover.value = a?.coverPhotoUrl ?? null
  } catch {
    albumCover.value = null
  }
}, { immediate: true })

const candidates = computed(() => {
  const list: string[] = []
  const push = (raw: string | null | undefined) => {
    if (!raw) return
    const resolved = resolveMediaUrl(raw)
    if (resolved && !list.includes(resolved)) list.push(resolved)
    if (!list.includes(raw)) list.push(raw)
  }
  push(img.cover.value?.fileUrl)
  push(albumCover.value)
  return list
})

const idx = ref(0)
watch(candidates, () => { idx.value = 0 })
const src = computed(() => candidates.value[idx.value] ?? null)
const alt = computed(() => img.cover.value?.description || 'Обложка')
function onErr() { idx.value = idx.value + 1 }

const MIN_ASPECT = 1.2
const MAX_ASPECT = 2.8
const aspect = ref<number | null>(null)
watch(src, () => { aspect.value = null })
function onLoaded(ev: Event) {
  const el = ev.target as HTMLImageElement
  if (!el.naturalWidth || !el.naturalHeight) return
  const raw = el.naturalWidth / el.naturalHeight
  aspect.value = Math.min(MAX_ASPECT, Math.max(MIN_ASPECT, raw))
}

const wrapperStyle = computed(() => {
  const ratio = aspect.value
  return ratio
    ? { aspectRatio: String(ratio), maxHeight: '560px' }
    : { aspectRatio: '16 / 9', maxHeight: '420px' }
})
</script>
<template>
  <div class="mt-6 flex items-center justify-center overflow-hidden rounded-card bg-hero/5 shadow-[0_18px_40px_rgba(18,59,44,0.12)]"
    :style="wrapperStyle">
    <img v-if="src" :src="src" :alt="alt" class="h-full w-full object-contain" @error="onErr" @load="onLoaded" />
    <SceneArt v-else class="h-full w-full" :variant="variant" :seed="seed" />
  </div>
</template>