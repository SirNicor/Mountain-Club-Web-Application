import { ref, watch, type Ref } from 'vue'
import { entityImagesApi } from '@/api/entityImages'
import { errorMessage } from '@/api/client'
import { resolveMediaUrl } from '@/utils/media'
import type { ArticleImageDto, EventImageDto } from '@/api/types'

export type EntityKind = 'article' | 'event'
export type EntityImage = ArticleImageDto | EventImageDto

export function useEntityImages(kind: EntityKind, entityId: Ref<number | null>) {
  const items = ref<EntityImage[]>([])
  const loading = ref(false)
  const failed = ref(false)
  const busy = ref(false)
  const error = ref('')

  async function load() {
    if (entityId.value === null) { items.value = []; return }
    loading.value = true
    failed.value = false
    try {
      const { data } = kind === 'article'
        ? await entityImagesApi.listArticle(entityId.value)
        : await entityImagesApi.listEvent(entityId.value)
      items.value = data
    } catch {
      failed.value = true
    } finally {
      loading.value = false
    }
  }

  async function upload(file: File, description: string) {
    if (entityId.value === null) return
    busy.value = true
    error.value = ''
    try {
      if (kind === 'article') await entityImagesApi.uploadArticle(entityId.value, file, description)
      else await entityImagesApi.uploadEvent(entityId.value, file, description)
      await load()
    } catch (e) {
      error.value = errorMessage(e)
    } finally {
      busy.value = false
    }
  }

  async function remove(id: number) {
    busy.value = true
    error.value = ''
    try {
      if (kind === 'article') await entityImagesApi.deleteArticleImage(id)
      else await entityImagesApi.deleteEventImage(id)
      await load()
    } catch (e) {
      error.value = errorMessage(e)
    } finally {
      busy.value = false
    }
  }

  async function setCover(id: number) {
    if (entityId.value === null) return
    busy.value = true
    error.value = ''
    try {
      if (kind === 'article') await entityImagesApi.setArticleCover(entityId.value, id)
      else await entityImagesApi.setEventCover(entityId.value, id)
      await load()
    } catch (e) {
      error.value = errorMessage(e)
    } finally {
      busy.value = false
    }
  }

  const urlOf = (p: string | null | undefined) => resolveMediaUrl(p)

  watch(entityId, load, { immediate: true })

  return { items, loading, failed, busy, error, load, upload, remove, setCover, urlOf }
}