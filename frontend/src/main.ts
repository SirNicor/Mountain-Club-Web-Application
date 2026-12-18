import { createApp } from 'vue'
import { createPinia } from 'pinia'
import App from './App.vue'
import { router } from './router'
import { useAuthStore } from '@/stores/auth'
import './assets/main.css'

const app = createApp(App).use(createPinia())
useAuthStore().bootstrap().finally(() => {
  app.use(router).mount('#app')
})