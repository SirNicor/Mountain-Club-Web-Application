<script setup lang="ts">
import { onErrorCaptured, ref } from "vue"

const error = ref<Error | null>(null)

onErrorCaptured((err: Error) => {
  error.value = err
  return false
})

function reset() {
  error.value = null
}
</script>
<template>
  <slot v-if="!error" />
  <div v-else class="flex min-h-[60vh] flex-col items-center justify-center gap-4 bg-bg px-6 text-center">
    <p class="text-[80px] font-bold leading-none text-[#C62828]">500</p>
    <h1 class="text-[32px] font-bold">Что-то пошло не так</h1>
    <p class="max-w-md text-muted">{{ error.message || "Непредвиденная ошибка в приложении." }}</p>
    <button class="mt-2 rounded-control bg-pine px-6 py-3 font-medium text-white hover:bg-pine/90" @click="reset">Попробовать снова</button>
  </div>
</template>