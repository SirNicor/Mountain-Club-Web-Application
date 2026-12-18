import { ref } from 'vue'
import { eventsApi } from '@/api/events'
import { albumsApi } from '@/api/albums'
import { resolveMediaUrl } from '@/utils/media'
import type { EventDto } from '@/api/types'

export function useHomeFeed() {
  const upcoming = ref<EventDto[]>([])
  const past = ref<EventDto[]>([])
  const covers = ref<Record<number, string | null>>({})
  const loading = ref(false)
  const failed = ref(false)

  async function coverForEvent(e: EventDto): Promise<string | null> {
    try {
      const { data } = await albumsApi.byEvent(e.id)
      const albs = data ?? []
      if (!albs.length) return null
      const withCover = albs.find((a) => !!a.coverPhotoUrl)
      if (withCover) return resolveMediaUrl(withCover.coverPhotoUrl)
      const first = albs[0]
      try {
        const p = await albumsApi.photos(first.id, 1, 1)
        const ph = p.data?.items?.[0]
        return resolveMediaUrl(ph?.thumbnailUrl || ph?.fileUrl)
      } catch {
        return null
      }
    } catch {
      return null
    }
  }

  async function loadCovers(events: EventDto[]) {
    const entries = await Promise.all(
      events.map(async (e) => [e.id, await coverForEvent(e)] as [number, string | null])
    )
    covers.value = Object.fromEntries(entries)
  }

  async function load() {
    loading.value = true
    failed.value = false
    try {
      const [u, p] = await Promise.all([eventsApi.upcoming(1, 3), eventsApi.past(1, 3)])
      upcoming.value = u.data?.items ?? []
      past.value = p.data?.items ?? []
      void loadCovers(upcoming.value)
    } catch {
      failed.value = true
    } finally {
      loading.value = false
    }
  }

  const coverOf = (e: EventDto) => covers.value[e.id] ?? null

  return { upcoming, past, covers, loading, failed, load, coverOf }
}