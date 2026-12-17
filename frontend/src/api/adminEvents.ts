import client from './client'
import { ROUTES } from './routes'

export const adminEventsApi = {
  publish: (id: number) => client.patch(ROUTES.adminEvents.publish(id)),
  unpublish: (id: number) => client.patch(ROUTES.adminEvents.unpublish(id)),
  cancel: (id: number, reason: string) => client.patch(ROUTES.adminEvents.cancel(id), null, { params: { reason } }),
  remove: (id: number) => client.delete(ROUTES.adminEvents.remove(id))
}