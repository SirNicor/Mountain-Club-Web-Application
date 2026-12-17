const ROLE = 'http://schemas.microsoft.com/ws/2008/06/identity/claims/role'
export function decodeAccessTokenRoles(token: string): string[] {
  try {
    const b = token.split('.')[1].replace(/-/g, '+').replace(/_/g, '/')
    const p = JSON.parse(atob(b)) as Record<string, unknown>
    const c = p[ROLE]
    if (!c) return []
    return Array.isArray(c) ? (c as string[]) : [c as string]
  } catch { return [] }
}