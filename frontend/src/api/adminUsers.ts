import client from './client'
import { ROUTES } from './routes'
import type { AdminUpdateUserRequest, AdminUserDto, PagedResult, UserFilter } from './types'

export const adminUsersApi = {
  list: (f?: UserFilter) => client.get<PagedResult<AdminUserDto>>(ROUTES.adminUsers.list, { params: f }),
  byId: (id: number) => client.get<AdminUserDto>(ROUTES.adminUsers.byId(id)),
  update: (id: number, r: AdminUpdateUserRequest) => client.put(ROUTES.adminUsers.update(id), r),
  block: (id: number) => client.patch(ROUTES.adminUsers.block(id)),
  unblock: (id: number) => client.patch(ROUTES.adminUsers.unblock(id)),
  confirmEmail: (id: number) => client.patch(ROUTES.adminUsers.confirmEmail(id)),
  approve: (id: number) => client.patch(ROUTES.adminUsers.approve(id)),
  grantRole: (id: number, roleId: number) => client.post(ROUTES.adminUsers.roles(id), { roleId }),
  revokeRole: (id: number, roleId: number) => client.delete(ROUTES.adminUsers.role(id, roleId)),
  setRoles: (id: number, roleIds: number[]) => client.put(ROUTES.adminUsers.roles(id), { roleIds })
}