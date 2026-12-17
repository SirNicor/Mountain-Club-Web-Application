export const ADMIN_PAGE_ROLES: Record<string, string[]> = {
  'admin/events': ['Admin', 'Instructor'],
  'admin/articles': ['Admin', 'Coach', 'Copywriter'],
  'admin/media': ['Admin', 'Instructor', 'Coach', 'Copywriter'],
  'admin/equipment': ['Admin', 'Instructor'],
  'admin/users': ['Admin']
}
export function hasAnyAdminRole(roles: string[]): boolean {
  return Object.values(ADMIN_PAGE_ROLES).some((a) => a.some((r) => roles.includes(r)))
}