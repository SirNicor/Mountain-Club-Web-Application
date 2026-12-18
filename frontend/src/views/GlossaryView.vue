<script setup lang="ts">
import { onMounted, watch } from 'vue'
import { RouterLink, useRoute, useRouter } from 'vue-router'
import { useLibraryArticles } from '@/composables/useLibraryArticles'
import { useReferencesStore } from '@/stores/references'
import { formatDate } from '@/utils/format'
import { resolveMediaUrl } from '@/utils/media'
import type { ArticleSortField, SortDirection } from '@/api/types'

const refs = useReferencesStore()
const route = useRoute()
const router = useRouter()
const {
  items, loading, failed, page, totalPages, search, sportCategoryId,
  author, authors, sortBy, direction, load, loadAuthors, rangeLabel
} = useLibraryArticles()

function setAuthor(name: string) {
  author.value = name
}

watch([search, sportCategoryId, sortBy, direction], () => { page.value = 1; void load() })
watch(author, (v) => {
  page.value = 1
  void router.replace({ query: v ? { author: v } : {} })
  void load()
})
watch(page, () => { void load() })
onMounted(async () => {
  const q = route.query.author
  if (typeof q === 'string' && q) author.value = q
  void refs.loadAll()
  void loadAuthors()
  await load()
})

function firstImage(html: string): string | null {
  const m = /<img[^>]+src="([^"]+)"/i.exec(String(html))
  return m ? resolveMediaUrl(m[1]) : null
}
function setSort(v: string) { sortBy.value = Number(v) as ArticleSortField }
function flip() { direction.value = (direction.value === 0 ? 1 : 0) as SortDirection }
</script>
<template>
  <div class="mx-auto max-w-6xl px-6 pt-10 pb-16">
    <nav aria-label="Хлебные крошки" class="text-sm text-muted">
      <RouterLink to="/" class="hover:text-pine">Главная</RouterLink>
      <span aria-hidden="true"> / </span>
      <span class="text-text">Библиотека</span>
    </nav>
    <h1 class="mt-6">Библиотека знаний</h1>
    <p class="mt-4 text-muted">Статьи клуба: методика, безопасность и отчёты о выездах.</p>

    <div class="mt-8 grid grid-cols-4 gap-4">
      <div>
        <label for="lib-q" class="block text-sm font-medium text-text">Поиск</label>
        <input id="lib-q" v-model="search" type="text" placeholder="Название статьи" class="mt-1 w-full rounded-control border border-black/10 bg-surface px-3 py-2 text-text" />
      </div>
      <div>
        <label for="lib-cat" class="block text-sm font-medium text-text">Направление</label>
        <select id="lib-cat" v-model="sportCategoryId" class="mt-1 w-full rounded-control border border-black/10 bg-surface px-3 py-2 text-text">
          <option value="0">Все направления</option>
          <option v-for="c in refs.sportCategories" :key="c.id" :value="String(c.id)">{{ c.name }}</option>
        </select>
      </div>
      <div>
        <label for="lib-author" class="block text-sm font-medium text-text">Автор</label>
        <select id="lib-author" v-model="author" class="mt-1 w-full rounded-control border border-black/10 bg-surface px-3 py-2 text-text">
          <option value="">Все авторы</option>
          <option v-for="a in authors" :key="a" :value="a">{{ a }}</option>
        </select>
      </div>
      <div>
        <label for="lib-sort" class="block text-sm font-medium text-text">Сортировка</label>
        <div class="mt-1 flex gap-2">
          <select id="lib-sort" :value="String(sortBy)" class="w-full rounded-control border border-black/10 bg-surface px-3 py-2 text-text" @change="setSort(($event.target as HTMLSelectElement).value)">
            <option value="0">Сначала новые</option>
            <option value="1">По названию</option>
            <option value="2">По просмотрам</option>
          </select>
          <button class="rounded-control border border-black/10 px-3 py-2 text-sm text-text hover:bg-black/5" @click="flip">{{ direction === 0 ? '↑' : '↓' }}</button>
        </div>
      </div>
    </div>

    <p v-if="author" class="mt-4 text-sm text-muted">
      Показаны статьи автора <span class="font-medium text-pine">{{ author }}</span>.
      <button class="ml-2 underline underline-offset-4 hover:text-pine" @click="setAuthor('')">Сбросить</button>
    </p>

    <div v-if="loading" class="mt-8 grid grid-cols-3 gap-6">
      <div v-for="i in 6" :key="i" class="h-48 animate-pulse rounded-card bg-black/5" />
    </div>
    <div v-else-if="failed" class="mt-8 rounded-card border border-black/5 bg-surface p-8 text-center">
      <p class="text-text">Не удалось загрузить библиотеку.</p>
      <button class="mt-3 rounded-control bg-pine px-4 py-2 text-sm font-semibold text-white" @click="load()">Повторить</button>
    </div>
    <p v-else-if="!items || items.length === 0" class="mt-8 rounded-card border border-black/5 bg-surface px-5 py-10 text-center text-sm text-muted">
      {{ author ? `У автора ${author} нет материалов по текущим фильтрам.` : 'Материалов пока нет — загляните позже.' }}
    </p>
    <div v-else class="mt-8 grid grid-cols-3 gap-6">
      <article v-for="a in items" :key="a.id"
        class="hover-lift relative flex flex-col rounded-card border border-black/5 bg-surface p-5 transition-colors hover:border-pine/30">
        <RouterLink :to="`/glossary/${a.slug}`" class="absolute inset-0 z-[1] rounded-card focus-visible:ring-2 focus-visible:ring-pine" :aria-label="`Открыть статью: ${a.title}`"></RouterLink>
        <img v-if="firstImage(a.content)" :src="firstImage(a.content)!" :alt="a.title" loading="lazy"
          class="-mx-5 -mt-5 mb-4 h-36 w-[calc(100%+2.5rem)] rounded-t-card object-cover" />
        <p class="text-[12px] uppercase tracking-wide text-muted">{{ a.sportCategoryName }}</p>
        <h2 class="mt-2 text-[18px] font-semibold leading-snug text-text">{{ a.title }}</h2>
        <p class="mt-2 line-clamp-3 text-sm text-muted">{{ a.content.replace(/<[^>]+>/g, ' ').slice(0, 180) }}</p>
        <p class="mt-auto pt-4 text-[12px] text-muted">
          <button type="button" class="relative z-[2] underline-offset-4 hover:text-pine hover:underline" :title="`Статьи автора ${a.authorName}`" @click="setAuthor(a.authorName)">{{ a.authorName }}</button>
          · {{ formatDate(a.publishDate) }} · {{ a.viewsCount }} просм.
        </p>
      </article>
    </div>

    <div v-if="items && items.length" class="mt-8 flex items-center justify-between text-sm text-muted">
      <span>{{ rangeLabel }}</span>
      <div class="flex gap-2">
        <button class="rounded-control border border-black/10 px-3 py-1 text-text hover:bg-black/5 disabled:opacity-50" :disabled="page <= 1" @click="page--">←</button>
        <span class="px-2 py-1">{{ page }} / {{ totalPages || 1 }}</span>
        <button class="rounded-control border border-black/10 px-3 py-1 text-text hover:bg-black/5 disabled:opacity-50" :disabled="page >= totalPages" @click="page++">→</button>
      </div>
    </div>
  </div>
</template>