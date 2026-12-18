import { computed, ref, watch, type Ref } from 'vue'
import { albumsApi } from '@/api/albums'
import { adminAlbumsApi } from '@/api/adminAlbums'
import { errorMessage } from '@/api/client'
import type { PhotoAlbumDto } from '@/api/types'

export function useEventCover(idRef: Ref<number | null>) {
  const linked = ref<PhotoAlbumDto[]>([])
  const available = ref<PhotoAlbumDto[]>([])
  const loading = ref(false)
  const busy = ref(false)
  const error = ref<string | null>(null)
  const selectedId = ref('0')
  const newTitle = ref('')

  const cover = computed(() => linked.value.find((a) => !!a.coverPhotoUrl) ?? null)

  async function load() {
    if (idRef.value === null) return
    loading.value = true
    error.value = null
    try {
      const [byEvent, all] = await Promise.all([
        albumsApi.byEvent(idRef.value),
        adminAlbumsApi.list({ page: 1, pageSize: 50 })
      ])
      linked.value = byEvent.data ?? []
      const ids = new Set(linked.value.map((a) => a.id))
      available.value = (all.data?.items ?? []).filter((a) => !ids.has(a.id))
    } catch (e) {
      error.value = errorMessage(e)
    } finally {
      loading.value = false
    }
  }

  async function link() {
    const albumId = Number(selectedId.value)
    if (idRef.value === null || albumId <= 0 || busy.value) return
    busy.value = true
    error.value = null
    try {
      const { data } = await adminAlbumsApi.byId(albumId)
      await adminAlbumsApi.update(albumId, {
        title: data.title,
        description: data.description,
        eventId: idRef.value,
        isPublic: data.isPublic
      })
      selectedId.value = '0'
      await load()
    } catch (e) {
      error.value = errorMessage(e)
    } finally {
      busy.value = false
    }
  }

  async function createAndLink() {
    const title = newTitle.value.trim()
    if (idRef.value === null || !title || busy.value) return
    busy.value = true
    error.value = null
    try {
      await adminAlbumsApi.create({ title, description: '', eventId: idRef.value, isPublic: true })
      newTitle.value = ''
      await load()
    } catch (e) {
      error.value = errorMessage(e)
    } finally {
      busy.value = false
    }
  }

  watch(idRef, () => { void load() }, { immediate: true })

  return { linked, available, loading, busy, error, selectedId, newTitle, cover, load, link, createAndLink }
}