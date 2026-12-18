<script setup lang="ts">
import { RouterLink, RouterView } from 'vue-router'
import { computed } from 'vue'
import { useAuthStore } from '@/stores/auth'
import { ADMIN_PAGE_ROLES } from '@/constants/rbac'
const auth = useAuthStore()
const LABELS: Record<string, string> = {
  'admin/events': 'События', 'admin/articles': 'Статьи и тексты', 'admin/media': 'Медиа',
  'admin/equipment': 'Снаряжение', 'admin/users': 'Пользователи'
}
const links = computed(() =>
  Object.entries(ADMIN_PAGE_ROLES)
    .filter(([, r]) => r.some((x) => auth.roles.includes(x)))
    .map(([k]) => ({ to: `/${k}`, label: LABELS[k] ?? k }))
)
</script>
<template>
  <div class="flex min-h-screen bg-bg">
    <aside class="w-60 border-r border-black/5 bg-surface p-4">
      <p class="px-2 pb-4 text-sm font-bold uppercase tracking-wide text-pine">Админ-панель</p>
      <nav aria-label="Админ-навигация" class="flex flex-col gap-1">
        <RouterLink v-for="l in links" :key="l.to" :to="l.to"
          class="rounded-control px-3 py-2 text-sm hover:bg-black/5"
          active-class="bg-pine/10 text-pine font-medium">{{ l.label }}</RouterLink>
      </nav>
      <RouterLink v-if="ADMIN_PAGE_ROLES['admin/events'].some((r) => auth.roles.includes(r))" to="/admin/events/create"
        class="mt-3 rounded-control border border-pine/30 px-3 py-2 text-center text-sm font-medium text-pine hover:bg-pine/10">+ Новое событие</RouterLink>
    </aside>
    <div class="flex-1">
      <div class="flex h-14 items-center justify-between border-b border-black/5 bg-surface px-6">
        <span class="text-sm text-muted">{{ auth.user?.firstName }} {{ auth.user?.lastName }} · {{ auth.roles.join(', ') }}</span>
        <RouterLink to="/" class="text-sm text-secondary underline-offset-4 hover:underline">На сайт</RouterLink>
      </div>
      <main class="p-8"><RouterView /></main>
    </div>
  </div>
</template>