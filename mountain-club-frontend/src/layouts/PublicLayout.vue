<script setup lang="ts">
</script>
<template>
  <div class="min-h-screen flex flex-col">
    <header class="bg-surface shadow-sm">
      <div class="max-w-6xl mx-auto px-4 h-16 flex items-center justify-between">
        <span class="text-primary font-bold">Горный клуб</span>
      </div>
    </header>
    <main class="flex-grow container mx-auto px-4 py-8">
      <RouterView />
    </main>
    <footer class="bg-surface border-t mt-auto py-6 text-center text-muted text-sm">
      &copy; 2026 Горный клуб ЮРГПУ(НПИ)
    </footer>
  </div>
</template>