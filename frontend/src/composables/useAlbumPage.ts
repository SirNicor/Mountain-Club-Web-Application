import { computed, ref } from 'vue'
import { albumsApi } from '@/api/albums'
import { eventsApi } from '@/api/events'
import type { EventDto, PhotoAlbumDto, PhotoDto } from '@/api/types'

export const ALBUM_PAGE_SIZE = 6

export function useAlbumPage(getId: () => number) {
  const album = ref<PhotoAlbumDto | null>(null)
  const photos = ref<PhotoDto[]>([])
  const loading = ref(false)
  const failed = ref(false)
  const notFound = ref(false)
  const page = ref(1)
  const lightIndex = ref<number | null>(null)
  const nextEvent = ref<EventDto | null>(null)

  const list = computed(() => (Array.isArray(photos.value) ? photos.value : []))
  const totalPages = computed(() => Math.max(1, Math.ceil(list.value.length / ALBUM_PAGE_SIZE)))
  const visible = computed(() => {
    const start = (page.value - 1) * ALBUM_PAGE_SIZE
    return list.value.slice(start, start + ALBUM_PAGE_SIZE)
  })
  const current = computed(() => (lightIndex.value === null ? null : list.value[lightIndex.value] ?? null))

  async function load() {
    loading.value = true
    failed.value = false
    notFound.value = false
    photos.value = []
    page.value = 1
    lightIndex.value = null
    try {
      const id = getId()
      const [a, p, u] = await Promise.all([
        albumsApi.byId(id),
        albumsApi.photos(id, 1, 50),
        eventsApi.upcoming(1, 1).catch(() => null)
      ])
      album.value = a.data ?? null
      photos.value = Array.isArray(p.data?.items) ? p.data.items : []
      nextEvent.value = u?.data?.items?.[0] ?? null
    } catch (e) {
      const st = (e as { response?: { status?: number } })?.response?.status
      if (st === 404) notFound.value = true
      else failed.value = true
    } finally {
      loading.value = false
    }
  }

  function openLight(i: number) { lightIndex.value = i }
  function closeLight() { lightIndex.value = null }
  function step(d: number) {
    const n = list.value.length
    if (lightIndex.value === null || n === 0) return
    lightIndex.value = (lightIndex.value + d + n) % n
  }

  return { album, photos: list, loading, failed, notFound, page, totalPages, visible, lightIndex, current, nextEvent, load, openLight, closeLight, step }
}