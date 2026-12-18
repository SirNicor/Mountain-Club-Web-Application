import axios, { AxiosError, InternalAxiosRequestConfig } from 'axios'
import { useAuthStore } from '@/stores/auth'
import { useUiStore } from '@/stores/ui'
import { ROUTES } from './routes'
import type { TokenResponseDto } from './types'

const BASE_URL = import.meta.env.VITE_API_BASE_URL ?? ''

export const apiClient = axios.create({
  baseURL: BASE_URL,
  headers: { 'Content-Type': 'application/json' },
  withCredentials: true
})

export const silentRefreshEnabled = () => import.meta.env.VITE_DISABLE_SILENT_REFRESH !== 'true'
const silentDisabled = () => !silentRefreshEnabled()

let refreshInFlight: Promise<TokenResponseDto> | null = null
export function refreshSession(): Promise<TokenResponseDto> {
  if (!refreshInFlight) {
    refreshInFlight = axios
      .post<TokenResponseDto>(`${BASE_URL}${ROUTES.auth.refresh}`, null, { withCredentials: true })
      .then((r) => r.data)
      .finally(() => { refreshInFlight = null })
  }
  return refreshInFlight
}

apiClient.interceptors.request.use((c: InternalAxiosRequestConfig) => {
  const t = useAuthStore().accessToken
  if (t) c.headers.Authorization = `Bearer ${t}`
  return c
})

type RC = InternalAxiosRequestConfig & { _retry?: boolean }
const AUTH_PATHS: string[] = [ROUTES.auth.login, ROUTES.auth.register, ROUTES.auth.refresh, ROUTES.auth.logout]

async function forceLogout(msg: string) {
  useAuthStore().clear()
  useUiStore().toast(msg, 'error')
  const { router } = await import('@/router')
  if (router.currentRoute.value.name !== 'login')
    await router.push({ name: 'login', query: { redirect: router.currentRoute.value.fullPath } })
}

apiClient.interceptors.response.use(
  (r) => r,
  async (error: AxiosError) => {
    const orig = error.config as RC | undefined
    const st = error.response?.status
    if (st === 403) {
      const { router } = await import('@/router')
      if (router.currentRoute.value.meta.adminPage) await router.push({ name: 'forbidden' })
      return Promise.reject(error)
    }
    if (st === 401 && orig && !AUTH_PATHS.includes(orig.url ?? '')) {
      if (silentDisabled()) { await forceLogout('Сессия истекла, войдите снова'); return Promise.reject(error) }
      if (!orig._retry) {
        orig._retry = true
        const data = await refreshSession().catch(() => null)
        if (data?.accessToken) {
          useAuthStore().setAuth(data)
          orig.headers.Authorization = `Bearer ${data.accessToken}`
          return apiClient(orig)
        }
      }
      await forceLogout('Сессия истекла, войдите снова')
    }
    return Promise.reject(error)
  }
)

export const errorStatus = (e: unknown) => axios.isAxiosError(e) ? e.response?.status ?? null : null

interface ProblemDetails {
  title?: string
  detail?: string
  errors?: Record<string, string[]>
}
const problemOf = (e: unknown): ProblemDetails | null =>
  axios.isAxiosError(e) ? ((e.response?.data as ProblemDetails | undefined) ?? null) : null

export const errorFieldErrors = (e: unknown): Record<string, string[]> | null =>
  problemOf(e)?.errors ?? null

export const errorMessage = (e: unknown): string => {
  if (axios.isAxiosError(e)) {
    const raw: unknown = e.response?.data
    if (typeof raw === 'string' && raw.trim()) return raw
    const p = problemOf(e)
    const firstFieldError = p?.errors ? Object.values(p.errors)[0]?.[0] : undefined
    return firstFieldError ?? p?.detail ?? p?.title ?? e.message
  }
  return e instanceof Error ? e.message : 'Неизвестная ошибка'
}
export default apiClient