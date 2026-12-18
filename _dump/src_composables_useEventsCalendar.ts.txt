import { computed, onBeforeUnmount, ref, watch } from 'vue'
import { useRoute, useRouter } from 'vue-router'
import { eventsApi } from '@/api/events'
import { useReferencesStore } from '@/stores/references'
import { EventSortField, SortDirection, type EventDto, type EventFilter } from '@/api/types'

export type CalendarTab = 'upcoming' | 'past'

export interface CalendarQuery {
  tab: CalendarTab
  page: number
  eventTypeId: number | null
  difficultyLevelId: number | null
  dateFrom: string
  dateTo: string
  search: string
  sortBy: EventSortField
  direction: SortDirection
}

export const EVENTS_PAGE_SIZE = 12

const startOfTodayUtc = () => {
  const d = new Date()
  d.setUTCHours(0, 0, 0, 0)
  return d
}
const todayBound = () => startOfTodayUtc().toISOString()
const yesterdayBound = () => new Date(startOfTodayUtc().getTime() - 1).toISOString()
const fromBound = (day: string) => `${day}T00:00:00.000Z`
const toBound = (day: string) => `${day}T23:59:59.999Z`

const SORT_VALUES: number[] = [
  EventSortField.EventDate, EventSortField.Title, EventSortField.Price,
  EventSortField.DifficultyLevel, EventSortField.CreatedAt
]

function parseQuery(q: Record<string, unknown>): CalendarQuery {
  const tab: CalendarTab = q.tab === 'past' ? 'past' : 'upcoming'
  const num = (v: unknown) => {
    const n = Number(v)
    return Number.isFinite(n) && n > 0 ? Math.floor(n) : null
  }
  const day = (v: unknown) => (typeof v === 'string' && /^\d{4}-\d{2}-\d{2}$/.test(v) ? v : '')
  const sortRaw = Number(q.sort)
  const sortBy = SORT_VALUES.includes(sortRaw) ? (sortRaw as EventSortField) : EventSortField.EventDate
  const direction = q.dir === undefined
    ? (tab === 'upcoming' ? SortDirection.Asc : SortDirection.Desc)
    : (Number(q.dir) === SortDirection.Desc ? SortDirection.Desc : SortDirection.Asc)
  return {
    tab,
    page: num(q.page) ?? 1,
    eventTypeId: num(q.type),
    difficultyLevelId: num(q.diff),
    dateFrom: day(q.from),
    dateTo: day(q.to),
    search: typeof q.q === 'string' ? q.q : '',
    sortBy,
    direction
  }
}

function serializeQuery(s: CalendarQuery): Record<string, string> {
  const q: Record<string, string> = { tab: s.tab }
  if (s.page > 1) q.page = String(s.page)
  if (s.eventTypeId !== null) q.type = String(s.eventTypeId)
  if (s.difficultyLevelId !== null) q.diff = String(s.difficultyLevelId)
  if (s.dateFrom) q.from = s.dateFrom
  if (s.dateTo) q.to = s.dateTo
  if (s.search.trim()) q.q = s.search.trim()
  if (s.sortBy !== EventSortField.EventDate) q.sort = String(s.sortBy)
  const defDir = s.tab === 'upcoming' ? SortDirection.Asc : SortDirection.Desc
  if (s.direction !== defDir) q.dir = String(s.direction)
  return q
}

const keyOf = (s: CalendarQuery) => JSON.stringify(serializeQuery(s))

export function useEventsCalendar() {
  const route = useRoute()
  const router = useRouter()
  const refs = useReferencesStore()
  const query = ref<CalendarQuery>(parseQuery(route.query as Record<string, unknown>))
  const items = ref<EventDto[] | null>(null)
  const totalCount = ref(0)
  const totalPages = ref(0)
  const failed = ref(false)
  const counts = ref<{ upcoming: number | null; past: number | null }>({ upcoming: null, past: null })
  let searchTimer: number | undefined

  const buildFilter = (s: CalendarQuery): EventFilter => {
    const t = todayBound()
    const y = yesterdayBound()
    const userFrom = s.dateFrom ? fromBound(s.dateFrom) : ''
    const userTo = s.dateTo ? toBound(s.dateTo) : ''
    const dateFrom = s.tab === 'upcoming'
      ? (userFrom && userFrom > t ? userFrom : t)
      : (userFrom || undefined)
    const dateTo = s.tab === 'past'
      ? (userTo && userTo < y ? userTo : y)
      : (userTo || undefined)
    return {
      page: s.page,
      pageSize: EVENTS_PAGE_SIZE,
      eventTypeId: s.eventTypeId ?? undefined,
      difficultyLevelId: s.difficultyLevelId ?? undefined,
      dateFrom: dateFrom || undefined,
      dateTo: dateTo || undefined,
      search: s.search.trim() || undefined,
      sortBy: s.sortBy,
      direction: s.direction
    }
  }

  async function load() {
    failed.value = false
    items.value = null
    try {
      const { data } = await eventsApi.list(buildFilter(query.value))
      items.value = data.items
      totalCount.value = data.totalCount
      totalPages.value = data.totalPages
    } catch {
      failed.value = true
    }
  }

  async function loadCounts() {
    try {
      const [u, p] = await Promise.all([
        eventsApi.list({ page: 1, pageSize: 1, dateFrom: todayBound() }),
        eventsApi.list({ page: 1, pageSize: 1, dateTo: yesterdayBound() })
      ])
      counts.value = { upcoming: u.data.totalCount, past: p.data.totalCount }
    } catch {
      counts.value = { upcoming: null, past: null }
    }
  }

  function commit(next: CalendarQuery) {
    query.value = next
    void router.replace({ query: serializeQuery(next) })
    void load()
  }

  const setTab = (tab: CalendarTab) => commit({
    ...query.value,
    tab,
    page: 1,
    direction: tab === 'upcoming' ? SortDirection.Asc : SortDirection.Desc
  })

  const setFilters = (patch: Partial<Pick<CalendarQuery, 'eventTypeId' | 'difficultyLevelId' | 'dateFrom' | 'dateTo'>>) =>
    commit({ ...query.value, ...patch, page: 1 })

  const setSearch = (value: string) => {
    query.value = { ...query.value, search: value }
    window.clearTimeout(searchTimer)
    searchTimer = window.setTimeout(() => commit({ ...query.value, page: 1 }), 350)
  }

  const setSort = (sortBy: EventSortField, direction: SortDirection) =>
    commit({ ...query.value, sortBy, direction, page: 1 })

  const setPage = (page: number) => commit({ ...query.value, page })

  const reset = () => commit(parseQuery({ tab: query.value.tab }))

  watch(() => route.query, (q) => {
    const next = parseQuery(q as Record<string, unknown>)
    if (keyOf(next) === keyOf(query.value)) return
    query.value = next
    void load()
  }, { deep: true })

  onBeforeUnmount(() => window.clearTimeout(searchTimer))

  const rangeFrom = computed(() => (totalCount.value === 0 ? 0 : (query.value.page - 1) * EVENTS_PAGE_SIZE + 1))
  const rangeTo = computed(() => Math.min(query.value.page * EVENTS_PAGE_SIZE, totalCount.value))

  return {
    refs, query, items, totalCount, totalPages, failed, counts,
    load, loadCounts, setTab, setFilters, setSearch, setSort, setPage, reset,
    rangeFrom, rangeTo
  }
}