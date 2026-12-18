import client from './client'
import { ROUTES } from './routes'
import type { ArticleImageDto, EventImageDto } from './types'

const multipart = { headers: { 'Content-Type': 'multipart/form-data' } }

export const entityImagesApi = {
  getArticleCover: (id: number) => client.get<ArticleImageDto>(ROUTES.entityImages.articleCover(id)),
  getEventCover: (id: number) => client.get<EventImageDto>(ROUTES.entityImages.eventCover(id)),
  uploadArticleCover: (id: number, file: File, description: string) => {
    const fd = new FormData()
    fd.append('file', file)
    fd.append('description', description)
    return client.post<ArticleImageDto>(ROUTES.entityImages.articleCoverUpload(id), fd, multipart)
  },
  uploadEventCover: (id: number, file: File, description: string) => {
    const fd = new FormData()
    fd.append('file', file)
    fd.append('description', description)
    return client.post<EventImageDto>(ROUTES.entityImages.eventCoverUpload(id), fd, multipart)
  },
  deleteArticleCover: (id: number) => client.delete(ROUTES.entityImages.articleCoverDelete(id)),
  deleteEventCover: (id: number) => client.delete(ROUTES.entityImages.eventCoverDelete(id))
}