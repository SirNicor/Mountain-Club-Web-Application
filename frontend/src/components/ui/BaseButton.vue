<script setup lang="ts">
withDefaults(defineProps<{
  variant?: 'primary' | 'secondary' | 'ghost' | 'danger'
  size?: 'sm' | 'md' | 'lg'; disabled?: boolean; type?: 'button' | 'submit'
}>(), { variant: 'primary', size: 'md', type: 'button' })
</script>
<template>
  <button :type="type" :disabled="disabled" :class="[
    'inline-flex items-center justify-center gap-2 rounded-control font-medium transition-colors',
    'focus-visible:ring-2 focus-visible:ring-pine focus-visible:ring-offset-2',
    variant === 'primary' && 'bg-primary text-white hover:bg-primary/90',
    variant === 'secondary' && 'bg-secondary text-white hover:bg-secondary/90',
    variant === 'ghost' && 'border border-pine/40 bg-transparent text-pine hover:bg-pine/10',
    variant === 'danger' && 'bg-[#C62828] text-white hover:bg-[#B71C1C]',
    size === 'sm' && 'h-8 px-3 text-sm', size === 'md' && 'h-10 px-4 text-base',
    size === 'lg' && 'h-12 px-6 text-lg', disabled && 'cursor-not-allowed opacity-50'
  ]"><slot /></button>
</template>