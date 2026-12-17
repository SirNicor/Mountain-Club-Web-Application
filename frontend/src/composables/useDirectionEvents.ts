import { computed, ref } from 'vue'
import { eventsApi } from '@/api/events'
import { EVENT_DIRECTION_NAMES } from '@/api/mocks/directionAttribution'
import type { EventDto } from '@/api/types'

export function useDirectionEvents() {
  const pool = ref<EventDto[] | null>(null)
  const failed = ref(false)

  async function load() {
    failed.value = false
    pool.value = null
    try {
      const [up, past] = await Promise.all([eventsApi.upcoming(1, 50), eventsApi.past(1, 50)])
      pool.value = [...up.data.items, ...past.data.items]
    } catch {
      failed.value = true
    }
  }

  const directionOf = (e: EventDto) =>
    EVENT_DIRECTION_NAMES.find((a) => e.title.includes(a.match))?.categoryName ?? null

  const listFor = computed(() => (categoryName: string, limit = 3) =>
    (pool.value ?? [])
      .filter((e) => directionOf(e) === categoryName)
      .sort((a, b) => new Date(a.eventDate).getTime() - new Date(b.eventDate).getTime())
      .slice(0, limit))

  const firstFor = computed(() => (categoryName: string) => listFor.value(categoryName, 1)[0] ?? null)

  return { pool, failed, load, listFor, firstFor }
}