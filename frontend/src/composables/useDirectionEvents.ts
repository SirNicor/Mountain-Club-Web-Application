import { computed, ref } from 'vue'
import { eventsApi } from '@/api/events'
import { EVENT_DIRECTION_CODES } from '@/api/mocks/directionAttribution'
import type { EventDto } from '@/api/types'

export function useDirectionEvents() {
  const pool = ref<EventDto[] | null>(null)
  const failed = ref(false)

  async function load() {
    failed.value = false
    pool.value = null
    try {
      const { data } = await eventsApi.upcoming(1, 50)
      pool.value = data.items
    } catch {
      failed.value = true
    }
  }

  const directionOf = (e: EventDto) => {
    const title = e.title.toLowerCase()
    return EVENT_DIRECTION_CODES.find((a) => title.includes(a.match.toLowerCase()))?.categoryCode ?? null
  }

  const listFor = computed(() => (categoryCode: string, limit = 3) =>
    (pool.value ?? [])
      .filter((e) => directionOf(e) === categoryCode)
      .sort((a, b) => new Date(a.eventDate).getTime() - new Date(b.eventDate).getTime())
      .slice(0, limit))

  const firstFor = computed(() => (categoryCode: string) => listFor.value(categoryCode, 1)[0] ?? null)

  return { pool, failed, load, listFor, firstFor }
}