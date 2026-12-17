<script setup lang="ts">
import { onMounted, ref } from 'vue'
import { RouterLink } from 'vue-router'
import { lookupsApi } from '@/api/lookups'
import type { ClubContactDto } from '@/api/types'
import LogoMark from './LogoMark.vue'
const contacts = ref<ClubContactDto[] | null>(null)
const failed = ref(false)
async function load() {
  failed.value = false
  try {
    const { data } = await lookupsApi.contacts()
    contacts.value = data.filter((c) => c.isPublic && c.isActive).sort((a, b) => a.displayOrder - b.displayOrder)
  } catch { failed.value = true }
}
function hrefOf(c: ClubContactDto): string | null {
  if (c.value.startsWith('http')) return c.value
  if (c.value.includes('@')) return `mailto:${c.value}`
  return null
}
onMounted(load)
</script>
<template>
  <footer class="bg-footerbg text-footertext">
    <div class="mx-auto grid max-w-6xl grid-cols-3 gap-10 px-6 py-12">
      <div>
        <div class="flex items-center gap-3 text-white"><LogoMark /><span class="font-bold uppercase tracking-wide">Горный клуб НПИ</span></div>
        <p class="mt-5 text-sm">Новочеркасск · с 2014 года</p>
        <p class="mt-1 text-sm">В горы, в лес, к своим.</p>
      </div>
      <nav aria-label="Навигация в подвале" class="text-sm">
        <div class="flex gap-5">
          <RouterLink class="hover:text-white" to="/about">О клубе</RouterLink>
          <RouterLink class="hover:text-white" to="/events">События</RouterLink>
          <RouterLink class="hover:text-white" to="/media">Медиа</RouterLink>
        </div>
        <div class="mt-3"><RouterLink class="hover:text-white" to="/glossary">Снаряжение и теория</RouterLink></div>
        <div class="mt-3"><RouterLink class="hover:text-white" to="/about/safety">Безопасность · Правила клуба</RouterLink></div>
      </nav>
      <div class="text-sm">
        <template v-if="contacts">
          <ul class="flex flex-col gap-3">
            <li v-for="c in contacts" :key="c.id">
              <a v-if="hrefOf(c)" :href="hrefOf(c)!" :target="c.value.startsWith('http') ? '_blank' : undefined" rel="noopener" class="hover:text-white">
                {{ c.description || c.type }} <span v-if="c.value.startsWith('http')" aria-hidden="true">↗</span>
              </a>
              <span v-else>{{ c.description || c.type }}: {{ c.value }}</span>
            </li>
          </ul>
          <p class="mt-3">Встречаемся на маршрутах</p>
        </template>
        <template v-else-if="failed">
          <p>Контакты недоступны. <button class="underline" @click="load">Повторить</button></p>
        </template>
        <template v-else>
          <div class="h-4 w-40 animate-pulse rounded bg-white/10" />
          <div class="mt-3 h-4 w-32 animate-pulse rounded bg-white/10" />
        </template>
      </div>
    </div>
    <div class="border-t border-white/10">
      <div class="mx-auto flex max-w-6xl items-center justify-between px-6 py-5 text-xs text-footertext/80">
        <span>© 2026 Вне тропы. Бережно к природе и друг к другу.</span>
        <RouterLink to="/about/privacy" class="hover:text-white">Политика конфиденциальности</RouterLink>
      </div>
    </div>
  </footer>
</template>