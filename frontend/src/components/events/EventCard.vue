<script setup lang="ts">
import { computed, onMounted, ref, watch } from 'vue'
import { RouterLink } from 'vue-router'
import type { EventDto } from '@/api/types'
import { useReferencesStore } from '@/stores/references'
import { difficultyColor } from '@/constants/ui'
import { formatDate, formatMoney } from '@/utils/format'
import { entityImagesApi } from '@/api/entityImages'
import { resolveMediaUrl } from '@/utils/media'
import BaseBadge from '@/components/ui/BaseBadge.vue'
import SceneArt from '@/components/art/SceneArt.vue'

const props = withDefaults(defineProps<{ event: EventDto; past?: boolean; cover?: string | null }>(), { past: false, cover: null })
const refs = useReferencesStore()
const difficulty = computed(() => refs.difficulty(props.event.difficultyLevelId))
const badgeColor = computed(() => difficultyColor(difficulty.value?.colorCode, difficulty.value?.code))
const typeName = computed(() => refs.eventTypeName(props.event.eventTypeId))
const locationName = computed(() => refs.locationName(props.event.locationId))
const statusName = computed(() => refs.eventStatusName(props.event.statusId))
const freeSlots = computed(() => Math.max(0, props.event.maxParticipants - props.event.currentParticipants))
const fill = computed(() => props.event.maxParticipants > 0
  ? Math.min(100, Math.round((props.event.currentParticipants / props.event.maxParticipants) * 100))
  : 0)
const priceLabel = computed(() => props.event.price === 0 ? 'Бесплатно' : formatMoney(props.event.price))
const SCENES: Record<string, string> = {
  Hike: 'forest', Climb: 'ridge', Training: 'cliff', Competition: 'map', Lecture: 'backpack'
}
const scene = computed(() => {
  const code = refs.eventTypes.find((t) => t.id === props.event.eventTypeId)?.code ?? ''
  return SCENES[code] ?? 'karelia'
})

const entityCover = ref<string | null>(null)
onMounted(async () => {
  try {
    const { data } = await entityImagesApi.getEventCover(props.event.id)
    entityCover.value = resolveMediaUrl(data.fileUrl) ?? data.fileUrl
  } catch {
    entityCover.value = null
  }
})
const coverSrc = computed(() => {
  if (entityCover.value) return entityCover.value
  if (props.cover) return resolveMediaUrl(props.cover) ?? props.cover
  return null
})
const imgFailed = ref(false)
watch(coverSrc, () => { imgFailed.value = false })
</script>
<template>
  <RouterLink :to="`/events/${event.id}`"
    class="group relative flex flex-col overflow-hidden rounded-card border border-black/5 bg-surface shadow-sm transition-all duration-300 hover:-translate-y-1 hover:shadow-[0_18px_40px_rgba(18,59,44,0.14)] focus-visible:ring-2 focus-visible:ring-pine"
    :class="past ? 'opacity-80 hover:opacity-100' : ''">
    <div class="relative h-44 overflow-hidden" :class="past ? 'saturate-[.35]' : ''">
      <SceneArt :variant="scene" :seed="event.id"
        class="absolute inset-0 h-full w-full transition-transform duration-500 group-hover:scale-105" />
      <img v-if="coverSrc && !imgFailed" :src="coverSrc" :alt="event.title" loading="lazy"
        @error="imgFailed = true"
        class="absolute inset-0 h-full w-full object-cover transition-transform duration-500 group-hover:scale-105" />
      <div v-if="past" class="absolute inset-0 bg-bg/30" />
      <BaseBadge v-if="difficulty" :color="badgeColor" :label="difficulty.name"
        class="absolute left-3 top-3 shadow-sm" />
    </div>
    <div class="flex flex-1 flex-col p-5">
      <p class="text-xs uppercase tracking-[0.08em] text-muted">{{ formatDate(event.eventDate) }} · {{ typeName }}</p>
      <h3 class="mt-2 text-[20px] font-semibold leading-snug transition-colors group-hover:text-pine">
        {{ event.title }} <span aria-hidden="true" class="text-muted transition-transform duration-300 group-hover:translate-x-0.5 group-hover:-translate-y-0.5 inline-block">↗</span>
      </h3>
      <p class="mt-2 text-sm text-muted">{{ locationName }} · {{ priceLabel }}</p>
      <div class="mt-3 flex items-center justify-between gap-2 text-sm">
        <span class="font-medium" :style="{ color: badgeColor }">{{ difficulty?.name ?? '—' }}</span>
        <span v-if="statusName" class="rounded-full border border-muted/30 px-2 py-0.5 text-xs text-muted">{{ statusName }}</span>
      </div>
      <div class="mt-auto pt-4">
        <div class="flex items-center justify-between text-xs text-muted">
          <span>{{ event.currentParticipants }} / {{ event.maxParticipants }} записаны</span>
          <span v-if="!past && event.isRegistrationOpen && freeSlots > 0" class="font-medium text-pine">{{ freeSlots }} мест свободно</span>
          <span v-else-if="past">Завершено</span>
          <span v-else class="text-accent">Мест нет</span>
        </div>
        <div class="mt-2 h-1.5 overflow-hidden rounded-full bg-black/10">
          <div class="h-full rounded-full transition-all duration-500" :class="past ? 'bg-muted' : 'bg-pine'" :style="{ width: `${fill}%` }" />
        </div>
      </div>
    </div>
  </RouterLink>
</template>