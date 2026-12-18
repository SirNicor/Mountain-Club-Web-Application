import { ref } from 'vue'
import { albumsApi } from '@/api/albums'
import { resolveMediaUrl } from '@/utils/media'
import type { PhotoAlbumDto } from '@/api/types'

export interface HomeMediaItem {
  id: number
  title: string
  coverUrl: string | null
}

export function useHomeMedia() {
  const items = ref<HomeMediaItem[]>([])
  const loading = ref(false)
  const failed = ref(false)

  async function load() {
    loading.value = true
    failed.value = false
    try {
      const { data } = await albumsApi.list(1, 2)
      const list = data.items ?? []
      const result: HomeMediaItem[] = []
      for (const album of list.slice(0, 2)) {
        let coverUrl: string | null = null
        if (album.coverPhotoUrl) {
          coverUrl = resolveMediaUrl(album.coverPhotoUrl)
        } else {
          try {
            const photos = await albumsApi.photos(album.id, 1, 1)
            const first = photos.data?.items?.[0]
            if (first) {
              coverUrl = resolveMediaUrl(first.thumbnailUrl || first.fileUrl)
            }
          } catch {
            // ignore
          }
        }
        result.push({
          id: album.id,
          title: album.title,
          coverUrl
        })
      }
      items.value = result
    } catch {
      failed.value = true
    } finally {
      loading.value = false
    }
  }

  return { items, loading, failed, load }
}