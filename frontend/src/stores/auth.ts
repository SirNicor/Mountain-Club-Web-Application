import { defineStore } from 'pinia'
import { ref } from 'vue'
import { authApi } from '@/api/auth'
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
  async function login(req: LoginRequest) { const { data } = await authApi.login(req); setAuth(data) }
  async function register(req: RegisterUserRequest) {
    await authApi.register(req)
    await login({ loginOrEmail: req.login, password: req.password })
  }
  async function logout() { clear(); try { await authApi.logout() } catch { /* */ } }
  return { user, accessToken, expiresAtUtc, roles, setAuth, clear, login, register, logout }
})