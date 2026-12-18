<script setup lang="ts">
defineProps<{ variant?: 'hero' | 'card' | 'tile' | 'tileAlt' }>()
</script>
<template>
  <svg v-if="variant === 'hero'" class="pointer-events-none absolute inset-x-0 bottom-0 h-72 w-full text-pine/50" viewBox="0 0 1440 320" preserveAspectRatio="none" fill="currentColor" aria-hidden="true">
    <path d="M0 320 L240 140 L420 260 L640 80 L860 240 L1080 120 L1290 250 L1440 160 L1440 320 Z" opacity=".5"></path>
    <path d="M0 320 L180 220 L380 300 L600 180 L820 300 L1040 200 L1260 300 L1440 220 L1440 320 Z" opacity=".85"></path>
  </svg>
  <svg v-else-if="variant === 'card'" viewBox="0 0 400 160" class="w-full text-pine/60" fill="currentColor" aria-hidden="true">
    <path d="M0 160 L80 60 L140 120 L210 30 L280 110 L340 60 L400 130 L400 160 Z" opacity=".6"></path>
    <path d="M0 160 L60 120 L130 150 L200 100 L270 150 L340 110 L400 150 L400 160 Z"></path>
  </svg>
  <svg v-else-if="variant === 'tileAlt'" viewBox="0 0 200 60" class="w-3/4 text-secondary/50" fill="currentColor" aria-hidden="true">
    <path d="M0 60 L60 24 L110 48 L160 12 L200 40 L200 60 Z"></path>
  </svg>
  <svg v-else viewBox="0 0 200 60" class="w-3/4 text-pine/50" fill="currentColor" aria-hidden="true">
    <path d="M0 60 L45 18 L80 44 L120 8 L160 40 L200 22 L200 60 Z"></path>
  </svg>
</template>