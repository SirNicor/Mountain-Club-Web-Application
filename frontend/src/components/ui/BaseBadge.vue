<script setup lang="ts">
import { computed } from 'vue'
const p = defineProps<{ color: string; label: string }>()
const textColor = computed(() => {
  const hex = p.color.replace('#', '')
  const full = hex.length === 3 ? hex.split('').map((c) => c + c).join('') : hex
  if (!/^[0-9a-fA-F]{6}$/.test(full)) return '#FFFFFF'
  const chan = (i: number) => parseInt(full.slice(i, i + 2), 16) / 255
  const lin = (c: number) => (c <= 0.03928 ? c / 12.92 : ((c + 0.055) / 1.055) ** 2.4)
  const L = 0.2126 * lin(chan(0)) + 0.7152 * lin(chan(2)) + 0.0722 * lin(chan(4))
  if (L <= 0.183) return '#FFFFFF'
  if (L < 0.272) return '#000000'
  return '#1F2937'
})
</script>
<template>
  <span class="inline-flex items-center rounded-full px-2.5 py-0.5 text-xs font-medium"
    :style="{ backgroundColor: color, color: textColor }">{{ label }}</span>
</template>