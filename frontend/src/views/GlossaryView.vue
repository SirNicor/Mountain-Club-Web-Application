<script setup lang="ts">
import { computed, onMounted, ref } from 'vue'
import { RouterLink, useRoute } from 'vue-router'
import { useReferencesStore } from '@/stores/references'
import { useArticlesLibrary, type ArticleSortKey } from '@/composables/useArticlesLibrary'
import { useEquipmentLibrary, type EquipmentSortKey } from '@/composables/useEquipmentLibrary'
import { SortDirection } from '@/api/types'
import ArticleCard from '@/components/library/ArticleCard.vue'
import EquipmentCard from '@/components/library/EquipmentCard.vue'
import BaseTabs from '@/components/ui/BaseTabs.vue'
import BaseInput from '@/components/ui/BaseInput.vue'
import BaseSelect from '@/components/ui/BaseSelect.vue'
import BaseButton from '@/components/ui/BaseButton.vue'
import BasePagination from '@/components/ui/BasePagination.vue'
import FilterBar from '@/components/ui/FilterBar.vue'
import SortSelect from '@/components/ui/SortSelect.vue'
import SkeletonBlock from '@/components/ui/SkeletonBlock.vue'
import ErrorState from '@/components/ui/ErrorState.vue'
import EmptyState from '@/components/ui/EmptyState.vue'

const refs = useReferencesStore()
const art = useArticlesLibrary()
const eq = useEquipmentLibrary()
const tab = ref<'articles' | 'equipment'>('articles')

const route = useRoute()
onMounted(() => {
  const a = route.query.author
  if (typeof a === 'string' && a) art.author.value = a
  refs.loadAll(); art.load(); eq.load()
})

