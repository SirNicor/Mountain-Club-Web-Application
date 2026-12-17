import { defineStore } from 'pinia'
import { ref } from 'vue'
import { lookupsApi } from '@/api/lookups'
import type { DifficultyLevelDto, EventTypeDto, LocationDto, RoleLookupDto, SportCategoryDto, TagDto } from '@/api/types'

export const useReferencesStore = defineStore('references', () => {
  const difficultyLevels = ref<DifficultyLevelDto[]>([])
  const eventTypes = ref<EventTypeDto[]>([])
  const locations = ref<LocationDto[]>([])
  const sportCategories = ref<SportCategoryDto[]>([])
  const roles = ref<RoleLookupDto[]>([])
  const tags = ref<TagDto[]>([])
  const loaded = ref(false); const failed = ref(false)

  async function loadAll(force = false) {
    if (loaded.value && !force) return
    failed.value = false
    try {
      const [d, e, l, s, r, t] = await Promise.all([
        lookupsApi.difficultyLevels(), lookupsApi.eventTypes(), lookupsApi.locations(),
        lookupsApi.sportCategories(), lookupsApi.roles(), lookupsApi.tags()
      ])
      difficultyLevels.value = d.data; eventTypes.value = e.data
      locations.value = l.data; sportCategories.value = s.data
      roles.value = r.data; tags.value = t.data; loaded.value = true
    } catch { failed.value = true }
  }
  const difficulty = (id: number) => difficultyLevels.value.find((x) => x.id === id)
  const locationName = (id: number) => locations.value.find((x) => x.id === id)?.name ?? ''
  const eventTypeName = (id: number) => eventTypes.value.find((x) => x.id === id)?.name ?? ''
  const sportCategoryName = (id: number) => sportCategories.value.find((x) => x.id === id)?.name ?? ''
  const roleName = (code: string) => roles.value.find((x) => x.code === code)?.name ?? code
  return { difficultyLevels, eventTypes, locations, sportCategories, roles, tags, loaded, failed, loadAll, difficulty, locationName, eventTypeName, sportCategoryName, roleName }
})