import { computed, ref } from 'vue'
import { registrationsApi } from '@/api/registrations'
import { eventsApi } from '@/api/events'
import { EventSortField, type EventDto, type EventRegistrationDto } from '@/api/types'

export interface ActivityRow {
  reg: EventRegistrationDto
  event: EventDto | null
}

export function useMyActivity() {
  const regs = ref<EventRegistrationDto[] | null>(null)
  const eventById = ref<Map<number, EventDto>>(new Map())
  const failed = ref(false)

  async function load() {
    failed.value = false
    regs.value = null
    try {
      const [r, e] = await Promise.all([
        registrationsApi.mine({ pageSize: 50 }),
        eventsApi.list({ pageSize: 50, sortBy: EventSortField.EventDate })
      ])
      regs.value = r.data.items
      eventById.value = new Map(e.data.items.map((x) => [x.id, x]))
    } catch {
      failed.value = true
    }
  }

  const rows = computed<ActivityRow[]>(() =>
    (regs.value ?? []).map((reg) => ({ reg, event: eventById.value.get(reg.eventId) ?? null })))
  const upcoming = computed(() => rows.value.filter((r) => r.event && !r.event.isPast))
  const past = computed(() => rows.value.filter((r) => !r.event || r.event.isPast))

  return { regs, rows, upcoming, past, failed, load }
}