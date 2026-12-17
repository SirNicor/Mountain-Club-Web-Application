<script setup lang="ts">
withDefaults(defineProps<{ h?: string }>(), { h: 'h-4' })
</script>
<template>
  <div :class="['animate-pulse rounded-control bg-black/10', h]" aria-hidden="true" />
</template>