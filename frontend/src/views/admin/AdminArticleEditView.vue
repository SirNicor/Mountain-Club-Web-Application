<script setup lang="ts">
import { onBeforeUnmount, onMounted, ref } from 'vue'
import { onBeforeRouteLeave, RouterLink, useRoute, useRouter } from 'vue-router'
import { useArticleEditor } from '@/composables/useArticleEditor'
import { useReferencesStore } from '@/stores/references'
import { useUiStore } from '@/stores/ui'
import { formatDate } from '@/utils/format'
import { computed } from 'vue'
import EntityImageManager from '@/components/media/EntityImageManager.vue'

const route = useRoute()
const router = useRouter()
const refs = useReferencesStore()
const ui = useUiStore()

const articleId = computed(() => (route.params.id ? Number(route.params.id) : null))
const {
  mode, loading, loadFailed, saving, banner, errors, form, tagIds, dirty, slugTouched,
  authorName, publishDate, load, submit, toggleTag
} = useArticleEditor(articleId)

const justSaved = ref(false)

async function save() {
  const ok = await submit()
  if (!ok) { ui.toast('Не удалось сохранить — черновик остался в форме', 'error'); return }
  justSaved.value = true
  ui.toast(mode.value === 'new' ? 'Материал создан' : 'Материал сохранён', 'info')
  await router.push('/admin/articles')
}
const onBeforeUnload = (e: BeforeUnloadEvent) => {
  if (dirty.value && !justSaved.value) { e.preventDefault(); e.returnValue = '' }
}
onMounted(() => { void refs.loadAll(); window.addEventListener('beforeunload', onBeforeUnload) })
onBeforeUnmount(() => window.removeEventListener('beforeunload', onBeforeUnload))
onBeforeRouteLeave((_to, _from, next) => {
  if (dirty.value && !justSaved.value) next(window.confirm('Есть несохранённые изменения. Покинуть страницу?'))
  else next()
})
</script>
<template>
  <div>
    <div class="flex items-start justify-between gap-6">
      <div>
        <p class="text-[13px] text-muted"><RouterLink to="/admin/articles" class="hover:text-pine">Управление</RouterLink> / Статьи и тексты</p>
        <h1 class="mt-2 text-text">{{ mode === 'new' ? 'Новый материал' : 'Редактирование материала' }}</h1>
        <p v-if="mode === 'edit'" class="mt-2 text-sm text-muted">{{ authorName }} · {{ publishDate ? formatDate(publishDate) : 'не опубликовано' }}</p>
      </div>
      <button class="rounded-control bg-pine px-5 py-3 font-semibold text-white hover:bg-pine/90 disabled:opacity-60" :disabled="saving" @click="save">
        {{ saving ? 'Сохранение…' : 'Сохранить материал ↗' }}
      </button>
    </div>

    <div v-if="loading" class="mt-8 space-y-4">
      <div class="h-10 animate-pulse rounded-card bg-black/5" />
      <div class="h-64 animate-pulse rounded-card bg-black/5" />
    </div>
    <div v-else-if="loadFailed" class="mt-8 rounded-card border border-black/5 bg-surface p-8 text-center">
      <p class="text-text">Не удалось загрузить статью.</p>
      <button class="mt-3 rounded-control bg-pine px-4 py-2 text-sm font-semibold text-white" @click="load()">Повторить</button>
    </div>
    <div v-else class="mt-8 grid grid-cols-[1fr_340px] items-start gap-6">
      <div class="space-y-6">
        <p v-if="banner" class="rounded-card border border-[#C62828]/30 bg-[#C62828]/5 px-4 py-3 text-sm text-[#C62828]">{{ banner }}</p>
        <p v-if="mode === 'edit'" class="rounded-card border border-black/10 bg-band px-4 py-3 text-[13px] text-muted">
          Backend пока не реализует обновление полей статьи (нет PUT /api/admin/articles/{id}): заголовок, текст, категория, теги и slug применяются локально до появления endpoint'а; статус публикации сохраняется через реальный API.
        </p>

        <div>
          <label for="ar-title" class="block text-sm font-medium text-text">Заголовок *</label>
          <input id="ar-title" v-model="form.title" type="text" placeholder="Рюкзак для осеннего похода" class="mt-1 w-full rounded-control border border-black/10 bg-surface px-3 py-2 text-text" />
          <p v-if="errors.title" class="mt-1 text-[13px] text-[#C62828]">{{ errors.title }}</p>
        </div>

        <div>
          <label for="ar-slug" class="block text-sm font-medium text-text">Адрес страницы (slug)</label>
          <input id="ar-slug" v-model="form.slug" type="text" class="mt-1 w-full rounded-control border border-black/10 bg-surface px-3 py-2 text-text" @input="slugTouched = true" />
          <p class="mt-1 text-[12px] text-muted">Генерируется из заголовка, можно править вручную.</p>
        </div>

        <div>
          <label for="ar-content" class="block text-sm font-medium text-text">Текст материала *</label>
          <textarea id="ar-content" v-model="form.content" rows="14" placeholder="01. Не больше, а точнее…" class="mt-1 w-full rounded-control border border-black/10 bg-surface px-3 py-2 text-text" />
          <p class="mt-1 text-[12px] text-muted">Поддерживается разметка HTML: абзацы, заголовки H2/H3, списки, ссылки.</p>
          <p v-if="errors.content" class="mt-1 text-[13px] text-[#C62828]">{{ errors.content }}</p>
        </div>

        <EntityImageManager v-if="articleId !== null" kind="article" :entity-id="articleId" />

        <div>
          <label for="ar-meta" class="block text-sm font-medium text-text">Meta description</label>
          <textarea id="ar-meta" v-model="form.metaDescription" rows="2" class="mt-1 w-full rounded-control border border-black/10 bg-surface px-3 py-2 text-text" />
          <p v-if="errors.metaDescription" class="mt-1 text-[13px] text-[#C62828]">{{ errors.metaDescription }}</p>
        </div>
      </div>

      <aside class="rounded-card border border-black/5 bg-surface p-6">
        <h2 class="text-text">Параметры</h2>

        <div class="mt-4">
          <label for="ar-cat" class="block text-sm font-medium text-text">Категория (спорт) *</label>
          <select id="ar-cat" v-model="form.sportCategoryId" class="mt-1 w-full rounded-control border border-black/10 bg-bg px-3 py-2 text-text">
            <option value="0" disabled>Выберите категорию</option>
            <option v-for="c in refs.sportCategories" :key="c.id" :value="String(c.id)">{{ c.name }}</option>
          </select>
          <p v-if="errors.sportCategoryId" class="mt-1 text-[13px] text-[#C62828]">{{ errors.sportCategoryId }}</p>
        </div>

        <div class="mt-4">
          <p class="text-sm font-medium text-text">Теги</p>
          <div class="mt-2 flex flex-wrap gap-2">
            <button v-for="t in refs.tags" :key="t.id" type="button" @click="toggleTag(t.id)"
              class="rounded-full border px-3 py-1 text-[13px]"
              :class="tagIds.includes(t.id) ? 'border-pine bg-pine/10 text-pine' : 'border-black/10 text-muted hover:bg-black/5'">
              {{ t.name }}
            </button>
          </div>
          <p class="mt-1 text-[12px] text-muted">API не возвращает текущие теги статьи — выбранный набор заменяет теги при сохранении.</p>
        </div>

        <div class="mt-4 space-y-2">
          <label class="flex items-center gap-2 text-sm text-text">
            <input v-model="form.isPublished" type="checkbox" class="h-4 w-4 accent-pine" />
            Опубликован
          </label>
          <label class="flex items-center gap-2 text-sm text-text">
            <input v-model="form.isGuestVisible" type="checkbox" class="h-4 w-4 accent-pine" />
            Видим гостям
          </label>
        </div>

        <div v-if="mode === 'edit' && form.slug" class="mt-5 border-t border-black/5 pt-4">
          <RouterLink :to="`/glossary/${form.slug}`" class="rounded-control border border-pine/30 px-4 py-2 text-sm font-medium text-pine hover:bg-pine/10">Предпросмотр ↗</RouterLink>
          <p class="mt-2 text-[12px] text-muted">Доступ: администратор и редактор. Изменения видны на сайте после сохранения.</p>
        </div>

        <button class="mt-5 w-full rounded-control bg-pine px-4 py-3 font-semibold text-white hover:bg-pine/90 disabled:opacity-60" :disabled="saving" @click="save">
          {{ saving ? 'Сохранение…' : 'Сохранить материал ↗' }}
        </button>
      </aside>
    </div>
  </div>
</template>