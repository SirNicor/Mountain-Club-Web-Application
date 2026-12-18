import { computed, reactive, ref } from 'vue'
import { adminAlbumsApi } from '@/api/adminAlbums'
import { errorMessage } from '@/api/client'
import { useUiStore } from '@/stores/ui'
import type { PhotoAlbumDto, PhotoDto } from '@/api/types'

export function useAlbumEditor(albumId: number) {
  const ui = useUiStore()
  const album = ref<PhotoAlbumDto | null>(null)
  const photos = ref<PhotoDto[]>([])
  const loading = ref(false)
  const failed = ref(false)
  const saving = ref(false)
  const error = ref<string | null>(null)
  const meta = reactive({ title: '', description: '', eventId: '0', isPublic: true })
  let orderSnapshot = ''
  const takeOrder = () => { orderSnapshot = photos.value.map((p) => p.id).join(',') }
  const orderDirty = computed(() => photos.value.map((p) => p.id).join(',') !== orderSnapshot)
  const metaDirty = computed(() => {
    const a = album.value
    if (!a) return false
    return meta.title !== a.title || meta.description !== a.description ||
      meta.eventId !== String(a.eventId ?? 0) || meta.isPublic !== a.isPublic
  })

  async function load() {
    loading.value = true; failed.value = false; error.value = null
    try {
      const [a, p] = await Promise.all([adminAlbumsApi.byId(albumId), adminAlbumsApi.photos(albumId, { page: 1, pageSize: 50 })])
      album.value = a.data
      photos.value = [...p.data.items].sort((x, y) => x.sortOrder - y.sortOrder)
      meta.title = a.data.title; meta.description = a.data.description
      meta.eventId = String(a.data.eventId ?? 0); meta.isPublic = a.data.isPublic
      takeOrder()
    } catch { failed.value = true } finally { loading.value = false }
  }
  function move(from: number, to: number) {
    if (from === to || from < 0 || to < 0 || from >= photos.value.length || to >= photos.value.length) return
    const arr = [...photos.value]
    const [m] = arr.splice(from, 1)
    arr.splice(to, 0, m)
    photos.value = arr
  }
  async function saveOrder() {
    saving.value = true; error.value = null
    try {
      await adminAlbumsApi.reorder(albumId, { photoIds: photos.value.map((p) => p.id) })
      takeOrder()
      ui.toast('Порядок фотографий сохранён', 'info')
      await load()
    } catch (e) { error.value = errorMessage(e) } finally { saving.value = false }
  }
  async function setCover(photoId: number) {
    error.value = null
    try { await adminAlbumsApi.setCover(albumId, { photoId }); ui.toast('Обложка альбома обновлена', 'info'); await load() }
    catch (e) { error.value = errorMessage(e) }
  }
  async function removePhoto(photoId: number) {
    if (!window.confirm('Удалить фотографию из альбома?')) return
    error.value = null
    try { await adminAlbumsApi.removePhoto(photoId); ui.toast('Фотография удалена', 'info'); await load() }
    catch (e) { error.value = errorMessage(e) }
  }
  async function saveMeta() {
    saving.value = true; error.value = null
    try {
      await adminAlbumsApi.update(albumId, {
        title: meta.title.trim(), description: meta.description.trim(),
        eventId: Number(meta.eventId) > 0 ? Number(meta.eventId) : undefined,
        isPublic: meta.isPublic
      })
      ui.toast('Альбом сохранён', 'info')
      await load()
    } catch (e) { error.value = errorMessage(e) } finally { saving.value = false }
  }
  async function togglePublish() {
    const a = album.value
    if (!a) return
    try {
      if (a.isPublished) await adminAlbumsApi.unpublish(albumId); else await adminAlbumsApi.publish(albumId)
      ui.toast(a.isPublished ? 'Альбом снят с публикации' : 'Альбом опубликован', 'info')
      await load()
    } catch (e) { error.value = errorMessage(e) }
  }
  async function removeAlbum() {
    const a = album.value
    if (!a || !window.confirm(`Удалить альбом «${a.title}» со всеми фотографиями?`)) return false
    try { await adminAlbumsApi.remove(albumId); ui.toast('Альбом удалён', 'info'); return true }
    catch (e) { error.value = errorMessage(e); return false }
  }
  return { album, photos, loading, failed, saving, error, meta, orderDirty, metaDirty, load, move, saveOrder, setCover, removePhoto, saveMeta, togglePublish, removeAlbum }
}