import client from './client'
import { ROUTES } from './routes'
import type { UserDto } from './types'

export interface UpdateProfileRequest {
  login: string
  email: string
  phone: string
}

export const profileApi = {
  get: () => client.get<UserDto>(ROUTES.profile.me),
  update: (r: UpdateProfileRequest) => client.put(ROUTES.profile.me, r)
}