<script setup lang="ts">
defineProps<{ message?: string }>()
defineEmits<{ retry: [] }>()
</script>
<template>
  <div role="alert" class="flex flex-col items-center gap-3 rounded-card border border-[#C62828]/30 bg-[#C62828]/5 p-8 text-center">
    <p class="font-medium text-[#C62828]">{{ message ?? 'Не удалось загрузить данные' }}</p>
    <button class="rounded-control border border-[#C62828]/40 px-4 py-1.5 text-sm text-[#C62828] hover:bg-[#C62828]/10" @click="$emit('retry')">Повторить</button>
  </div>
</template>