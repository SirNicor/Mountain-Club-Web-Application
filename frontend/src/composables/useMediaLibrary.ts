import { computed, ref } from 'vue'
import { adminAlbumsApi } from '@/api/adminAlbums'
import { errorMessage } from '@/api/client'
import { useUiStore } from '@/stores/ui'
import type { AlbumSortField, PhotoAlbumDto, PhotoDto, SortDirection } from '@/api/types'

export interface FlatPhoto { photo: PhotoDto; albumTitle: string }

export function useMediaLibrary() {
  const ui = useUiStore()
  const albums = ref<PhotoAlbumDto[] | null>(null)
  const loading = ref(false)
  const failed = ref(false)
  const page = ref(1)
  const pageSize = ref(8)
  const total = ref(0)
  const totalPages = ref(0)
  const search = ref('')
  const eventTypeId = ref('0')
  const sortBy = ref<AlbumSortField>(0)
  const direction = ref<SortDirection>(1)
  const busyId = ref<number | null>(null)
  const flat = ref<FlatPhoto[] | null>(null)
  const flatLoading = ref(false)

  async function load() {
    loading.value = true; failed.value = false; albums.value = null
    try {
      const { data } = await adminAlbumsApi.list({
        page: page.value, pageSize: pageSize.value,
        search: search.value.trim() || undefined,
        eventTypeId: Number(eventTypeId.value) > 0 ? Number(eventTypeId.value) : undefined,
        sortBy: sortBy.value, direction: direction.value
      })
      albums.value = data.items; total.value = data.totalCount; totalPages.value = data.totalPages
    } catch { failed.value = true } finally { loading.value = false }
  }
  async function loadFlat() {
    flatLoading.value = true; flat.value = null
    try {
      if (!albums.value) await load()
      const source = (albums.value ?? []).slice(0, 12)
      const chunks = await Promise.all(source.map(async (a) => {
        const { data } = await adminAlbumsApi.photos(a.id, { page: 1, pageSize: 8 })
        return data.items.map((photo) => ({ photo, albumTitle: a.title }))
      }))
      flat.value = chunks.flat()
    } catch { flat.value = [] } finally { flatLoading.value = false }
  }
  const unassigned = computed(() => (albums.value ?? []).filter((a) => !a.eventId))
  const rangeLabel = computed(() => {
    if (!albums.value) return ''
    const from = (page.value - 1) * pageSize.value + 1
    return `${from}–${from + albums.value.length - 1} из ${total.value} альбомов`
  })
  async function togglePublish(a: PhotoAlbumDto) {
    busyId.value = a.id
    try {
      if (a.isPublished) await adminAlbumsApi.unpublish(a.id); else await adminAlbumsApi.publish(a.id)
      ui.toast(a.isPublished ? 'Альбом снят с публикации' : 'Альбом опубликован', 'info')
      await load()
    } catch (e) { ui.toast(errorMessage(e), 'error') } finally { busyId.value = null }
  }
  async function remove(a: PhotoAlbumDto) {
    if (!window.confirm(`Удалить альбом «${a.title}» со всеми фотографиями?`)) return
    busyId.value = a.id
    try { await adminAlbumsApi.remove(a.id); ui.toast('Альбом удалён', 'info'); await load() }
    catch (e) { ui.toast(errorMessage(e), 'error') } finally { busyId.value = null }
  }
  return { albums, loading, failed, page, pageSize, total, totalPages, search, eventTypeId, sortBy, direction, busyId, flat, flatLoading, unassigned, rangeLabel, load, loadFlat, togglePublish, remove }
}