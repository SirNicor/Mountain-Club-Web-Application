<script setup lang="ts">
defineProps<{
  modelValue: string; label: string; id: string
  options: { value: string; label: string }[]; placeholder?: string; error?: string
}>()
defineEmits<{ 'update:modelValue': [value: string] }>()
</script>
<template>
  <div class="flex flex-col gap-1">
    <label :for="id" class="text-sm font-medium">{{ label }}</label>
    <select :id="id" :value="modelValue"
      :aria-invalid="!!error" :aria-describedby="error ? `${id}-error` : undefined"
      class="h-10 rounded-control border border-muted/40 bg-surface px-3 focus-visible:ring-2 focus-visible:ring-pine"
      @change="$emit('update:modelValue', ($event.target as HTMLSelectElement).value)">
      <option v-if="placeholder" value="">{{ placeholder }}</option>
      <option v-for="o in options" :key="o.value" :value="o.value">{{ o.label }}</option>
    </select>
    <p v-if="error" :id="`${id}-error`" class="text-sm text-[#C62828]">{{ error }}</p>
  </div>
</template>