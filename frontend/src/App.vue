<script setup lang="ts">
import { RouterView } from "vue-router"
import AppToasts from "./components/ui/AppToasts.vue"
import ErrorBoundary from "./components/ui/ErrorBoundary.vue"
</script>
<template>
  <ErrorBoundary>
    <RouterView />
  </ErrorBoundary>
  <AppToasts />
</template>