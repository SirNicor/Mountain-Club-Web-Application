import { defineStore } from 'pinia'
import { ref } from 'vue'
export interface Toast { id: number; type: 'success' | 'error' | 'info'; message: string }
export const useUiStore = defineStore('ui', () => {
  const toasts = ref<Toast[]>([])
  let seq = 0
  function toast(message: string, type: Toast['type'] = 'info') {
    const id = ++seq
    toasts.value.push({ id, type, message })
    setTimeout(() => dismiss(id), 5000)
  }
  function dismiss(id: number) { toasts.value = toasts.value.filter((t) => t.id !== id) }
  return { toasts, toast, dismiss }
})