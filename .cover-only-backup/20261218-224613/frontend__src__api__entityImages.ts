import client from './client'
import { ROUTES } from './routes'
import type { ArticleImageDto, EventImageDto } from './types'

const multipart = { headers: { 'Content-Type': 'multipart/form-data' } }

export const entityImagesApi = {
  listArticle: (id: number) => client.get<ArticleImageDto[]>(ROUTES.entityImages.articleList(id)),
  listEvent: (id: number) => client.get<EventImageDto[]>(ROUTES.entityImages.eventList(id)),
  uploadArticle: (id: number, file: File, description: string) => {
    const fd = new FormData()
    fd.append('file', file)
    fd.append('description', description)
    return client.post<ArticleImageDto>(ROUTES.entityImages.articleUpload(id), fd, multipart)
  },
  uploadEvent: (id: number, file: File, description: string) => {
    const fd = new FormData()
    fd.append('file', file)
    fd.append('description', description)
    return client.post<EventImageDto>(ROUTES.entityImages.eventUpload(id), fd, multipart)
  },
  deleteArticleImage: (id: number) => client.delete(ROUTES.entityImages.articleDelete(id)),
  deleteEventImage: (id: number) => client.delete(ROUTES.entityImages.eventDelete(id)),
  setArticleCover: (articleId: number, imageId: number) => client.patch(ROUTES.entityImages.articleCover(articleId, imageId)),
  setEventCover: (eventId: number, imageId: number) => client.patch(ROUTES.entityImages.eventCover(eventId, imageId))
}