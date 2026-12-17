import client from './client'
import { ROUTES } from './routes'
import type { HealthDto } from './types'
export const healthApi = { get: () => client.get<HealthDto>(ROUTES.health) }