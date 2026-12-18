import { onBeforeUnmount, ref } from 'vue'
import { adminAlbumsApi } from '@/api/adminAlbums'
import { errorMessage } from '@/api/client'
import { ALLOWED_PHOTO_TYPES, MAX_PHOTO_BYTES, MAX_PHOTO_SIZE_MB } from '@/constants/media'
import { useUiStore } from '@/stores/ui'

export interface QueuedPhoto { key: string; file: File; url: string }

export function usePhotoUpload(onUploaded: () => Promise<void>) {
  const ui = useUiStore()
  const queue = ref<QueuedPhoto[]>([])
  const rejected = ref<string[]>([])
  const busy = ref(false)
  const serverError = ref<string | null>(null)
  let seq = 0

  function addFiles(files: FileList | File[] | null | undefined) {
    if (!files) return
    serverError.value = null
    const errs: string[] = []
    for (const f of Array.from(files)) {
      if (!ALLOWED_PHOTO_TYPES.includes(f.type)) {
        errs.push(`«${f.name}»: недопустимый формат (${f.type || 'не определён'}). Разрешены только JPG и PNG.`)
        continue
      }
      if (f.size === 0) { errs.push(`«${f.name}»: пустой файл.`); continue }
      if (f.size > MAX_PHOTO_BYTES) {
        errs.push(`«${f.name}»: ${(f.size / 1048576).toFixed(1)} МБ превышает лимит ${MAX_PHOTO_SIZE_MB} МБ на файл.`)
        continue
      }
      queue.value.push({ key: `q${++seq}`, file: f, url: URL.createObjectURL(f) })
    }
    rejected.value = errs
  }
  function remove(key: string) {
    const i = queue.value.findIndex((q) => q.key === key)
    if (i >= 0) { URL.revokeObjectURL(queue.value[i].url); queue.value.splice(i, 1) }
  }
  function clear() {
    for (const q of queue.value) URL.revokeObjectURL(q.url)
    queue.value = []
    rejected.value = []
  }
  async function submit(albumId: number) {
    if (!queue.value.length || busy.value) return
    busy.value = true
    serverError.value = null
    const count = queue.value.length
    try {
      await adminAlbumsApi.upload(albumId, queue.value.map((q) => q.file))
      ui.toast(`Загружено фотографий: ${count}`, 'info')
      clear()
      await onUploaded()
    } catch (e) {
      serverError.value = errorMessage(e)
      await onUploaded()
    } finally { busy.value = false }
  }
  onBeforeUnmount(clear)
  return { queue, rejected, busy, serverError, addFiles, remove, clear, submit }
}