import client from './client'
import { ROUTES } from './routes'
import type { ClubContactDto, DifficultyLevelDto, EventTypeDto, LocationDto, PageContentDto, RoleLookupDto, SportCategoryDto, TagDto } from './types'
export const lookupsApi = {
  roles: () => client.get<RoleLookupDto[]>(ROUTES.lookups.roles),
  tags: () => client.get<TagDto[]>(ROUTES.lookups.tags),
  locations: () => client.get<LocationDto[]>(ROUTES.lookups.locations),
  locationById: (id: number) => client.get<LocationDto>(ROUTES.lookups.locationById(id)),
  eventTypes: () => client.get<EventTypeDto[]>(ROUTES.lookups.eventTypes),
  difficultyLevels: () => client.get<DifficultyLevelDto[]>(ROUTES.lookups.difficultyLevels),
  sportCategories: () => client.get<SportCategoryDto[]>(ROUTES.lookups.sportCategories),
  page: (k: string) => client.get<PageContentDto>(ROUTES.lookups.page(k)),
  contacts: () => client.get<ClubContactDto[]>(ROUTES.lookups.contacts)
}