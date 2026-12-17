import { ref } from 'vue'
import { eventsApi } from '@/api/events'
import { adminEventsApi } from '@/api/adminEvents'
import { errorMessage } from '@/api/client'
import { useReferencesStore } from '@/stores/references'
import { EventSortField, SortDirection, type EventDto, type EventFilter } from '@/api/types'

export const ADMIN_EVENTS_PAGE_SIZE = 12

export function useAdminEvents() {
  const refs = useReferencesStore()
  const items = ref<EventDto[] | null>(null)
  const totalCount = ref(0)
  const totalPages = ref(0)
  const failed = ref(false)
  const search = ref('')
  const statusId = ref<number | null>(null)
  const typeId = ref<number | null>(null)
  const sortBy = ref<EventSortField>(EventSortField.EventDate)
  const direction = ref<SortDirection>(SortDirection.Desc)
  const page = ref(1)
  const busyId = ref<number | null>(null)

  async function load() {
    failed.value = false
    items.value = null
    try {
      const f: EventFilter = {
        page: page.value,
        pageSize: ADMIN_EVENTS_PAGE_SIZE,
        search: search.value.trim() || undefined,
        statusId: statusId.value ?? undefined,
        eventTypeId: typeId.value ?? undefined,
        sortBy: sortBy.value,
        direction: direction.value
      }
      const { data } = await eventsApi.list(f)
      items.value = data.items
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
      await load()
      return null
    } catch (e) {
      return errorMessage(e)
    } finally {
      busyId.value = null
    }
  }

  const publish = (id: number) => run(id, () => adminEventsApi.publish(id))
  const unpublish = (id: number) => run(id, () => adminEventsApi.unpublish(id))
  const cancel = (id: number, reason: string) => run(id, () => adminEventsApi.cancel(id, reason))
  const touch = () => { page.value = 1 }
  const setPage = (p: number) => { page.value = p }
  function reset() {
    search.value = ''; statusId.value = null; typeId.value = null
    sortBy.value = EventSortField.EventDate; direction.value = SortDirection.Desc
    page.value = 1
  }

  return { refs, items, totalCount, totalPages, failed, search, statusId, typeId, sortBy, direction, page, busyId, load, publish, unpublish, cancel, touch, setPage, reset }
}