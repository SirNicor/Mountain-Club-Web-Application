import client from './client'
import { API_ROUTES } from './routes'
import type { LoginRequest, RegisterUserRequest, AuthResult, UserDto } from './types'

export const authApi = {
  login: (data: LoginRequest) => client.post<AuthResult>(API_ROUTES.auth.login, data),
  register: (data: RegisterUserRequest) => client.post<UserDto>(API_ROUTES.auth.register, data),
  logout: (refreshToken: string) => client.post(API_ROUTES.auth.logout, { refreshToken })
}