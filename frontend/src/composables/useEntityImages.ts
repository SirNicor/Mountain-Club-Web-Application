import { ref, watch, type Ref } from 'vue'
import { entityImagesApi } from '@/api/entityImages'
import { errorMessage, errorStatus } from '@/api/client'
import { resolveMediaUrl } from '@/utils/media'
import type { ArticleImageDto, EventImageDto } from '@/api/types'

export type EntityKind = 'article' | 'event'
export type EntityImage = ArticleImageDto | EventImageDto

export function useEntityImages(kind: EntityKind, entityId: Ref<number | null>) {
  const cover = ref<EntityImage | null>(null)
  const loading = ref(false)
  const failed = ref(false)
  const busy = ref(false)
  const error = ref('')

  async function load() {
    if (entityId.value === null) { cover.value = null; return }
    loading.value = true
    failed.value = false
    try {
      const { data } = kind === 'article'
        ? await entityImagesApi.getArticleCover(entityId.value)
        : await entityImagesApi.getEventCover(entityId.value)
      cover.value = data
    } catch (e) {
      if (errorStatus(e) === 404) cover.value = null
      else failed.value = true
    } finally {
      loading.value = false
    }
  }

  async function upload(file: File, description: string) {
    if (entityId.value === null) return
    busy.value = true
    error.value = ''
    try {
      if (kind === 'article') await entityImagesApi.uploadArticleCover(entityId.value, file, description)
      else await entityImagesApi.uploadEventCover(entityId.value, file, description)
      await load()
    } catch (e) {
      error.value = errorMessage(e)
    } finally {
      busy.value = false
    }
  }

  async function remove() {
    if (entityId.value === null) return
    busy.value = true
    error.value = ''
    try {
      if (kind === 'article') await entityImagesApi.deleteArticleCover(entityId.value)
      else await entityImagesApi.deleteEventCover(entityId.value)
      cover.value = null
    } catch (e) {
      error.value = errorMessage(e)
    } finally {
      busy.value = false
    }
  }

  const urlOf = (p: string | null | undefined) => resolveMediaUrl(p)

  watch(entityId, load, { immediate: true })

  return { cover, loading, failed, busy, error, load, upload, remove, urlOf }
}