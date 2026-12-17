<script setup lang="ts">
defineProps<{ title: string; subtitle?: string }>()
</script>
<template>
  <div class="mb-8 flex items-end justify-between gap-4">
    <div>
      <h1 class="text-[40px] font-bold leading-tight">{{ title }}</h1>
      <p v-if="subtitle" class="mt-2 text-muted">{{ subtitle }}</p>
    </div>
    <slot name="actions" />
  </div>
</template>