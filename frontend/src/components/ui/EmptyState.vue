<script setup lang="ts">
defineProps<{ title: string; text?: string }>()
</script>
<template>
  <div class="flex flex-col items-center gap-2 rounded-card border border-dashed border-muted/40 p-10 text-center">
    <svg aria-hidden="true" class="h-8 w-8 text-muted" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="1.5">
      <circle cx="12" cy="12" r="9" />
      <path d="M9 10h.01M15 10h.01M9 15c1 1 5 1 6 0" />
    </svg>
    <p class="font-medium">{{ title }}</p>
    <p v-if="text" class="text-sm text-muted">{{ text }}</p>
    <slot />
  </div>
</template>