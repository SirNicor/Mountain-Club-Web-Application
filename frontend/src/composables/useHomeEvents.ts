import { ref } from 'vue'
import { eventsApi } from '@/api/events'
import { useReferencesStore } from '@/stores/references'
import type { EventDto } from '@/api/types'

export function useHomeEvents(pageSize = 3) {
  const refs = useReferencesStore()
  const upcoming = ref<EventDto[] | null>(null)
  const past = ref<EventDto[] | null>(null)
  const upcomingFailed = ref(false)
  const pastFailed = ref(false)

  async function loadUpcoming() {
    upcomingFailed.value = false
    upcoming.value = null
    try {
      const { data } = await eventsApi.upcoming(1, pageSize)
      upcoming.value = data.items
    } catch {
      upcomingFailed.value = true
    }
  }

  async function loadPast() {
    pastFailed.value = false
    past.value = null
    try {
      const { data } = await eventsApi.past(1, pageSize)
      past.value = data.items
    } catch {
      pastFailed.value = true
    }
  }

  async function load() {
    await refs.loadAll()
    await Promise.all([loadUpcoming(), loadPast()])
  }

  return { upcoming, past, upcomingFailed, pastFailed, load, loadUpcoming, loadPast }
}