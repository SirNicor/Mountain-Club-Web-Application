<script setup lang="ts">
defineProps<{ modelValue: string; items: { key: string; label: string }[] }>()
defineEmits<{ 'update:modelValue': [value: string] }>()
</script>
<template>
  <div role="tablist" class="flex gap-2 border-b border-muted/30">
    <button v-for="it in items" :key="it.key" role="tab" :aria-selected="modelValue === it.key"
      :class="['-mb-px border-b-2 px-4 py-2 text-sm font-medium', modelValue === it.key ? 'border-pine text-pine' : 'border-transparent text-muted hover:text-text']"
      @click="$emit('update:modelValue', it.key)">{{ it.label }}</button>
  </div>
</template>