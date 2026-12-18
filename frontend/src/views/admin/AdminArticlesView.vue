<script setup lang="ts">
import { onMounted, ref, watch } from 'vue'
import { RouterLink } from 'vue-router'
import { useArticlesAdmin } from '@/composables/useArticlesAdmin'
import { usePageTexts } from '@/composables/usePageTexts'
import { useReferencesStore } from '@/stores/references'
import { formatDate } from '@/utils/format'
import type { ArticleSortField, SortDirection } from '@/api/types'

const refs = useReferencesStore()
const list = useArticlesAdmin()
const texts = usePageTexts()
const tab = ref<'library' | 'pages' | 'drafts'>('library')

const {
  items, loading, failed, page, totalPages, search, sportCategoryId, status, sortBy, direction, busyId,
  load, rangeLabel, togglePublish, remove
} = list
const { pages, drafts, loading: pagesLoading, failed: pagesFailed, savingKey, errors, load: loadPages, isDirty, save } = texts

function applyTab() {
  if (tab.value === 'pages') { if (!pages.value && !pagesLoading.value) void loadPages(); return }
  status.value = tab.value === 'drafts' ? 'draft' : 'any'
  page.value = 1
  void load()
}
watch(tab, applyTab)
watch([search, sportCategoryId, sortBy, direction], () => { page.value = 1; void load() })
watch(page, () => { void load() })
onMounted(() => { void refs.loadAll(); applyTab() })

