import { defineStore } from 'pinia';
import { ref } from 'vue';

export const useToastStore = defineStore('toast', () => {
  const message = ref('');
  const type = ref<'success' | 'error' | 'info'>('info');
  const show = (msg: string, t: 'success' | 'error' | 'info' = 'info') => {
    message.value = msg; type.value = t;
    setTimeout(() => { message.value = ''; }, 5000);
  };
  return { message, type, show };
});