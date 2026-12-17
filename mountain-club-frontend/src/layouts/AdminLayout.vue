<script setup lang="ts">
</script>
<template>
  <div class="min-h-screen flex bg-bg">
    <aside class="w-64 bg-surface border-r p-4">
      <span class="font-bold text-primary">Админ-панель</span>
    </aside>
    <main class="flex-grow p-8">
      <RouterView />
    </main>
  </div>
</template>