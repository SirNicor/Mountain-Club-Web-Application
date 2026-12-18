import axios, { type AxiosResponse } from 'axios'
import client from './client'
import { ROUTES } from './routes'
import { mapAlbum, mapPhoto } from '@/utils/media'
import type { AlbumFilter, CreateAlbumRequest, PagedResult, PhotoAlbumDto, PhotoDto, ReorderPhotosRequest, SetCoverRequest, UpdateAlbumRequest } from './types'

let uploadField: string | null = null

function postOne(albumId: number, file: File, field: string) {
  const fd = new FormData()
  fd.append(field, file, file.name)
  return client.post<PhotoDto>(ROUTES.adminAlbums.upload(albumId), fd, { headers: { 'Content-Type': 'multipart/form-data' } })
}
function mapPage<T>(r: AxiosResponse<PagedResult<T>>, f: (x: T) => T): AxiosResponse<PagedResult<T>> {
  return { ...r, data: { ...r.data, items: r.data.items.map(f) } }
}

export const adminAlbumsApi = {
  list: async (f?: AlbumFilter) =>
    mapPage(await client.get<PagedResult<PhotoAlbumDto>>(ROUTES.adminAlbums.list, { params: f }), mapAlbum),
  byId: async (id: number) => {
    const r = await client.get<PhotoAlbumDto>(ROUTES.adminAlbums.byId(id))
    return { ...r, data: mapAlbum(r.data) }
  },
  create: (r: CreateAlbumRequest) => client.post<PhotoAlbumDto>(ROUTES.adminAlbums.create, r),
  update: (id: number, r: UpdateAlbumRequest) => client.put(ROUTES.adminAlbums.update(id), r),
  publish: (id: number) => client.patch(ROUTES.adminAlbums.publish(id)),
  unpublish: (id: number) => client.patch(ROUTES.adminAlbums.unpublish(id)),
  remove: (id: number) => client.delete(ROUTES.adminAlbums.remove(id)),
  setCover: (id: number, r: SetCoverRequest) => client.patch(ROUTES.adminAlbums.cover(id), r),
  photos: async (id: number, p?: { page?: number; pageSize?: number }) =>
    mapPage(await client.get<PagedResult<PhotoDto>>(ROUTES.adminAlbums.photos(id), { params: p }), mapPhoto),
  upload: async (id: number, files: File[]): Promise<PhotoDto[]> => {
    const created: PhotoDto[] = []
    for (const f of files) {
      const primary = uploadField ?? 'file'
      try {
        const r = await postOne(id, f, primary)
        uploadField = primary
        created.push(mapPhoto(r.data))
      } catch (e) {
        if (uploadField === null && axios.isAxiosError(e) && e.response?.status === 400) {
          const alt = primary === 'file' ? 'files' : 'file'
          const r = await postOne(id, f, alt)
          uploadField = alt
          created.push(mapPhoto(r.data))
        } else {
          throw e
        }
      }
    }
    return created
  },
  reorder: (id: number, r: ReorderPhotosRequest) => client.patch(ROUTES.adminAlbums.reorder(id), r),
  removePhoto: (id: number) => client.delete(ROUTES.adminPhotos.remove(id))
}