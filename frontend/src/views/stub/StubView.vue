<script setup lang="ts">
import PageHeader from '@/components/ui/PageHeader.vue'
import EmptyState from '@/components/ui/EmptyState.vue'
withDefaults(defineProps<{ title: string; note?: string }>(), { note: 'Раздел будет реализован на своём этапе (P2+).' })
</script>
<template>
  <div class="mx-auto max-w-6xl px-6 py-12">
    <PageHeader :title="title" />
    <EmptyState title="Раздел в разработке" :text="note" />
  </div>
</template>