<script setup lang="ts">
import { RouterLink } from 'vue-router'
</script>
<template>
  <div class="flex min-h-screen flex-col items-center justify-center gap-4 bg-bg px-6 text-center">
    <p class="text-[80px] font-bold leading-none text-[#C62828]">403</p>
    <h1 class="text-[32px] font-bold">Недостаточно прав</h1>
    <p class="text-muted">Раздел недоступен вашей роли (матрица RBAC: docs/rbac.md backend).</p>
    <RouterLink to="/" class="mt-2 rounded-control bg-primary px-6 py-3 font-medium text-white hover:bg-primary/90">На главную</RouterLink>
  </div>
</template>