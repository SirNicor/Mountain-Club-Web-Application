import { defineStore } from 'pinia'
import { ref } from 'vue'
import { authApi } from '@/api/auth'
import { silentRefreshEnabled } from '@/api/client'
import type { LoginRequest, RegisterUserRequest, TokenResponseDto, UserDto } from '@/api/types'
import { decodeAccessTokenRoles } from '@/utils/jwt'

export const useAuthStore = defineStore('auth', () => {
  const user = ref<UserDto | null>(null)
  const accessToken = ref<string | null>(null)
  const expiresAtUtc = ref<string | null>(null)
  const roles = ref<string[]>([])

  function setAuth(r: TokenResponseDto) {
    user.value = r.user
    accessToken.value = r.accessToken
    expiresAtUtc.value = r.accessTokenExpiresAtUtc
    roles.value = decodeAccessTokenRoles(r.accessToken)
  }
  function clear() { user.value = null; accessToken.value = null; expiresAtUtc.value = null; roles.value = [] }
  async function bootstrap() {
    if (!silentRefreshEnabled()) return
    try { setAuth(await authApi.refresh()) } catch { clear() }
  }
  async function login(req: LoginRequest) { const { data } = await authApi.login(req); setAuth(data) }
  async function register(req: RegisterUserRequest) {
    const { data } = await authApi.register(req)
    return data
  }
  async function logout() { clear(); await authApi.logout().catch(() => undefined) }
  return { user, accessToken, expiresAtUtc, roles, setAuth, clear, bootstrap, login, register, logout }
})