<script setup lang="ts">
import { computed, onBeforeUnmount, onMounted, ref, watch } from 'vue'
import type { PhotoDto } from '@/api/types'

const props = defineProps<{ photos: PhotoDto[]; index: number | null }>()
const emit = defineEmits<{ close: []; move: [index: number] }>()

const open = computed(() => props.index !== null)
const current = computed(() => (props.index === null ? null : props.photos[props.index]))
const imgFailed = ref(false)

function step(delta: number) {
  if (props.index === null || props.photos.length === 0) return
  const next = (props.index + delta + props.photos.length) % props.photos.length
  imgFailed.value = false
  emit('move', next)
}

const onKey = (ev: KeyboardEvent) => {
  if (!open.value) return
  if (ev.key === 'Escape') emit('close')
  if (ev.key === 'ArrowRight') step(1)
  if (ev.key === 'ArrowLeft') step(-1)
}

onMounted(() => {
  document.addEventListener('keydown', onKey)
})
onBeforeUnmount(() => {
  document.removeEventListener('keydown', onKey)
  document.body.style.overflow = ''
})

function syncScrollLock() {
  document.body.style.overflow = open.value ? 'hidden' : ''
}
watch(open, syncScrollLock, { immediate: true })
watch(() => props.index, () => { imgFailed.value = false })
</script>
<template>
  <Teleport to="body">
    <div v-if="open && current" class="fixed inset-0 z-[70] flex flex-col bg-black/85 backdrop-blur-sm" role="dialog" aria-modal="true" aria-label="Просмотр фотографии"
      @click.self="emit('close')">
      <div class="flex items-center justify-between px-6 py-4 text-white">
        <p class="text-sm text-white/70">{{ (props.index ?? 0) + 1 }} / {{ photos.length }}</p>
        <button type="button" aria-label="Закрыть" class="rounded-control px-3 py-1 text-2xl leading-none hover:bg-white/10" @click="emit('close')">✕</button>
      </div>
      <div class="relative flex flex-1 items-center justify-center px-16">
        <button type="button" aria-label="Предыдущее фото"
          class="absolute left-4 top-1/2 -translate-y-1/2 rounded-full bg-white/10 px-4 py-3 text-white hover:bg-white/20" @click="step(-1)">‹</button>
        <div v-if="imgFailed" class="rounded-card bg-white/10 px-10 py-16 text-center text-sm text-white/70">
          Не удалось загрузить изображение
        </div>
        <img v-else :src="current.fileUrl" :alt="current.description || current.fileName"
          @error="imgFailed = true"
          class="max-h-[72vh] max-w-full rounded-card object-contain shadow-2xl" />
        <button type="button" aria-label="Следующее фото"
          class="absolute right-4 top-1/2 -translate-y-1/2 rounded-full bg-white/10 px-4 py-3 text-white hover:bg-white/20" @click="step(1)">›</button>
      </div>
      <p class="px-6 py-5 text-center text-sm text-white/80">{{ current.description || current.fileName }}</p>
    </div>
  </Teleport>
</template>