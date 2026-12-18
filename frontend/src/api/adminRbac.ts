// MOCK: удалить после готовности backend (endpoint'ов /api/admin/rbac/* нет)
import { RBAC_ACTIVITIES, RBAC_PAGES, getRolePermissions, setRolePermissions } from './mocks/rbacMatrix'
import type { RbacActivityDto, RbacPageDto, RbacPermissionDto, RbacRolePermissionsDto } from './types'

export const adminRbacApi = {
  pages: () => Promise.resolve({ data: RBAC_PAGES as RbacPageDto[] }),
  activities: () => Promise.resolve({ data: RBAC_ACTIVITIES as RbacActivityDto[] }),
  rolePermissions: (roleId: number) =>
    Promise.resolve({ data: { roleId, permissions: getRolePermissions(roleId) } as RbacRolePermissionsDto }),
  updateRolePermissions: (roleId: number, permissions: RbacPermissionDto[]) => {
    setRolePermissions(roleId, permissions)
    return Promise.resolve({ data: { roleId, permissions } as RbacRolePermissionsDto })
  }
}