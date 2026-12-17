import { ref } from 'vue'
import { eventsApi } from '@/api/events'
import { useReferencesStore } from '@/stores/references'
import type { EventDto } from '@/api/types'

export function useHomeEvents(pageSize = 6) {
  const refs = useReferencesStore()
  const events = ref<EventDto[] | null>(null)
  const failed = ref(false)

  async function load() {
    failed.value = false
    events.value = null
    try {
      await refs.loadAll()
      const { data } = await eventsApi.upcoming(1, pageSize)
      events.value = data.items
    } catch {
      failed.value = true
    }
  }

  return { events, failed, load }
}