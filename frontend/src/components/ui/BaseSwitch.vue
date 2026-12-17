<script setup lang="ts">
defineProps<{ modelValue: boolean; label: string; id: string }>()
defineEmits<{ 'update:modelValue': [value: boolean] }>()
</script>
<template>
  <div class="flex items-center gap-2">
    <button :id="id" type="button" role="switch" :aria-checked="modelValue" :aria-label="label"
      :class="['h-6 w-11 rounded-full transition-colors', modelValue ? 'bg-primary' : 'bg-muted/40']"
      @click="$emit('update:modelValue', !modelValue)">
      <span :class="['block h-5 w-5 translate-x-0.5 rounded-full bg-white transition-transform', modelValue && 'translate-x-[22px]']" />
    </button>
    <label :for="id" class="text-sm">{{ label }}</label>
  </div>
</template>