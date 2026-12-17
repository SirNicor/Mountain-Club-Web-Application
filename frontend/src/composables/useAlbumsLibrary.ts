import { computed, ref } from 'vue'
import { albumsApi } from '@/api/albums'
import { eventsApi } from '@/api/events'
import { useReferencesStore } from '@/stores/references'
import { formatDate } from '@/utils/format'
import type { EventDto, PhotoAlbumDto } from '@/api/types'

export type AlbumSortKey = 'dateDesc' | 'dateAsc' | 'type' | 'photos'
export type AlbumGroupKey = 'month' | 'none'
export const ALBUMS_PAGE_SIZE = 6

export interface AlbumRow {
  album: PhotoAlbumDto
  event: EventDto | null
  typeName: string
  dateLabel: string
  monthKey: string
  monthLabel: string
  sortDate: number
}

const cap = (s: string) => s.charAt(0).toUpperCase() + s.slice(1)

export function useAlbumsLibrary() {
  const refs = useReferencesStore()
  const albums = ref<PhotoAlbumDto[] | null>(null)
  const eventsById = ref<Map<number, EventDto>>(new Map())
  const failed = ref(false)
  const groupBy = ref<AlbumGroupKey>('month')
  const typeId = ref<number | null>(null)
  const sort = ref<AlbumSortKey>('dateDesc')
  const page = ref(1)

  async function load() {
    failed.value = false
    albums.value = null
    try {
      const [a, e] = await Promise.all([albumsApi.list(1, 50), eventsApi.list({ page: 1, pageSize: 50 })])
      albums.value = a.data.items
      eventsById.value = new Map(e.data.items.map((x) => [x.id, x]))
    } catch {
      failed.value = true
    }
  }

  const rows = computed<AlbumRow[]>(() =>
    (albums.value ?? []).map((album) => {
      const event = album.eventId ? eventsById.value.get(album.eventId) ?? null : null
      const typeName = event ? refs.eventTypeName(event.eventTypeId) : ''
      const base = event ? event.eventDate : album.uploadDate
      const end = event ? event.endDate : album.uploadDate
      const dateLabel = end.slice(0, 10) !== base.slice(0, 10)
        ? `${formatDate(base)} – ${formatDate(end)}`
        : formatDate(base)
      const d = new Date(base)
      const monthKey = `${d.getFullYear()}-${d.getMonth() + 1}`
      const monthLabel = cap(new Intl.DateTimeFormat('ru-RU', { month: 'long', year: 'numeric' }).format(d))
      return { album, event, typeName, dateLabel, monthKey, monthLabel, sortDate: d.getTime() }
    }))

  const filtered = computed(() => {
    let list = rows.value
    if (typeId.value !== null) list = list.filter((r) => r.event?.eventTypeId === typeId.value)
    return [...list].sort((a, b) => {
      if (sort.value === 'dateAsc') return a.sortDate - b.sortDate
      if (sort.value === 'type') return a.typeName.localeCompare(b.typeName, 'ru') || b.sortDate - a.sortDate
      if (sort.value === 'photos') return b.album.photosCount - a.album.photosCount
      return b.sortDate - a.sortDate
    })
  })

  const totalPages = computed(() => Math.max(1, Math.ceil(filtered.value.length / ALBUMS_PAGE_SIZE)))
  const safePage = computed(() => Math.min(page.value, totalPages.value))
  const paged = computed(() =>
    filtered.value.slice((safePage.value - 1) * ALBUMS_PAGE_SIZE, safePage.value * ALBUMS_PAGE_SIZE))

  const groups = computed(() => {
    if (groupBy.value === 'none') return [{ key: 'all', label: '', items: paged.value }]
    const map = new Map<string, { key: string; label: string; items: AlbumRow[] }>()
    for (const row of paged.value) {
      const g = map.get(row.monthKey) ?? { key: row.monthKey, label: row.monthLabel, items: [] }
      g.items.push(row)
      map.set(row.monthKey, g)
    }
    return Array.from(map.values())
  })

  const rangeFrom = computed(() => (filtered.value.length === 0 ? 0 : (safePage.value - 1) * ALBUMS_PAGE_SIZE + 1))
  const rangeTo = computed(() => Math.min(safePage.value * ALBUMS_PAGE_SIZE, filtered.value.length))

  const touch = () => { page.value = 1 }
  const setPage = (p: number) => { page.value = p }
  function reset() {
    groupBy.value = 'month'; typeId.value = null; sort.value = 'dateDesc'; page.value = 1
  }

  return { refs, albums, failed, groupBy, typeId, sort, page, rows, filtered, totalPages, safePage, paged, groups, rangeFrom, rangeTo, load, touch, setPage, reset }
}