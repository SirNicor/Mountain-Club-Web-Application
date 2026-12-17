import client from './client'
import { ROUTES } from './routes'
import type { CreateRegistrationRequest, EventRegistrationDto, PagedResult, RegistrationFilter } from './types'
export const registrationsApi = {
  create: (r: CreateRegistrationRequest) => client.post<EventRegistrationDto>(ROUTES.registrations.create, r),
  approve: (id: number) => client.patch(ROUTES.registrations.approve(id)),
  reject: (id: number) => client.patch(ROUTES.registrations.reject(id)),
  cancel: (id: number) => client.patch(ROUTES.registrations.cancel(id)),
  markAttendance: (id: number, sc: string) => client.patch(ROUTES.registrations.attendance(id, sc)),
  markAttendanceBulk: (eventId: number, sc: string) => client.patch(ROUTES.registrations.bulkAttendance(eventId, sc)),
  byEvent: (eid: number, f?: RegistrationFilter) => client.get<PagedResult<EventRegistrationDto>>(ROUTES.registrations.byEvent(eid), { params: f }),
  mine: (f?: RegistrationFilter) => client.get<PagedResult<EventRegistrationDto>>(ROUTES.registrations.mine, { params: f })
}