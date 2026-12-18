import type { AxiosResponse } from 'axios'
import client from './client'
import { ROUTES } from './routes'
import { mapAlbum, mapPhoto } from '@/utils/media'
import type { PagedResult, PhotoAlbumDto, PhotoDto } from './types'

function mapPage<T>(r: AxiosResponse<PagedResult<T>>, f: (x: T) => T): AxiosResponse<PagedResult<T>> {
  return { ...r, data: { ...r.data, items: r.data.items.map(f) } }
}

export const albumsApi = {
  list: async (p = 1, s = 12) =>
    mapPage(await client.get<PagedResult<PhotoAlbumDto>>(ROUTES.albums.list, { params: { page: p, pageSize: s } }), mapAlbum),
  byId: async (id: number) => {
    const r = await client.get<PhotoAlbumDto>(ROUTES.albums.byId(id))
    return { ...r, data: mapAlbum(r.data) }
  },
  photos: async (id: number, p = 1, s = 24) =>
    mapPage(await client.get<PagedResult<PhotoDto>>(ROUTES.albums.photos(id), { params: { page: p, pageSize: s } }), mapPhoto),
  byEvent: async (eid: number) => {
    const r = await client.get<PhotoAlbumDto[]>(ROUTES.events.albums(eid))
    return { ...r, data: r.data.map(mapAlbum) }
  }
}