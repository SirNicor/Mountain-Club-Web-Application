import client, { refreshSession } from './client'
import { ROUTES } from './routes'
import type { LoginRequest, RegisterUserRequest, TokenResponseDto, UserDto } from './types'
export const authApi = {
  login: (r: LoginRequest) => client.post<TokenResponseDto>(ROUTES.auth.login, r),
  register: (r: RegisterUserRequest) => client.post<UserDto>(ROUTES.auth.register, r),
  refresh: () => refreshSession(),
  logout: () => client.post(ROUTES.auth.logout)
}