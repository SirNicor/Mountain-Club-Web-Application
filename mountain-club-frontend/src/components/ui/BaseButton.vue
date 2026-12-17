<script setup lang="ts">
defineProps<{ variant?: 'primary' | 'secondary' | 'ghost' | 'danger'; size?: 'sm' | 'md' | 'lg'; disabled?: boolean }>();
</script>
<template>
  <button
    :class="[
      'inline-flex items-center justify-center font-medium transition-colors focus-visible:outline-none focus-visible:ring-2 focus-visible:ring-offset-2 rounded-control',
      { 'bg-primary text-white hover:bg-primary/90': variant === 'primary' || !variant },
      { 'bg-secondary text-white hover:bg-secondary/90': variant === 'secondary' },
      { 'bg-transparent text-primary border border-primary hover:bg-primary/10': variant === 'ghost' },
      { 'bg-red-600 text-white hover:bg-red-700': variant === 'danger' },
      { 'h-8 px-3 text-sm': size === 'sm' }, { 'h-10 px-4 text-base': size === 'md' || !size }, { 'h-12 px-6 text-lg': size === 'lg' },
      { 'opacity-50 cursor-not-allowed': disabled }
    ]"
    :disabled="disabled"
  >
    <slot />
  </button>
</template>