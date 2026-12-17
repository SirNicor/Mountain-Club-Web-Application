import axios, { AxiosError, InternalAxiosRequestConfig } from 'axios'
import { useAuthStore } from '@/stores/auth'
import { useUiStore } from '@/stores/ui'
import { ROUTES } from './routes'

export const apiClient = axios.create({
  baseURL: import.meta.env.VITE_API_BASE_URL,
  headers: { 'Content-Type': 'application/json' },
  withCredentials: true
})

const silentDisabled = () => import.meta.env.VITE_DISABLE_SILENT_REFRESH !== 'false'

apiClient.interceptors.request.use((c: InternalAxiosRequestConfig) => {
  const t = useAuthStore().accessToken
  if (t) c.headers.Authorization = `Bearer ${t}`
  return c
})

type RC = InternalAxiosRequestConfig & { _retry?: boolean }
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
    if (st === 401 && orig) {
      if (silentDisabled()) { await forceLogout('Сессия истекла, войдите снова'); return Promise.reject(error) }
      if (!orig._retry) {
        orig._retry = true
        try {
          const { data } = await axios.post<import('./types').TokenResponseDto>(
            `${import.meta.env.VITE_API_BASE_URL}${ROUTES.auth.refresh}`, null, { withCredentials: true })
          if (data.accessToken) {
            useAuthStore().setAuth(data)
            orig.headers.Authorization = `Bearer ${data.accessToken}`
            return apiClient(orig)
          }
        } catch { /* */ }
        await forceLogout('Сессия истекла, войдите снова')
        return Promise.reject(error)
      }
      await forceLogout('Сессия истекла, войдите снова')
    }
    return Promise.reject(error)
  }
)

export const errorStatus = (e: unknown) => axios.isAxiosError(e) ? e.response?.status ?? null : null
export const errorMessage = (e: unknown): string => {
  if (axios.isAxiosError(e)) {
    const d = e.response?.data as { title?: string; message?: string } | undefined
    return d?.title ?? d?.message ?? e.message
  }
  return e instanceof Error ? e.message : 'Неизвестная ошибка'
}
export default apiClient