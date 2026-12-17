<script setup lang="ts">
import { onBeforeUnmount, onMounted } from 'vue'
const p = defineProps<{ open: boolean; title: string }>()
const e = defineEmits<{ close: [] }>()
const k = (ev: KeyboardEvent) => { if (ev.key === 'Escape' && p.open) e('close') }
onMounted(() => document.addEventListener('keydown', k))
onBeforeUnmount(() => document.removeEventListener('keydown', k))
</script>
<template>
  <Teleport to="body">
    <div v-if="open" class="fixed inset-0 z-50 flex items-center justify-center bg-black/40 p-4" @click.self="e('close')">
      <div role="dialog" aria-modal="true" class="w-full max-w-lg rounded-card bg-surface p-6 shadow-xl">
        <div class="mb-4 flex items-center justify-between">
          <h3 class="text-[24px] font-semibold">{{ title }}</h3>
          <button aria-label="Закрыть" class="text-muted hover:text-text" @click="e('close')">✕</button>
        </div>
        <slot />
      </div>
    </div>
  </Teleport>
</template>