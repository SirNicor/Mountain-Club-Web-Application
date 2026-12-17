<script setup lang="ts">
defineProps<{ columns: { key: string; label: string }[]; rows: Record<string, unknown>[] }>()
</script>
<template>
  <div class="overflow-x-auto rounded-card border border-black/5 bg-surface">
    <table class="w-full text-left text-sm">
      <thead class="border-b border-black/5 bg-headerbg/60 text-muted">
        <tr><th v-for="c in columns" :key="c.key" scope="col" class="px-4 py-3 font-medium">{{ c.label }}</th></tr>
      </thead>
      <tbody>
        <tr v-for="(row, i) in rows" :key="i" class="border-b border-black/5 last:border-0">
          <td v-for="c in columns" :key="c.key" class="px-4 py-3">
            <slot :name="`cell-${c.key}`" :row="row">{{ row[c.key] }}</slot>
          </td>
        </tr>
      </tbody>
    </table>
  </div>
</template>