const tabs = computed(() => [
  { key: 'articles', label: 'Статьи' },
  { key: 'equipment', label: 'Снаряжение' }
])
const categoryOptions = computed(() => [
  { value: '', label: 'Все направления' },
  ...refs.sportCategories.map((c) => ({ value: String(c.id), label: c.name }))
])
const authorOptions = computed(() => [
  { value: '', label: 'Все авторы' },
  ...art.authors.value.map((a) => ({ value: a, label: a }))
])
const articleSortOptions = [
  { value: 'publishDate', label: 'Дата публикации' },
  { value: 'title', label: 'Название' },
  { value: 'views', label: 'Популярность' }
]
const equipmentCategoryOptions = computed(() => [
  { value: '', label: 'Все категории' },
  ...eq.categories.value.map((c) => ({ value: c, label: c }))
])
const equipmentConditionOptions = computed(() => [
  { value: '', label: 'Любое состояние' },
  ...eq.conditions.value.map((c) => ({ value: c, label: c }))
])
const equipmentSortOptions = [
  { value: 'name', label: 'Название' },
  { value: 'category', label: 'Категория' },
  { value: 'condition', label: 'Состояние' }
]
</script>
<template>
  <div class="mx-auto max-w-6xl px-6 py-8">
    <nav aria-label="Хлебные крошки" class="text-sm text-muted">
      <RouterLink to="/" class="hover:text-pine">Главная</RouterLink>
      <span aria-hidden="true"> / </span>
      <span class="text-text">Знания, которые идут с тобой</span>
    </nav>
    <h1 class="mt-5">Знания, которые идут с тобой</h1>
    <p class="mt-3 text-muted">Понятная теория, проверенное снаряжение и словарь outdoor-терминов.</p>

    <div class="mt-8"><BaseTabs v-model="tab" :items="tabs" /></div>

    <section v-if="tab === 'articles'" class="mt-6">
      <FilterBar @reset="art.reset">
        <div class="grid flex-1 grid-cols-4 gap-4">
          <BaseInput id="a-q" label="Поиск" placeholder="Название материала" :model-value="art.search.value"
            @update:model-value="(v: string) => { art.search.value = v; art.touch() }" />
          <BaseSelect id="a-cat" label="Вид спорта" :model-value="String(art.categoryId.value ?? '')" :options="categoryOptions"
            @update:model-value="(v: string) => { art.categoryId.value = v ? Number(v) : null; art.touch() }" />
          <BaseSelect id="a-author" label="Автор" :model-value="art.author.value" :options="authorOptions"
            @update:model-value="(v: string) => { art.author.value = v; art.touch() }" />
          <div class="grid grid-cols-2 gap-2">
            <BaseInput id="a-from" label="Дата с" type="date" :model-value="art.dateFrom.value"
              @update:model-value="(v: string) => { art.dateFrom.value = v; art.touch() }" />
            <BaseInput id="a-to" label="Дата по" type="date" :model-value="art.dateTo.value"
              @update:model-value="(v: string) => { art.dateTo.value = v; art.touch() }" />
          </div>
        </div>
      </FilterBar>

      <div class="mt-6 flex items-center justify-between gap-6">
        <p v-if="art.all.value" class="text-sm text-muted">{{ art.filtered.value.length }} материалов · {{ art.paged.value.length }} на странице</p>
        <SkeletonBlock v-else h="h-4" class="w-56" />
        <SortSelect id="a-sort" :field="art.sort.value" :direction="art.desc.value ? SortDirection.Desc : SortDirection.Asc"
          :options="articleSortOptions"
          @update:field="(v: string) => { art.sort.value = v as ArticleSortKey; art.touch() }"
          @update:direction="(v: SortDirection) => { art.desc.value = v === SortDirection.Desc; art.touch() }" />
      </div>

      <div class="mt-6">
        <div v-if="art.failed.value"><ErrorState message="Не удалось загрузить статьи" @retry="art.load" /></div>
        <div v-else-if="!art.all.value" class="grid grid-cols-3 gap-6">
          <SkeletonBlock v-for="i in 6" :key="i" h="h-72" />
        </div>
        <EmptyState v-else-if="art.paged.value.length === 0" title="Ничего не найдено"
          text="Попробуйте изменить запрос или сбросить фильтры.">
          <BaseButton variant="ghost" class="mt-4" @click="art.reset">Сбросить фильтры</BaseButton>
        </EmptyState>
        <div v-else class="grid grid-cols-3 gap-6">
          <ArticleCard v-for="a in art.paged.value" :key="a.id" :article="a" />
        </div>
      </div>

      <div class="mt-8 flex items-center justify-between gap-6 border-t border-muted/20 pt-5">
        <p class="text-sm text-muted">{{ art.rangeFrom.value }}–{{ art.rangeTo.value }} из {{ art.filtered.value.length }} материалов</p>
        <BasePagination :page="art.safePage.value" :total-pages="art.totalPages.value" @change="art.setPage" />
      </div>
    </section>

    <section v-else class="mt-6">
      <FilterBar @reset="eq.reset">
        <div class="grid flex-1 grid-cols-3 gap-4">
          <BaseInput id="e-q" label="Поиск" placeholder="Название или описание" :model-value="eq.search.value"
            @update:model-value="(v: string) => { eq.search.value = v; eq.touch() }" />
          <BaseSelect id="e-cat" label="Категория" :model-value="eq.category.value" :options="equipmentCategoryOptions"
            @update:model-value="(v: string) => { eq.category.value = v; eq.touch() }" />
          <BaseSelect id="e-cond" label="Состояние" :model-value="eq.condition.value" :options="equipmentConditionOptions"
            @update:model-value="(v: string) => { eq.condition.value = v; eq.touch() }" />
        </div>
      </FilterBar>

      <div class="mt-6 flex items-center justify-between gap-6">
        <p v-if="eq.all.value" class="text-sm text-muted">{{ eq.filtered.value.length }} позиций · {{ eq.paged.value.length }} на странице</p>
        <SkeletonBlock v-else h="h-4" class="w-56" />
        <SortSelect id="e-sort" :field="eq.sort.value" :direction="eq.desc.value ? SortDirection.Desc : SortDirection.Asc"
          :options="equipmentSortOptions"
          @update:field="(v: string) => { eq.sort.value = v as EquipmentSortKey; eq.touch() }"
          @update:direction="(v: SortDirection) => { eq.desc.value = v === SortDirection.Desc; eq.touch() }" />
      </div>

      <div class="mt-6">
        <div v-if="eq.failed.value"><ErrorState message="Не удалось загрузить снаряжение" @retry="eq.load" /></div>
        <div v-else-if="!eq.all.value" class="grid grid-cols-3 gap-6">
          <SkeletonBlock v-for="i in 6" :key="i" h="h-56" />
        </div>
        <EmptyState v-else-if="eq.paged.value.length === 0" title="Ничего не найдено"
          text="Попробуйте другой запрос или сбросьте фильтры.">
          <BaseButton variant="ghost" class="mt-4" @click="eq.reset">Сбросить фильтры</BaseButton>
        </EmptyState>
        <div v-else class="grid grid-cols-3 gap-6">
          <EquipmentCard v-for="e in eq.paged.value" :key="e.id" :item="e" />
        </div>
      </div>

      <div class="mt-8 flex items-center justify-between gap-6 border-t border-muted/20 pt-5">
        <p class="text-sm text-muted">{{ eq.rangeFrom.value }}–{{ eq.rangeTo.value }} из {{ eq.filtered.value.length }} позиций</p>
        <BasePagination :page="eq.safePage.value" :total-pages="eq.totalPages.value" @change="eq.setPage" />
      </div>
    </section>
  </div>
</template>