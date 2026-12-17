<script setup lang="ts">
const p = defineProps<{ page: number; totalPages: number }>()
const e = defineEmits<{ change: [page: number] }>()
function wins(): number[] {
  const s = Math.max(1, Math.min(p.page - 2, p.totalPages - 4))
  return Array.from({ length: Math.min(5, p.totalPages) }, (_, i) => s + i)
}
</script>
<template>
  <nav v-if="totalPages > 1" aria-label="Пагинация" class="flex items-center gap-1">
    <button class="rounded-control px-3 py-1 text-sm disabled:opacity-40" :disabled="page <= 1" aria-label="Предыдущая" @click="e('change', page - 1)">←</button>
    <button v-for="pp in wins()" :key="pp" :aria-current="pp === page ? 'page' : undefined"
      :class="['rounded-control px-3 py-1 text-sm', pp === page ? 'bg-primary text-white' : 'hover:bg-black/5']"
      @click="e('change', pp)">{{ pp }}</button>
    <button class="rounded-control px-3 py-1 text-sm disabled:opacity-40" :disabled="page >= totalPages" aria-label="Следующая" @click="e('change', page + 1)">→</button>
  </nav>
</template>