import client from './client'
import { ROUTES } from './routes'
import type { NotificationDto, PagedResult } from './types'

export const notificationsApi = {
  list: (p?: { page?: number; pageSize?: number; unreadOnly?: boolean }) =>
    client.get<PagedResult<NotificationDto>>(ROUTES.notifications.list, { params: p }),
  unreadCount: () => client.get<{ count: number }>(ROUTES.notifications.unreadCount),
  read: (id: number) => client.patch(ROUTES.notifications.read(id)),
  readAll: () => client.patch(ROUTES.notifications.readAll)
}