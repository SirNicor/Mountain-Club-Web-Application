<script setup lang="ts">
withDefaults(defineProps<{ modelValue: string; label: string; id: string; rows?: number; error?: string }>(), { rows: 4 })
defineEmits<{ 'update:modelValue': [value: string] }>()
</script>
<template>
  <div class="flex flex-col gap-1">
    <label :for="id" class="text-sm font-medium">{{ label }}</label>
    <textarea :id="id" :rows="rows" :value="modelValue" :aria-invalid="!!error"
      class="rounded-control border border-muted/40 bg-surface px-3 py-2 focus-visible:ring-2 focus-visible:ring-pine"
      @input="$emit('update:modelValue', ($event.target as HTMLTextAreaElement).value)" />
    <p v-if="error" class="text-sm text-[#C62828]">{{ error }}</p>
  </div>
</template>