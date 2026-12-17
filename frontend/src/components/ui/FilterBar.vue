<script setup lang="ts">
defineEmits<{ reset: [] }>()
</script>
<template>
  <div class="mb-6 flex flex-wrap items-end gap-4 rounded-card border border-black/5 bg-surface p-4">
    <slot />
    <button class="ml-auto text-sm text-secondary underline-offset-4 hover:underline" @click="$emit('reset')">
      Сбросить
    </button>
  </div>
</template>