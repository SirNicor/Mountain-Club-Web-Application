<script setup lang="ts">
defineProps<{ color: string; label: string }>()
</script>
<template>
  <span
    class="inline-flex items-center rounded-full px-2.5 py-0.5 text-xs font-medium text-white"
    :style="{ backgroundColor: color }"
  >{{ label }}</span>
</template>