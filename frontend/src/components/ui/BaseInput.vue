<script setup lang="ts">
withDefaults(defineProps<{
  modelValue: string | number; label: string; id: string
  type?: string; placeholder?: string; error?: string; required?: boolean
}>(), { type: 'text' })
defineEmits<{ 'update:modelValue': [value: string] }>()
</script>
<template>
  <div class="flex flex-col gap-1">
    <label :for="id" class="text-sm font-medium">
      {{ label }} <span v-if="required" class="text-accent">*</span>
    </label>
    <input :id="id" :type="type" :value="modelValue" :placeholder="placeholder"
      :required="required" :aria-required="required || undefined"
      :aria-invalid="!!error" :aria-describedby="error ? `${id}-error` : undefined"
      class="h-10 rounded-control border border-muted/40 bg-surface px-3 text-base focus-visible:ring-2 focus-visible:ring-pine"
      @input="$emit('update:modelValue', ($event.target as HTMLInputElement).value)" />
    <p v-if="error" :id="`${id}-error`" class="text-sm text-[#C62828]">{{ error }}</p>
  </div>
</template>