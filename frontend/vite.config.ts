import { defineConfig } from 'vite'
import vue from '@vitejs/plugin-vue'
import { resolve } from 'node:path'

export default defineConfig({
  plugins: [vue()],
  base: '/',
  build: {
    outDir: resolve(__dirname, '../src/Api/wwwroot'),
    emptyOutDir: false,
    rollupOptions: {
      output: {
        manualChunks: { vendor: ['vue', 'vue-router', 'pinia', 'axios'] }
      }
    }
  },
  resolve: { alias: { '@': resolve(__dirname, './src') } },
  server: {
    port: 5173,
    proxy: {
      '/api': { target: 'https://localhost:7063', changeOrigin: true, secure: false },
      '/backend-static': {
        target: 'https://localhost:7063',
        changeOrigin: true,
        secure: false,
        rewrite: (p) => p.replace(/^\/backend-static/, '')
      },
      '/health': { target: 'https://localhost:7063', changeOrigin: true, secure: false }
    }
  }
})