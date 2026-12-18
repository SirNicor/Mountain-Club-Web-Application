import client from './client'
import { ROUTES } from './routes'
import type { PageContentDto, UpsertPageContentRequest } from './types'

export const adminPagesApi = {
  list: () => client.get<PageContentDto[]>(ROUTES.adminPages.list),
  update: (key: string, r: UpsertPageContentRequest) => client.put(ROUTES.adminPages.update(key), r)
}