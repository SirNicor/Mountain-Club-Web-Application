<script setup lang="ts">
import { onMounted } from 'vue'
import { RouterLink } from 'vue-router'
import { useReferencesStore } from '@/stores/references'
import { useHomeEvents } from '@/composables/useHomeEvents'
import { difficultyColor } from '@/constants/ui'
import { formatDateTime, formatMoney } from '@/utils/format'
import PageHeader from '@/components/ui/PageHeader.vue'
import BaseCard from '@/components/ui/BaseCard.vue'
import BaseBadge from '@/components/ui/BaseBadge.vue'
import SkeletonBlock from '@/components/ui/SkeletonBlock.vue'
import ErrorState from '@/components/ui/ErrorState.vue'
import EmptyState from '@/components/ui/EmptyState.vue'

const refs = useReferencesStore()
const { events, failed, load } = useHomeEvents(6)
const sections = [
  { title: 'О клубе', to: '/about', items: ['История и команда', 'Членство', 'Четыре направления'] },
  { title: 'События', to: '/events', items: ['Походы и соревнования', 'Предстоящие / прошедшие', 'Маршрут и участие'] },
  { title: 'Медиа', to: '/media', items: ['Фотоальбомы и отчёты', 'Фотографии с маршрутов', 'Связь с событием'] },
  { title: 'Снаряжение и теория', to: '/glossary', items: ['Статьи и словарь', 'Поиск по виду спорта', 'Авторы и материалы'] },
  { title: 'Личный кабинет', to: '/profile', items: ['Вход / регистрация', 'История участия', 'Уведомления'] }
]
onMounted(load)
</script>
<template>
  <div class="mx-auto max-w-6xl px-6 py-12">
    <PageHeader title="Один клуб. Несколько способов быть на природе." />
    <div class="mt-12 grid grid-cols-5 gap-6">
      <div v-for="s in sections" :key="s.to" class="border-t border-muted/30 pt-5">
        <RouterLink :to="s.to" class="text-[20px] font-semibold leading-snug hover:text-pine">{{ s.title }}</RouterLink>
        <ul class="mt-4 flex flex-col gap-2 text-[15px] text-muted">
          <li v-for="it in s.items" :key="it">{{ it }}</li>
        </ul>
      </div>
    </div>
    <h2 class="mt-16 mb-6">Ближайшие события клуба</h2>
    <div v-if="failed"><ErrorState message="Не удалось загрузить события" @retry="load" /></div>
    <div v-else-if="!events" class="grid grid-cols-3 gap-6">
      <SkeletonBlock v-for="i in 6" :key="i" h="h-40" />
    </div>
    <EmptyState v-else-if="events.length === 0" title="Пока нет опубликованных событий" />
    <div v-else class="grid grid-cols-3 gap-6">
      <BaseCard v-for="e in events" :key="e.id">
        <div class="flex items-start justify-between gap-2">
          <h3 class="text-[20px] font-semibold leading-snug">{{ e.title }}</h3>
          <BaseBadge :color="difficultyColor(refs.difficulty(e.difficultyLevelId)?.colorCode, refs.difficulty(e.difficultyLevelId)?.code)"
            :label="refs.difficulty(e.difficultyLevelId)?.name ?? '—'" />
        </div>
        <p class="mt-2 text-sm text-muted">{{ formatDateTime(e.eventDate) }} · {{ refs.locationName(e.locationId) }}</p>
        <p class="mt-1 text-sm text-muted">{{ refs.eventTypeName(e.eventTypeId) }} · {{ e.price === 0 ? 'Бесплатно' : formatMoney(e.price) }}</p>
        <p class="mt-3 text-sm">{{ e.currentParticipants }} / {{ e.maxParticipants }} записаны</p>
        <p v-if="e.isCancelled" class="mt-1 text-sm text-[#C62828]">Отменено</p>
        <RouterLink :to="`/events/${e.id}`" class="mt-4 inline-block text-sm text-secondary underline-offset-4 hover:underline">Подробнее</RouterLink>
      </BaseCard>
    </div>
  </div>
</template>