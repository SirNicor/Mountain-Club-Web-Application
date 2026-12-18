<script setup lang="ts">
import { computed, onMounted, ref } from 'vue'
import { RouterLink } from 'vue-router'
import { useEventsCalendar, type CalendarTab } from '@/composables/useEventsCalendar'
import { useReveal } from '@/composables/useReveal'
import { EventSortField, SortDirection } from '@/api/types'
import EventCard from '@/components/events/EventCard.vue'
import BaseTabs from '@/components/ui/BaseTabs.vue'
import BaseSelect from '@/components/ui/BaseSelect.vue'
import BaseInput from '@/components/ui/BaseInput.vue'
import BaseButton from '@/components/ui/BaseButton.vue'
import BasePagination from '@/components/ui/BasePagination.vue'
import FilterBar from '@/components/ui/FilterBar.vue'
import SortSelect from '@/components/ui/SortSelect.vue'
import SkeletonBlock from '@/components/ui/SkeletonBlock.vue'
import ErrorState from '@/components/ui/ErrorState.vue'
import EmptyState from '@/components/ui/EmptyState.vue'

const cal = useEventsCalendar()
const { refs, query, items, totalCount, totalPages, failed, counts, coverOf } = cal
const root = ref<HTMLElement | null>(null)
useReveal(root)
onMounted(() => { refs.loadAll(); cal.load(); cal.loadCounts() })

const tabs = computed(() => [
  { key: 'upcoming', label: `Предстоящие · ${counts.value.upcoming ?? '…'}` },
  { key: 'past', label: `Прошедшие · ${counts.value.past ?? '…'}` }
])
const typeOptions = computed(() => [
  { value: '', label: 'Все типы события' },
  ...refs.eventTypes.map((t) => ({ value: String(t.id), label: t.name }))
])
const difficultyOptions = computed(() => [
  { value: '', label: 'Любая подготовка' },
  ...refs.difficultyLevels.map((d) => ({ value: String(d.id), label: d.name }))
])
const sortOptions = [
  { value: String(EventSortField.EventDate), label: 'Дата выезда' },
  { value: String(EventSortField.Title), label: 'Название' },
  { value: String(EventSortField.Price), label: 'Цена' },
  { value: String(EventSortField.DifficultyLevel), label: 'Сложность' },
  { value: String(EventSortField.CreatedAt), label: 'Дата создания' }
]
const onTab = (key: string) => cal.setTab(key as CalendarTab)
const onType = (v: string) => cal.setFilters({ eventTypeId: v ? Number(v) : null })
const onDifficulty = (v: string) => cal.setFilters({ difficultyLevelId: v ? Number(v) : null })
const onFrom = (v: string) => cal.setFilters({ dateFrom: v })
const onTo = (v: string) => cal.setFilters({ dateTo: v })
const onSortField = (v: string) => cal.setSort(Number(v) as EventSortField, query.value.direction)
const onSortDirection = (v: SortDirection) => cal.setSort(query.value.sortBy, v)
</script>
<template>
  <div ref="root" class="mx-auto max-w-6xl px-6 py-10">
    <nav aria-label="Хлебные крошки" class="text-sm text-muted">
      <RouterLink to="/" class="hover:text-pine">Главная</RouterLink>
      <span aria-hidden="true"> / </span>
      <span class="text-text">Есть планы на выходные?</span>
    </nav>
    <h1 class="reveal mt-6" data-reveal>Есть планы на выходные?</h1>
    <p class="reveal mt-4 text-muted" data-reveal style="--d:100ms">Походы, тренировки и соревнования. Выбирай свой маршрут и свою команду.</p>

    <div class="reveal mt-10" data-reveal style="--d:160ms">
      <BaseTabs :model-value="query.tab" :items="tabs" @update:model-value="onTab" />
    </div>

    <div class="reveal mt-8" data-reveal style="--d:220ms">
      <FilterBar @reset="cal.reset">
        <div class="grid flex-1 grid-cols-4 gap-4">
          <BaseSelect id="f-type" label="Тип события" :model-value="String(query.eventTypeId ?? '')"
            :options="typeOptions" @update:model-value="onType" />
          <BaseSelect id="f-diff" label="Сложность" :model-value="String(query.difficultyLevelId ?? '')"
            :options="difficultyOptions" @update:model-value="onDifficulty" />
          <div class="grid grid-cols-2 gap-2">
            <BaseInput id="f-from" label="Дата с" type="date" :model-value="query.dateFrom" @update:model-value="onFrom" />
            <BaseInput id="f-to" label="Дата по" type="date" :model-value="query.dateTo" @update:model-value="onTo" />
          </div>
          <BaseInput id="f-q" label="Поиск" placeholder="Название события" :model-value="query.search" @update:model-value="cal.setSearch" />
        </div>
        <BaseButton class="ml-4" @click="cal.load">Показать <span aria-hidden="true">↗</span></BaseButton>
      </FilterBar>
    </div>

    <div class="mt-8 flex items-center justify-between gap-6">
      <p v-if="items" class="text-sm text-muted">Найдено {{ totalCount }} · {{ items.length }} на странице</p>
      <SkeletonBlock v-else h="h-4" class="w-56" />
      <SortSelect id="events-sort" :field="String(query.sortBy)" :direction="query.direction"
        :options="sortOptions" @update:field="onSortField" @update:direction="onSortDirection" />
    </div>

    <div class="mt-6">
      <div v-if="failed"><ErrorState message="Не удалось загрузить события" @retry="cal.load" /></div>
      <div v-else-if="!items" class="grid grid-cols-3 gap-6">
        <SkeletonBlock v-for="i in 6" :key="i" h="h-80" />
      </div>
      <EmptyState v-else-if="items.length === 0"
        :title="query.tab === 'upcoming' ? 'Предстоящих событий не найдено' : 'Прошедших событий не найдено'"
        :text="query.tab === 'upcoming' ? 'Сбросьте фильтры или загляните в архив — календарь пополняется каждый сезон.' : 'Попробуйте расширить период дат или сбросить фильтры.'">
        <BaseButton variant="ghost" class="mt-4" @click="cal.reset">Сбросить фильтры</BaseButton>
      </EmptyState>
      <div v-else class="grid grid-cols-3 gap-6">
        <div v-for="(e, i) in items" :key="e.id" class="reveal" data-reveal :style="{ '--d': `${(i % 3) * 90}ms` }">
          <EventCard :event="e" :past="query.tab === 'past'" :cover="coverOf(e)" />
        </div>
      </div>
    </div>

    <div class="mt-10 flex items-center justify-between gap-6 border-t border-muted/20 pt-6">
      <p class="text-sm text-muted">{{ cal.rangeFrom.value }}–{{ cal.rangeTo.value }} из {{ totalCount }} событий</p>
      <BasePagination :page="query.page" :total-pages="totalPages" @change="cal.setPage" />
    </div>

    <section class="reveal mt-10 flex items-center justify-between gap-6 rounded-card bg-sand px-6 py-5" data-reveal>
      <div class="flex items-baseline gap-6">
        <span class="text-xs uppercase tracking-[0.18em] text-muted">Прошедшие</span>
        <p class="text-sm text-muted">В архиве — завершённые маршруты, отчёты и фотоальбомы. Запись на прошедшие события закрыта.</p>
      </div>
      <BaseButton variant="ghost" class="shrink-0" @click="cal.setTab('past')">Открыть архив <span aria-hidden="true">↗</span></BaseButton>
    </section>
  </div>
</template>