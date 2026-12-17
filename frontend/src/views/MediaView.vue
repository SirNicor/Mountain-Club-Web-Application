<script setup lang="ts">
import { computed, onMounted, ref } from 'vue'
import { RouterLink } from 'vue-router'
import { useAlbumsLibrary, type AlbumGroupKey, type AlbumSortKey, type AlbumRow } from '@/composables/useAlbumsLibrary'
import { useReveal } from '@/composables/useReveal'
import { pluralRu } from '@/utils/format'
import AlbumCard from '@/components/media/AlbumCard.vue'
import BaseSelect from '@/components/ui/BaseSelect.vue'
import BasePagination from '@/components/ui/BasePagination.vue'
import SkeletonBlock from '@/components/ui/SkeletonBlock.vue'
import ErrorState from '@/components/ui/ErrorState.vue'
import EmptyState from '@/components/ui/EmptyState.vue'

const lib = useAlbumsLibrary()
const { refs, failed, groupBy, typeId, sort, filtered, paged, groups, totalPages, safePage, rangeFrom, rangeTo } = lib
const root = ref<HTMLElement | null>(null)
useReveal(root)
onMounted(() => { refs.loadAll(); lib.load() })

const groupOptions = [
  { value: 'month', label: 'По месяцам' },
  { value: 'none', label: 'Списком' }
]
const typeOptions = computed(() => [
  { value: '', label: 'Все типы события' },
  ...refs.eventTypes.map((t) => ({ value: String(t.id), label: t.name }))
])
const sortOptions = [
  { value: 'dateDesc', label: 'Дата · новые сначала' },
  { value: 'dateAsc', label: 'Дата · старые сначала' },
  { value: 'type', label: 'Тип события' },
  { value: 'photos', label: 'Количество фото' }
]
const variantOf = (row: AlbumRow) => {
  const code = row.event ? (refs.eventTypes.find((t) => t.id === row.event?.eventTypeId)?.code ?? '') : ''
  if (code === 'Climb') return 'ridge'
  if (code === 'Training') return 'cliff'
  if (code === 'Competition') return 'map'
  if (code === 'Lecture') return 'backpack'
  return 'karelia'
}
</script>
<template>
  <div ref="root" class="mx-auto max-w-6xl px-6 py-8">
    <nav aria-label="Хлебные крошки" class="text-sm text-muted">
      <RouterLink to="/" class="hover:text-pine">Главная</RouterLink>
      <span aria-hidden="true"> / </span>
      <span class="text-text">То, что хочется сохранить</span>
    </nav>
    <h1 class="mt-5">То, что хочется сохранить</h1>
    <p class="mt-3 text-muted">Фотоальбомы и рассказы с маршрутов. Наш общий дневник приключений.</p>

    <div class="mt-8 grid grid-cols-3 gap-4">
      <BaseSelect id="m-group" label="Группировать" :model-value="groupBy" :options="groupOptions"
        @update:model-value="(v: string) => { groupBy = v as AlbumGroupKey; lib.touch() }" />
      <BaseSelect id="m-type" label="Тип события" :model-value="String(typeId ?? '')" :options="typeOptions"
        @update:model-value="(v: string) => { typeId = v ? Number(v) : null; lib.touch() }" />
      <BaseSelect id="m-sort" label="Сортировать" :model-value="sort" :options="sortOptions"
        @update:model-value="(v: string) => { sort = v as AlbumSortKey; lib.touch() }" />
    </div>

    <div class="mt-8">
      <div v-if="failed"><ErrorState message="Не удалось загрузить альбомы" @retry="lib.load" /></div>
      <div v-else-if="!lib.albums.value" class="grid grid-cols-3 gap-6">
        <SkeletonBlock v-for="i in 6" :key="i" h="h-80" />
      </div>
      <EmptyState v-else-if="paged.length === 0" title="Альбомов не найдено"
        text="Попробуйте изменить тип события или группировку.">
        <button type="button" class="mt-4 inline-flex h-10 items-center gap-2 rounded-control border border-pine/40 px-4 text-sm font-semibold text-pine hover:bg-pine/10" @click="lib.reset">
          Сбросить фильтры
        </button>
      </EmptyState>
      <div v-else class="flex flex-col gap-10">
        <section v-for="g in groups" :key="g.key">
          <div v-if="g.label" class="flex items-baseline justify-between gap-4">
            <h2 class="text-[22px] font-bold">{{ g.label }}</h2>
            <p class="text-sm text-muted">{{ g.items.length }} {{ pluralRu(g.items.length, 'альбом', 'альбома', 'альбомов') }}</p>
          </div>
          <div class="mt-5 grid grid-cols-3 gap-6">
            <div v-for="row in g.items" :key="row.album.id" class="reveal" data-reveal>
              <AlbumCard :album="row.album" :type-name="row.typeName" :date-label="row.dateLabel" :variant="variantOf(row)" />
            </div>
          </div>
        </section>
      </div>
    </div>

    <div class="mt-10 flex items-center justify-between gap-6 border-t border-muted/20 pt-5">
      <p class="text-sm text-muted">{{ rangeFrom }}–{{ rangeTo }} из {{ filtered.length }} {{ pluralRu(filtered.length, 'альбома', 'альбомов', 'альбомов') }}</p>
      <BasePagination :page="safePage" :total-pages="totalPages" @change="lib.setPage" />
    </div>
  </div>
</template>