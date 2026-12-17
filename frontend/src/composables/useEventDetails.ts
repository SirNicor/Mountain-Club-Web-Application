import { computed, ref, watch, type Ref } from 'vue'
import { eventsApi } from '@/api/events'
import { albumsApi } from '@/api/albums'
import { errorStatus } from '@/api/client'
import { useReferencesStore } from '@/stores/references'
import { INSTRUCTOR_SEED } from '@/api/mocks/instructors'
import type { EventDto, PhotoAlbumDto } from '@/api/types'

export function useEventDetails(id: Ref<number>) {
  const refs = useReferencesStore()
  const event = ref<EventDto | null>(null)
  const failed = ref(false)
  const notFound = ref(false)
  const albums = ref<PhotoAlbumDto[] | null>(null)
  const albumsFailed = ref(false)

  async function loadAlbums() {
    albumsFailed.value = false
    albums.value = null
    try {
      const { data } = await albumsApi.byEvent(id.value)
      albums.value = data
    } catch {
      albumsFailed.value = true
    }
  }

  async function load() {
    failed.value = false
    notFound.value = false
    event.value = null
    try {
      const { data } = await eventsApi.byId(id.value)
      event.value = data
      void loadAlbums()
    } catch (e) {
      if (errorStatus(e) === 404) notFound.value = true
      else failed.value = true
    }
  }

  const instructor = computed(() =>
    INSTRUCTOR_SEED.find((i) => i.id === event.value?.instructorId) ?? null)

  watch(id, load)

  return { refs, event, failed, notFound, albums, albumsFailed, load, loadAlbums, instructor }
}