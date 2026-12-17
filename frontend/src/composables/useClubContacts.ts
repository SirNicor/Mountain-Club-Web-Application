import { ref } from 'vue'
import { lookupsApi } from '@/api/lookups'
import type { ClubContactDto } from '@/api/types'

export function useClubContacts() {
  const contacts = ref<ClubContactDto[] | null>(null)
  const failed = ref(false)

  async function load() {
    failed.value = false
    try {
      const { data } = await lookupsApi.contacts()
      contacts.value = data
        .filter((c) => c.isPublic && c.isActive)
        .sort((a, b) => a.displayOrder - b.displayOrder)
    } catch {
      failed.value = true
    }
  }

  return { contacts, failed, load }
}