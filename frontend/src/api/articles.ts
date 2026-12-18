import client from './client'
import { ROUTES } from './routes'
import type { ArticleDto, ArticleFilter, PagedResult } from './types'
export const articlesApi = {
  list: (p: number | ArticleFilter = 1, s = 12) => {
    const params = typeof p === 'number' ? { page: p, pageSize: s } : p
    return client.get<PagedResult<ArticleDto>>(ROUTES.articles.list, { params })
  },
  bySlug: (slug: string) => client.get<ArticleDto>(ROUTES.articles.bySlug(slug))
}