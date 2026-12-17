import { computed, ref, watch, type Ref } from 'vue'
import { albumsApi } from '@/api/albums'
import { eventsApi } from '@/api/events'
import { useReferencesStore } from '@/stores/references'
import { errorStatus } from '@/api/client'
import { formatDate } from '@/utils/format'
import type { EventDto, PhotoAlbumDto, PhotoDto } from '@/api/types'

export const PHOTOS_PAGE_SIZE = 6

export function useAlbumPage(id: Ref<number>) {
  const refs = useReferencesStore()
  const album = ref<PhotoAlbumDto | null>(null)
  const state = ref<'loading' | 'ready' | 'empty' | 'error'>('loading')
  const event = ref<EventDto | null>(null)
  const photos = ref<PhotoDto[] | null>(null)
  const photosPage = ref(1)
  const photosTotal = ref(0)
  const photosPages = ref(0)
  const photosFailed = ref(false)
  const nextEvent = ref<EventDto | null>(null)

  async function loadPhotos(pageNum: number) {
    if (!album.value) return
    photosFailed.value = false
    photos.value = null
    try {
      const { data } = await albumsApi.photos(album.value.id, pageNum, PHOTOS_PAGE_SIZE)
      photos.value = [...data.items].sort((a, b) => a.sortOrder - b.sortOrder)
      photosPage.value = data.page
      photosTotal.value = data.totalCount
      photosPages.value = data.totalPages
    } catch {
      photosFailed.value = true
    }
  }

  async function load() {
    state.value = 'loading'
    album.value = null
    event.value = null
    nextEvent.value = null
    try {
      const { data } = await albumsApi.byId(id.value)
      album.value = data
      state.value = 'ready'
      if (data.eventId) {
        try {
          const e = await eventsApi.byId(data.eventId)
          event.value = e
        } catch {
          event.value = null
        }
      }
      await loadPhotos(1)
      const up = await eventsApi.upcoming(1, 1).catch(() => null)
      nextEvent.value = up?.data.items[0] ?? null
    } catch (e) {
      state.value = errorStatus(e) === 404 ? 'empty' : 'error'
    }
  }

  const typeName = computed(() => (event.value ? refs.eventTypeName(event.value.eventTypeId) : ''))
  const dateLabel = computed(() => {
    const e = event.value
    if (e && e.endDate.slice(0, 10) !== e.eventDate.slice(0, 10)) return `${formatDate(e.eventDate)} – ${formatDate(e.endDate)}`
    if (e) return formatDate(e.eventDate)
    return album.value ? formatDate(album.value.uploadDate) : ''
  })

  watch(id, load)

  return { refs, album, state, event, photos, photosPage, photosTotal, photosPages, photosFailed, nextEvent, typeName, dateLabel, load, loadPhotos }
}