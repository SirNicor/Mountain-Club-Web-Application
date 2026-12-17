<script setup lang="ts">
import SceneArt from '@/components/art/SceneArt.vue'
withDefaults(defineProps<{
  eyebrow: string
  title: string
  sub: string
  variant?: string
  seed?: number
}>(), { variant: 'team', seed: 4 })
</script>
<template>
  <div class="mx-auto grid max-w-6xl grid-cols-2 gap-12 px-6 py-14">
    <div class="relative overflow-hidden rounded-card shadow-[0_18px_40px_rgba(18,59,44,0.14)]">
      <SceneArt :variant="variant" :seed="seed" class="h-full min-h-[440px] w-full" />
      <div class="absolute inset-0 bg-gradient-to-t from-hero/90 via-hero/30 to-transparent" />
      <div class="absolute inset-x-0 bottom-0 p-8 text-white">
        <p class="text-xs uppercase tracking-[0.2em] text-footertext">{{ eyebrow }}</p>
        <h2 class="mt-3 text-white">{{ title }}</h2>
        <p class="mt-3 text-sm text-footertext">{{ sub }}</p>
      </div>
    </div>
    <div class="flex flex-col justify-center">
      <slot />
    </div>
  </div>
</template>