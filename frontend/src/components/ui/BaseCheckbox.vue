<script setup lang="ts">
defineProps<{ modelValue: boolean; label: string; id: string }>()
defineEmits<{ 'update:modelValue': [value: boolean] }>()
</script>
<template>
  <label :for="id" class="flex cursor-pointer items-start gap-2 text-sm">
    <input :id="id" type="checkbox" :checked="modelValue"
      class="mt-0.5 h-4 w-4 rounded border-muted/40 accent-[#2D5016]"
      @change="$emit('update:modelValue', ($event.target as HTMLInputElement).checked)" />
    <span>{{ label }}</span>
  </label>
</template>