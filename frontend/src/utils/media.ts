import type { PhotoAlbumDto, PhotoDto } from '@/api/types'

const PROXY_PREFIX = '/backend-static'

export function resolveMediaUrl(url: string | null | undefined): string | null {
  if (!url) return null
  if (url.startsWith('data:') || url.startsWith('blob:')) return url
  if (!import.meta.env.DEV) return url
  let path = url
  if (/^https?:\/\//i.test(url)) {
    try {
      const u = new URL(url)
      if (u.host === window.location.host) return url
      path = u.pathname + u.search
    } catch {
      return url
    }
  }
  if (!path.startsWith('/')) path = '/' + path
  if (path.startsWith(PROXY_PREFIX + '/')) return path
  return PROXY_PREFIX + path
}

export function mapPhoto(p: PhotoDto): PhotoDto {
  return {
    ...p,
    fileUrl: resolveMediaUrl(p.fileUrl) ?? p.fileUrl,
    thumbnailUrl: resolveMediaUrl(p.thumbnailUrl) ?? undefined
  }
}

export function mapAlbum(a: PhotoAlbumDto): PhotoAlbumDto {
  return { ...a, coverPhotoUrl: resolveMediaUrl(a.coverPhotoUrl) ?? undefined }
}