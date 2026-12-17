import client from './client'
import { ROUTES } from './routes'
import type { PagedResult, PhotoAlbumDto, PhotoDto } from './types'
export const albumsApi = {
  list: (p = 1, s = 12) => client.get<PagedResult<PhotoAlbumDto>>(ROUTES.albums.list, { params: { page: p, pageSize: s } }),
  byId: (id: number) => client.get<PhotoAlbumDto>(ROUTES.albums.byId(id)),
  photos: (id: number, p = 1, s = 24) => client.get<PagedResult<PhotoDto>>(ROUTES.albums.photos(id), { params: { page: p, pageSize: s } }),
  byEvent: (eid: number) => client.get<PhotoAlbumDto[]>(ROUTES.events.albums(eid))
}