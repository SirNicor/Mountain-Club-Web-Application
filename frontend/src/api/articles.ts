import client from './client'
import { ROUTES } from './routes'
import type { ArticleDto, PagedResult } from './types'
export const articlesApi = {
  list: (p = 1, s = 12) => client.get<PagedResult<ArticleDto>>(ROUTES.articles.list, { params: { page: p, pageSize: s } }),
  bySlug: (slug: string) => client.get<ArticleDto>(ROUTES.articles.bySlug(slug))
}