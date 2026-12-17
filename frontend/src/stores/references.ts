import { defineStore } from 'pinia'
import { ref } from 'vue'
import { lookupsApi } from '@/api/lookups'
import type { EventStatusLookup } from '@/api/mocks/eventStatuses'
import type { RegistrationStatusLookup } from '@/api/mocks/registrationStatuses'
import type { DifficultyLevelDto, EventTypeDto, LocationDto, RoleLookupDto, SportCategoryDto, TagDto } from '@/api/types'

export const useReferencesStore = defineStore('references', () => {
  const difficultyLevels = ref<DifficultyLevelDto[]>([])
  const eventTypes = ref<EventTypeDto[]>([])
  const locations = ref<LocationDto[]>([])
  const sportCategories = ref<SportCategoryDto[]>([])
  const roles = ref<RoleLookupDto[]>([])
  const tags = ref<TagDto[]>([])
  const eventStatuses = ref<EventStatusLookup[]>([])
  const registrationStatuses = ref<RegistrationStatusLookup[]>([])
  const loaded = ref(false); const failed = ref(false)

  async function loadAll(force = false) {
    if (loaded.value && !force) return
    failed.value = false
    try {
      const [d, e, l, s, r, t, st, rs] = await Promise.all([
        lookupsApi.difficultyLevels(), lookupsApi.eventTypes(), lookupsApi.locations(),
        lookupsApi.sportCategories(), lookupsApi.roles(), lookupsApi.tags(),
        lookupsApi.eventStatuses(), lookupsApi.registrationStatuses()
      ])
      difficultyLevels.value = d.data; eventTypes.value = e.data
      locations.value = l.data; sportCategories.value = s.data
      roles.value = r.data; tags.value = t.data
      eventStatuses.value = st.data; registrationStatuses.value = rs.data
      loaded.value = true
    } catch { failed.value = true }
  }
  const difficulty = (id: number) => difficultyLevels.value.find((x) => x.id === id)
  const locationName = (id: number) => locations.value.find((x) => x.id === id)?.name ?? ''
  const eventTypeName = (id: number) => eventTypes.value.find((x) => x.id === id)?.name ?? ''
  const sportCategoryName = (id: number) => sportCategories.value.find((x) => x.id === id)?.name ?? ''
  const roleName = (code: string) => roles.value.find((x) => x.code === code)?.name ?? code
  const eventStatusName = (id: number) => eventStatuses.value.find((x) => x.id === id)?.name ?? ''
  const registrationStatus = (id: number) => registrationStatuses.value.find((x) => x.id === id)
  return { difficultyLevels, eventTypes, locations, sportCategories, roles, tags, eventStatuses, registrationStatuses, loaded, failed, loadAll, difficulty, locationName, eventTypeName, sportCategoryName, roleName, eventStatusName, registrationStatus }
})