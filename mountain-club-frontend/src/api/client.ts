import axios, { AxiosError, InternalAxiosRequestConfig } from 'axios';
import { useAuthStore } from '@/stores/auth';
import { useToastStore } from '@/stores/toast';

const client = axios.create({ baseURL: import.meta.env.VITE_API_BASE_URL });

export const getRefreshToken = (): string | null => useAuthStore().refreshToken;

client.interceptors.request.use((config) => {
  const token = useAuthStore().accessToken;
  if (token && config.headers) config.headers.Authorization = `Bearer ${token}`;
  return config;
});

client.interceptors.response.use(
  (res) => res,
  async (error: AxiosError) => {
    const originalRequest = error.config as InternalAxiosRequestConfig & { _retry?: boolean };
    if (error.response?.status === 401 && !originalRequest._retry) {
      const isDisabled = import.meta.env.VITE_DISABLE_SILENT_REFRESH === 'true';
      
      if (isDisabled) {
        useAuthStore().logout();
        useToastStore().show('Сессия истекла, войдите снова', 'error');
        import('@/router').then(({ router }) => router.push({ name: 'login' }));
        return Promise.reject(error);
      } else {
        originalRequest._retry = true;
        const refreshToken = getRefreshToken();
        if (refreshToken) {
          try {
            const { data } = await axios.post(`${import.meta.env.VITE_API_BASE_URL}/auth/refresh`, { refreshToken });
            if (data.accessToken) {
              useAuthStore().setAuth(data);
              originalRequest.headers.Authorization = `Bearer ${data.accessToken}`;
              return client(originalRequest);
            }
          } catch { }
        }
        useAuthStore().logout();
        import('@/router').then(({ router }) => router.push({ name: 'login' }));
      }
    }
    return Promise.reject(error);
  }
);
export default client;