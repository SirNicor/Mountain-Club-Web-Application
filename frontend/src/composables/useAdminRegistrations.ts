import { ref, type Ref } from 'vue'
import { registrationsApi } from '@/api/registrations'
import { eventsApi } from '@/api/events'
import { errorMessage } from '@/api/client'
import { useReferencesStore } from '@/stores/references'
import { RegistrationSortField, SortDirection, type EventDto, type EventRegistrationDto } from '@/api/types'

export const ADMIN_REGS_PAGE_SIZE = 12

export function useAdminRegistrations(eventId: Ref<number>) {
  const refs = useReferencesStore()
  const event = ref<EventDto | null>(null)
  const regs = ref<EventRegistrationDto[] | null>(null)
  const totalCount = ref(0)
  const totalPages = ref(0)
  const failed = ref(false)
  const statusId = ref<number | null>(null)
  const page = ref(1)
  const busyId = ref<number | null>(null)

  async function loadEvent() {
    try {
      const { data } = await eventsApi.byId(eventId.value)
      event.value = data
    } catch {
      event.value = null
    }
  }

  async function load() {
    failed.value = false
    regs.value = null
    try {
      const { data } = await registrationsApi.byEvent(eventId.value, {
        page: page.value,
        pageSize: ADMIN_REGS_PAGE_SIZE,
        statusId: statusId.value ?? undefined,
        sortBy: RegistrationSortField.RegistrationDate,
        direction: SortDirection.Desc
      })
      regs.value = data.items
      totalCount.value = data.totalCount
      totalPages.value = data.totalPages
    } catch {
      failed.value = true
    }
  }

  async function run(id: number, fn: () => Promise<unknown>): Promise<string | null> {
    busyId.value = id
    try {
      await fn()
      await Promise.all([load(), loadEvent()])
      return null
    } catch (e) {
      return errorMessage(e)
    } finally {
      busyId.value = null
    }
  }

  const codeOf = (reg: EventRegistrationDto) => refs.registrationStatus(reg.statusId)?.code ?? ''
  const approve = (id: number) => run(id, () => registrationsApi.approve(id))
  const reject = (id: number) => run(id, () => registrationsApi.reject(id))
  const attend = (id: number, code: string) => run(id, () => registrationsApi.markAttendance(id, code))
  const setPage = (p: number) => { page.value = p }
  const touch = () => { page.value = 1 }

  return { refs, event, regs, totalCount, totalPages, failed, statusId, page, busyId, codeOf, load, loadEvent, approve, reject, attend, setPage, touch }
}