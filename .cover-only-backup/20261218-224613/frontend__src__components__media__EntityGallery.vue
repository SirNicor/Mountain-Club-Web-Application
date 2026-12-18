<script setup lang="ts">
import { computed, onBeforeUnmount, onMounted, ref } from 'vue'
import { useEntityImages, type EntityKind } from '@/composables/useEntityImages'

const props = defineProps<{ kind: EntityKind; entityId: number }>()
const idRef = computed(() => props.entityId)
const img = useEntityImages(props.kind, idRef)
const index = ref<number | null>(null)

const current = computed(() => (index.value === null ? null : img.items.value[index.value]))
function step(d: number) {
  if (index.value === null || img.items.value.length === 0) return
  index.value = (index.value + d + img.items.value.length) % img.items.value.length
}
const onKey = (ev: KeyboardEvent) => {
  if (index.value === null) return
  if (ev.key === 'Escape') index.value = null
  if (ev.key === 'ArrowRight') step(1)
  if (ev.key === 'ArrowLeft') step(-1)
}
onMounted(() => document.addEventListener('keydown', onKey))
onBeforeUnmount(() => document.removeEventListener('keydown', onKey))
</script>
<template>
  <section v-if="img.items.value.length" class="reveal mt-10" data-reveal>
    <p class="text-xs uppercase tracking-[0.2em] text-pine">Фотографии</p>
    <div class="mt-3 grid grid-cols-4 gap-3">
      <button v-for="(p, i) in img.items.value" :key="p.id" type="button"
        class="block overflow-hidden rounded-card border border-black/5 focus-visible:ring-2 focus-visible:ring-pine"
        @click="index = i">
        <img :src="img.urlOf(p.thumbnailUrl ?? p.fileUrl) ?? p.fileUrl" :alt="p.description || p.fileName" loading="lazy"
          class="h-28 w-full object-cover transition-transform duration-300 hover:scale-[1.03]" />
      </button>
    </div>

    <Teleport to="body">
      <div v-if="current" class="fixed inset-0 z-[70] flex flex-col bg-black/85 backdrop-blur-sm" role="dialog" aria-modal="true" @click.self="index = null">
        <div class="flex items-center justify-between px-6 py-4 text-white">
          <p class="text-sm text-white/70">{{ (index ?? 0) + 1 }} / {{ img.items.value.length }}</p>
          <button type="button" aria-label="Закрыть" class="rounded-control px-3 py-1 text-2xl leading-none hover:bg-white/10" @click="index = null">✕</button>
        </div>
        <div class="relative flex flex-1 items-center justify-center px-16">
          <button type="button" aria-label="Предыдущее фото" class="absolute left-4 top-1/2 -translate-y-1/2 rounded-full bg-white/10 px-4 py-3 text-white hover:bg-white/20" @click="step(-1)">‹</button>
          <img :src="img.urlOf(current.fileUrl) ?? current.fileUrl" :alt="current.description || current.fileName" class="max-h-[72vh] max-w-full rounded-card object-contain shadow-2xl" />
          <button type="button" aria-label="Следующее фото" class="absolute right-4 top-1/2 -translate-y-1/2 rounded-full bg-white/10 px-4 py-3 text-white hover:bg-white/20" @click="step(1)">›</button>
        </div>
        <p class="px-6 py-5 text-center text-sm text-white/80">{{ current.description || current.fileName }}</p>
      </div>
    </Teleport>
  </section>
</template>