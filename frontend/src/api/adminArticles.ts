import client from './client'
import { ROUTES } from './routes'
import type { ArticleDto, ArticleFilter, CreateArticleRequest, PagedResult, UpdateArticleRequest } from './types'

// MOCK: удалить после готовности backend (PUT /api/admin/articles/{id} не реализован)
export const adminArticlesApi = {
  list: (f?: ArticleFilter) => client.get<PagedResult<ArticleDto>>(ROUTES.adminArticles.list, { params: f }),
  byId: (id: number) => client.get<ArticleDto>(ROUTES.adminArticles.byId(id)),
  create: (r: CreateArticleRequest) => client.post<ArticleDto>(ROUTES.adminArticles.create, r),
  update: async (id: number, r: UpdateArticleRequest) => {
    await Promise.resolve()
    return { id, ...r }
  },
  publish: (id: number) => client.patch(ROUTES.adminArticles.publish(id)),
  unpublish: (id: number) => client.patch(ROUTES.adminArticles.unpublish(id)),
  remove: (id: number) => client.delete(ROUTES.adminArticles.remove(id))
}