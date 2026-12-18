import { ref } from 'vue'
import { eventsApi } from '@/api/events'
import type { EventDto } from '@/api/types'

export function useHomeFeed() {
  const upcoming = ref<EventDto[]>([])
  const past = ref<EventDto[]>([])
  const loading = ref(false)
  const failed = ref(false)

  async function load() {
    loading.value = true
    failed.value = false
    try {
      const [u, p] = await Promise.all([eventsApi.upcoming(1, 3), eventsApi.past(1, 3)])
      upcoming.value = u.data?.items ?? []
      past.value = p.data?.items ?? []
    } catch {
      failed.value = true
    } finally {
      loading.value = false
    }
  }

  return { upcoming, past, loading, failed, load }
}