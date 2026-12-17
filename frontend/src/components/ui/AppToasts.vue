<script setup lang="ts">
import { useUiStore } from '@/stores/ui'
const ui = useUiStore()
</script>
<template>
  <div aria-live="polite" class="fixed bottom-4 right-4 z-[60] flex w-80 flex-col gap-2">
    <div v-for="t in ui.toasts" :key="t.id"
      :class="['flex items-start justify-between gap-3 rounded-control px-4 py-3 text-sm text-white shadow-lg',
        t.type === 'error' ? 'bg-[#C62828]' : t.type === 'success' ? 'bg-primary' : 'bg-text']">
      <span>{{ t.message }}</span>
      <button aria-label="Закрыть" class="opacity-80 hover:opacity-100" @click="ui.dismiss(t.id)">✕</button>
    </div>
  </div>
</template>