<script setup lang="ts">
import { computed, onBeforeUnmount, onMounted, ref } from 'vue'
import { RouterLink, useRouter } from 'vue-router'
import { useAuthStore } from '@/stores/auth'
import { useUiStore } from '@/stores/ui'
import { firstAdminRoute } from '@/constants/rbac'
defineProps<{ hasAdmin: boolean }>()
const auth = useAuthStore(); const ui = useUiStore(); const router = useRouter()
const adminEntry = computed(() => firstAdminRoute(auth.roles) ?? '/admin/events')
const open = ref(false); const root = ref<HTMLElement | null>(null)
function out(e: MouseEvent) { if (root.value && !root.value.contains(e.target as Node)) open.value = false }
const onKey = (ev: KeyboardEvent) => { if (ev.key === 'Escape') open.value = false }
onMounted(() => { document.addEventListener('click', out); document.addEventListener('keydown', onKey) })
onBeforeUnmount(() => { document.removeEventListener('click', out); document.removeEventListener('keydown', onKey) })
async function logout() {
  open.value = false
  await auth.logout(); ui.toast('Вы вышли из аккаунта', 'info')
  await router.push({ name: 'home' })
}
</script>
<template>
  <div ref="root" class="relative">
    <button class="flex items-center gap-2 rounded-control border border-pine/30 px-4 py-2 text-sm font-medium text-pine"
      aria-haspopup="menu" :aria-expanded="open" @click="open = !open">
      {{ auth.user?.firstName ?? auth.user?.login }} <span aria-hidden="true">▾</span>
    </button>
    <div v-if="open" role="menu" class="absolute right-0 z-40 mt-2 w-56 rounded-card border border-black/5 bg-surface p-2 shadow-lg">
      <RouterLink to="/profile" role="menuitem" class="block rounded-control px-3 py-2 text-sm hover:bg-black/5" @click="open = false">Личный кабинет</RouterLink>
      <RouterLink v-if="hasAdmin" :to="adminEntry" role="menuitem" class="block rounded-control px-3 py-2 text-sm hover:bg-black/5" @click="open = false">Админ-панель</RouterLink>
      <button role="menuitem" class="block w-full rounded-control px-3 py-2 text-left text-[#C62828] hover:bg-black/5" @click="logout">Выйти</button>
    </div>
  </div>
</template>