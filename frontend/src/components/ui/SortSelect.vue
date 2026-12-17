<script setup lang="ts">
import { SortDirection } from '@/api/types'
withDefaults(defineProps<{
  field: string
  direction: SortDirection
  options: { value: string; label: string }[]
  id?: string
}>(), { id: 'sort-field' })
defineEmits<{
  'update:field': [v: string]
  'update:direction': [v: SortDirection]
}>()
</script>
<template>
  <div class="flex items-center gap-2">
    <label :for="id" class="text-sm text-muted">Сортировка</label>
    <select
      :id="id"
      :value="field"
      class="h-9 rounded-control border border-muted/40 bg-surface px-2 text-sm"
      @change="$emit('update:field', ($event.target as HTMLSelectElement).value)"
    >
      <option v-for="o in options" :key="o.value" :value="o.value">{{ o.label }}</option>
    </select>
    <button
      class="h-9 rounded-control border border-muted/40 px-3 text-sm"
      :aria-label="direction === SortDirection.Asc ? 'По возрастанию' : 'По убыванию'"
      @click="$emit('update:direction', direction === SortDirection.Asc ? SortDirection.Desc : SortDirection.Asc)"
    >
      {{ direction === SortDirection.Asc ? '↑' : '↓' }}
    </button>
  </div>
</template>