function setSort(v: string) { sortBy.value = Number(v) as ArticleSortField }
function flipDirection() { direction.value = (direction.value === 0 ? 1 : 0) as SortDirection }
</script>
<template>
  <div>
    <div class="flex items-start justify-between gap-6">
      <div>
        <p class="text-[13px] text-muted"><RouterLink to="/admin/articles" class="hover:text-pine">Управление</RouterLink> / Статьи и тексты</p>
        <h1 class="mt-2 text-text">Статьи и тексты сайта</h1>
        <p class="mt-2 text-sm text-muted">Библиотека знаний, словарь терминов и тексты публичных страниц.</p>
      </div>
      <RouterLink to="/admin/articles/new" class="rounded-control bg-pine px-5 py-3 font-semibold text-white hover:bg-pine/90">Новый материал ↗</RouterLink>
    </div>

    <div class="mt-6 flex gap-6 border-b border-black/10 text-sm">
      <button class="-mb-px border-b-2 pb-2" :class="tab === 'library' ? 'border-pine font-medium text-pine' : 'border-transparent text-muted hover:text-text'" @click="tab = 'library'">
        Библиотека<template v-if="tab === 'library'"> · {{ list.total.value }}</template>
      </button>
      <button class="-mb-px border-b-2 pb-2" :class="tab === 'pages' ? 'border-pine font-medium text-pine' : 'border-transparent text-muted hover:text-text'" @click="tab = 'pages'">Тексты страниц</button>
      <button class="-mb-px border-b-2 pb-2" :class="tab === 'drafts' ? 'border-pine font-medium text-pine' : 'border-transparent text-muted hover:text-text'" @click="tab = 'drafts'">Черновики</button>
    </div>

    <div v-if="tab !== 'pages'" class="mt-6">
      <div class="grid grid-cols-3 gap-4">
        <div>
          <label for="aa-q" class="block text-sm font-medium text-text">Поиск</label>
          <input id="aa-q" v-model="search" type="text" placeholder="Название или автор" class="mt-1 w-full rounded-control border border-black/10 bg-surface px-3 py-2 text-text" />
        </div>
        <div>
          <label for="aa-cat" class="block text-sm font-medium text-text">Тип материала</label>
          <select id="aa-cat" v-model="sportCategoryId" class="mt-1 w-full rounded-control border border-black/10 bg-surface px-3 py-2 text-text">
            <option value="0">Все типы</option>
            <option v-for="c in refs.sportCategories" :key="c.id" :value="String(c.id)">{{ c.name }}</option>
          </select>
        </div>
        <div>
          <label for="aa-sort" class="block text-sm font-medium text-text">Сортировка</label>
          <div class="mt-1 flex gap-2">
            <select id="aa-sort" :value="String(sortBy)" class="w-full rounded-control border border-black/10 bg-surface px-3 py-2 text-text" @change="setSort(($event.target as HTMLSelectElement).value)">
              <option value="0">По дате публикации</option>
              <option value="1">По названию</option>
              <option value="2">По просмотрам</option>
            </select>
            <button class="rounded-control border border-black/10 px-3 py-2 text-sm text-text hover:bg-black/5" @click="flipDirection">{{ direction === 0 ? '↑' : '↓' }}</button>
          </div>
        </div>
      </div>

      <div v-if="loading" class="mt-6 h-64 animate-pulse rounded-card bg-black/5" />
      <div v-else-if="failed" class="mt-6 rounded-card border border-black/5 bg-surface p-8 text-center">
        <p class="text-text">Не удалось загрузить статьи.</p>
        <button class="mt-3 rounded-control bg-pine px-4 py-2 text-sm font-semibold text-white" @click="load()">Повторить</button>
      </div>
      <p v-else-if="!items || items.length === 0" class="mt-6 rounded-card border border-black/5 bg-surface px-5 py-10 text-center text-sm text-muted">Материалов пока нет — создайте первый.</p>
      <table v-else class="mt-6 w-full text-sm">
        <thead>
          <tr class="bg-band text-left text-[12px] uppercase tracking-wide text-muted">
            <th class="px-4 py-3">Материал</th><th class="px-4 py-3">Категория</th><th class="px-4 py-3">Автор</th>
            <th class="px-4 py-3">Статус</th><th class="px-4 py-3">Гостям</th><th class="px-4 py-3">Просмотры</th><th class="px-4 py-3">Действия</th>
          </tr>
        </thead>
        <tbody>
          <tr v-for="a in items" :key="a.id" class="border-t border-black/5">
            <td class="px-4 py-3">
              <RouterLink :to="`/admin/articles/${a.id}/edit`" class="font-medium text-text hover:text-pine">{{ a.title }}</RouterLink>
              <p class="text-[12px] text-muted">/{{ a.slug }} · {{ formatDate(a.publishDate) }}</p>
            </td>
            <td class="px-4 py-3 text-muted">{{ a.sportCategoryName }}</td>
            <td class="px-4 py-3 text-muted">{{ a.authorName }}</td>
            <td class="px-4 py-3">
              <span class="rounded-full px-3 py-1 text-[12px] font-medium" :class="a.isPublished ? 'bg-pine/10 text-pine' : 'bg-black/5 text-muted'">
                {{ a.isPublished ? 'Опубликован' : 'Черновик' }}
              </span>
            </td>
            <td class="px-4 py-3 text-muted">{{ a.isGuestVisible ? 'да' : 'нет' }}</td>
            <td class="px-4 py-3 text-muted">{{ a.viewsCount }}</td>
            <td class="px-4 py-3">
              <div class="flex flex-wrap gap-2">
                <RouterLink :to="`/admin/articles/${a.id}/edit`" class="rounded-control border border-black/10 px-3 py-1 text-[13px] text-text hover:bg-black/5">Изменить</RouterLink>
                <button class="rounded-control border border-pine/30 px-3 py-1 text-[13px] font-medium text-pine hover:bg-pine/10 disabled:opacity-50" :disabled="busyId === a.id" @click="togglePublish(a)">
                  {{ a.isPublished ? 'Снять' : 'Опубликовать' }}
                </button>
                <button class="rounded-control px-3 py-1 text-[13px] font-medium text-[#C62828] hover:bg-[#C62828]/10 disabled:opacity-50" :disabled="busyId === a.id" @click="remove(a)">Удалить</button>
              </div>
            </td>
          </tr>
        </tbody>
      </table>

      <div v-if="items && items.length" class="mt-4 flex items-center justify-between text-sm text-muted">
        <span>{{ rangeLabel }}</span>
        <div class="flex gap-2">
          <button class="rounded-control border border-black/10 px-3 py-1 text-text hover:bg-black/5 disabled:opacity-50" :disabled="page <= 1" @click="page--">←</button>
          <span class="px-2 py-1">{{ page }} / {{ totalPages || 1 }}</span>
          <button class="rounded-control border border-black/10 px-3 py-1 text-text hover:bg-black/5 disabled:opacity-50" :disabled="page >= totalPages" @click="page++">→</button>
        </div>
      </div>
    </div>

    <div v-else class="mt-6 space-y-6">
      <div v-if="pagesLoading" class="h-64 animate-pulse rounded-card bg-black/5" />
      <div v-else-if="pagesFailed" class="rounded-card border border-black/5 bg-surface p-8 text-center">
        <p class="text-text">Не удалось загрузить тексты страниц.</p>
        <button class="mt-3 rounded-control bg-pine px-4 py-2 text-sm font-semibold text-white" @click="loadPages()">Повторить</button>
      </div>
      <p v-else-if="!pages || pages.length === 0" class="rounded-card border border-black/5 bg-surface px-5 py-10 text-center text-sm text-muted">Тексты страниц не найдены.</p>
      <section v-for="p in pages" v-else :key="p.pageKey" class="rounded-card border border-black/5 bg-surface p-6">
        <div class="flex items-center justify-between gap-4">
          <h2 class="text-text">{{ p.pageKey }}</h2>
          <label class="flex items-center gap-2 text-sm text-muted">
            <input type="checkbox" v-model="drafts[p.pageKey].isPublished" class="h-4 w-4 accent-pine" />
            опубликовано
          </label>
        </div>
        <label :for="`pg-title-${p.pageKey}`" class="mt-4 block text-sm font-medium text-text">Заголовок</label>
        <input :id="`pg-title-${p.pageKey}`" v-model="drafts[p.pageKey].title" type="text" class="mt-1 w-full rounded-control border border-black/10 bg-bg px-3 py-2 text-text" />
        <label :for="`pg-content-${p.pageKey}`" class="mt-4 block text-sm font-medium text-text">Содержимое (HTML)</label>
        <textarea :id="`pg-content-${p.pageKey}`" v-model="drafts[p.pageKey].content" rows="8" class="mt-1 w-full rounded-control border border-black/10 bg-bg px-3 py-2 font-mono text-[13px] text-text" />
        <label :for="`pg-meta-${p.pageKey}`" class="mt-4 block text-sm font-medium text-text">Meta description</label>
        <input :id="`pg-meta-${p.pageKey}`" v-model="drafts[p.pageKey].metaDescription" type="text" class="mt-1 w-full rounded-control border border-black/10 bg-bg px-3 py-2 text-text" />
        <div class="mt-4 flex items-center justify-between gap-4">
          <p v-if="errors[p.pageKey]" class="text-[13px] text-[#C62828]">{{ errors[p.pageKey] }}</p>
          <span v-else class="text-[12px] text-muted">Обновлено {{ formatDate(p.lastUpdatedAt) }}</span>
          <button class="rounded-control bg-pine px-4 py-2 text-sm font-semibold text-white hover:bg-pine/90 disabled:opacity-50"
            :disabled="!isDirty(p.pageKey, p) || savingKey === p.pageKey" @click="save(p.pageKey)">
            {{ savingKey === p.pageKey ? 'Сохранение…' : 'Сохранить текст' }}
          </button>
        </div>
      </section>
    </div>
  </div>
</template>