import { computed, reactive, ref, watch, type Ref } from 'vue'
import { adminEventsApi } from '@/api/adminEvents'
import { eventsApi } from '@/api/events'
import { errorFieldErrors, errorMessage } from '@/api/client'
import { useUiStore } from '@/stores/ui'
import type { CreateEventRequest, EventDto } from '@/api/types'

const FIELD_MAP: Record<string, string> = {
  Title: 'title', Description: 'description', Program: 'program', Preparation: 'preparation',
  CancellationPolicy: 'cancellationPolicy', EventTypeId: 'eventTypeId', DifficultyLevelId: 'difficultyLevelId',
  LocationId: 'locationId', EventDate: 'eventDate', EndDate: 'endDate', RegistrationDeadline: 'registrationDeadline',
  MaxParticipants: 'maxParticipants', Price: 'price', TagIds: 'tagIds'
}

function toInput(iso: string): string {
  const d = new Date(iso)
  const p = (n: number) => String(n).padStart(2, '0')
  return `${d.getFullYear()}-${p(d.getMonth() + 1)}-${p(d.getDate())}T${p(d.getHours())}:${p(d.getMinutes())}`
}

export function useEventEditor(idRef: Ref<number | null>) {
  const ui = useUiStore()
  const event = ref<EventDto | null>(null)
  const loading = ref(false)
  const loadFailed = ref(false)
  const saving = ref(false)
  const banner = ref<string | null>(null)
  const errors = ref<Record<string, string>>({})
  const form = reactive({
    title: '', description: '', program: '', preparation: '', cancellationPolicy: '',
    eventTypeId: '0', difficultyLevelId: '0', locationId: '0',
    eventDate: '', endDate: '', registrationDeadline: '',
    maxParticipants: '', price: '0'
  })
  const tagIds = ref<number[]>([])
  let snapshot = ''
  let originalUpcoming = true
  const takeSnapshot = () => { snapshot = JSON.stringify({ form, tags: tagIds.value }) }
  const dirty = computed(() => JSON.stringify({ form, tags: tagIds.value }) !== snapshot)
  const mode = computed(() => (idRef.value === null ? 'new' : 'edit'))

  async function load() {
    banner.value = null
    errors.value = {}
    loadFailed.value = false
    if (idRef.value === null) { event.value = null; originalUpcoming = true; takeSnapshot(); return }
    loading.value = true
    try {
      const { data } = await eventsApi.byId(idRef.value)
      event.value = data
      originalUpcoming = !data.isPast
      form.title = data.title
      form.description = data.description
      form.program = data.program
      form.preparation = data.preparation
      form.cancellationPolicy = data.cancellationPolicy
      form.eventTypeId = String(data.eventTypeId)
      form.difficultyLevelId = String(data.difficultyLevelId)
      form.locationId = String(data.locationId)
      form.eventDate = toInput(data.eventDate)
      form.endDate = toInput(data.endDate)
      form.registrationDeadline = toInput(data.registrationDeadline)
      form.maxParticipants = String(data.maxParticipants)
      form.price = String(data.price)
      tagIds.value = []
      takeSnapshot()
    } catch { loadFailed.value = true } finally { loading.value = false }
  }

  async function refreshEvent() {
    if (idRef.value === null) return
    const { data } = await eventsApi.byId(idRef.value)
    event.value = data
  }

  function toggleTag(id: number) {
    const i = tagIds.value.indexOf(id)
    if (i >= 0) tagIds.value.splice(i, 1)
    else tagIds.value.push(id)
  }

  function validate(): boolean {
    const e: Record<string, string> = {}
    const now = new Date()
    if (!form.title.trim()) e.title = 'Обязательно'
    if (!form.description.trim()) e.description = 'Обязательно'
    if (!form.program.trim()) e.program = 'Обязательно'
    if (!form.preparation.trim()) e.preparation = 'Обязательно'
    if (!form.cancellationPolicy.trim()) e.cancellationPolicy = 'Обязательно'
    if (Number(form.eventTypeId) <= 0) e.eventTypeId = 'Выберите тип'
    if (Number(form.difficultyLevelId) <= 0) e.difficultyLevelId = 'Выберите сложность'
    if (Number(form.locationId) <= 0) e.locationId = 'Выберите локацию'
    if (!form.eventDate) e.eventDate = 'Обязательно'
    if (!form.endDate) e.endDate = 'Обязательно'
    if (!form.registrationDeadline) e.registrationDeadline = 'Обязательно'
    if (form.eventDate && form.endDate && new Date(form.endDate) < new Date(form.eventDate)) {
      e.endDate = 'Дата возвращения не может быть раньше даты выезда'
    }
    if (form.registrationDeadline && form.eventDate && new Date(form.registrationDeadline) > new Date(form.eventDate)) {
      e.registrationDeadline = 'Дедлайн регистрации не может быть позже даты выезда'
    }
    if (originalUpcoming) {
      if (form.eventDate && new Date(form.eventDate) < now) {
        e.eventDate = 'Дата выезда не может быть раньше текущих даты и времени'
      }
      if (form.endDate && new Date(form.endDate) < now) {
        e.endDate = 'Дата возвращения не может быть раньше текущих даты и времени'
      }
      if (form.registrationDeadline && new Date(form.registrationDeadline) < now) {
        e.registrationDeadline = 'Дедлайн регистрации не может быть раньше текущей даты'
      }
    }
    const mp = Number(form.maxParticipants)
    if (!form.maxParticipants || !Number.isInteger(mp) || mp < 1) e.maxParticipants = 'Целое число ≥ 1'
    if (form.price === '' || Number(form.price) < 0 || !/^\d+(\.\d{1,2})?$/.test(form.price)) e.price = 'Неотрицательное число, до 2 знаков после запятой'
    errors.value = e
    return Object.keys(e).length === 0
  }

  async function submit(): Promise<boolean> {
    banner.value = null
    if (!validate()) return false
    const payload: CreateEventRequest = {
      title: form.title.trim(),
      description: form.description.trim(),
      program: form.program.trim(),
      preparation: form.preparation.trim(),
      cancellationPolicy: form.cancellationPolicy.trim(),
      eventTypeId: Number(form.eventTypeId),
      difficultyLevelId: Number(form.difficultyLevelId),
      locationId: Number(form.locationId),
      eventDate: new Date(form.eventDate).toISOString(),
      endDate: new Date(form.endDate).toISOString(),
      registrationDeadline: new Date(form.registrationDeadline).toISOString(),
      maxParticipants: Number(form.maxParticipants),
      price: Number(form.price),
      tagIds: tagIds.value.length ? [...tagIds.value] : undefined
    }
    saving.value = true
    try {
      if (idRef.value === null) await adminEventsApi.create(payload)
      else await adminEventsApi.update(idRef.value, payload)
      takeSnapshot()
      return true
    } catch (e) {
      const fields = errorFieldErrors(e)
      if (fields) {
        const mapped: Record<string, string> = {}
        for (const [k, v] of Object.entries(fields)) {
          const key = FIELD_MAP[k] ?? k.charAt(0).toLowerCase() + k.slice(1)
          mapped[key] = v[0] ?? 'Ошибка'
        }
        errors.value = { ...errors.value, ...mapped }
        banner.value = 'Сервер отклонил форму — проверьте выделенные поля. Черновик сохранён в форме.'
      } else {
        banner.value = errorMessage(e) + ' Черновик сохранён в форме.'
      }
      return false
    } finally { saving.value = false }
  }

  async function publish(): Promise<boolean> {
    if (idRef.value === null) return false
    try { await adminEventsApi.publish(idRef.value); await refreshEvent(); ui.toast('Событие опубликовано', 'info'); return true }
    catch (e) { banner.value = errorMessage(e); return false }
  }
  async function unpublish(): Promise<boolean> {
    if (idRef.value === null) return false
    try { await adminEventsApi.unpublish(idRef.value); await refreshEvent(); ui.toast('Событие снято с публикации', 'info'); return true }
    catch (e) { banner.value = errorMessage(e); return false }
  }
  async function cancel(reason: string): Promise<boolean> {
    if (idRef.value === null) return false
    try { await adminEventsApi.cancel(idRef.value, reason); await refreshEvent(); ui.toast('Событие отменено', 'info'); return true }
    catch (e) { banner.value = errorMessage(e); return false }
  }

  watch(idRef, () => { void load() }, { immediate: true })

  return { mode, event, loading, loadFailed, saving, banner, errors, form, tagIds, dirty, load, submit, publish, unpublish, cancel, toggleTag }
}