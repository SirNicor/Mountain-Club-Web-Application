import { ref } from 'vue'
import { profileApi, type UpdateProfileRequest } from '@/api/profile'
import { errorMessage } from '@/api/client'
import type { UserDto } from '@/api/types'

export function useProfile() {
  const profile = ref<UserDto | null>(null)
  const failed = ref(false)
  const saving = ref(false)

  async function load() {
    failed.value = false
    profile.value = null
    try {
      const { data } = await profileApi.get()
      profile.value = data
    } catch {
      failed.value = true
    }
  }

  async function save(req: UpdateProfileRequest): Promise<string | null> {
    saving.value = true
    try {
      await profileApi.update(req)
      await load()
      return null
    } catch (e) {
      return errorMessage(e)
    } finally {
      saving.value = false
    }
  }

  return { profile, failed, saving, load, save }
}