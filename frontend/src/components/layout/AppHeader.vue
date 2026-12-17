<script setup lang="ts">
import { onBeforeUnmount, onMounted, ref } from 'vue'
import { useRoute, RouterLink } from 'vue-router'
import { useAuthStore } from '@/stores/auth'
import { hasAnyAdminRole } from '@/constants/rbac'
import LogoMark from './LogoMark.vue'
import ProfileMenu from './ProfileMenu.vue'

const auth = useAuthStore()
const route = useRoute()
const scrolled = ref(false)
const onScroll = () => { scrolled.value = window.scrollY > 8 }
onMounted(() => { onScroll(); window.addEventListener('scroll', onScroll, { passive: true }) })
onBeforeUnmount(() => window.removeEventListener('scroll', onScroll))

const nav = [
  { to: '/', label: 'Главная' },
  { to: '/about', label: 'О клубе' },
  { to: '/events', label: 'События' },
  { to: '/media', label: 'Медиа' },
  { to: '/glossary', label: 'Снаряжение и теория' }
]

const isActive = (to: string) =>
  to === '/' ? route.path === '/' : route.path === to || route.path.startsWith(to + '/')
</script>
<template>
  <header class="sticky top-0 z-50 border-b transition-all duration-300"
    :class="scrolled ? 'border-black/10 bg-headerbg/90 shadow-[0_10px_30px_rgba(18,59,44,0.08)] backdrop-blur-md' : 'border-black/5 bg-headerbg'">
    <div class="mx-auto flex h-20 max-w-6xl items-center justify-between gap-6 px-6">
      <RouterLink to="/" class="flex items-center gap-3 text-pine">
        <LogoMark />
        <span class="text-lg font-bold uppercase tracking-wide text-[#12291C]">Горный клуб НПИ им В.Овсянникова</span>
      </RouterLink>
      <nav aria-label="Основная навигация" class="flex items-center gap-7">
        <RouterLink v-for="it in nav" :key="it.to" :to="it.to"
          :aria-current="isActive(it.to) ? 'page' : undefined"
          class="border-b-2 pb-1 text-[15px] transition-colors"
          :class="isActive(it.to) ? 'border-pine font-medium text-pine' : 'border-transparent text-text hover:text-pine'">
          {{ it.label }}
        </RouterLink>
      </nav>
      <ProfileMenu v-if="auth.accessToken" :has-admin="hasAnyAdminRole(auth.roles)" />
      <RouterLink v-else to="/login"
        class="inline-flex items-center gap-2 rounded-control border border-pine/30 bg-surface/60 px-5 py-3 font-semibold text-pine transition-colors hover:bg-pine/10">
        Войти в клуб <span aria-hidden="true">↗</span>
      </RouterLink>
    </div>
  </header>
</template>