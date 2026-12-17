import { reactive, ref, type Ref } from 'vue'
import { registrationsApi } from '@/api/registrations'
import { errorMessage, errorStatus } from '@/api/client'

const PHONE_RE = /^\+?\d{10,15}$/
const normalizePhone = (v: string) => v.replace(/[^\d+]/g, '')

export function useRegistrationForm(eventId: Ref<number>, onDone: () => void) {
  const open = ref(false)
  const submitting = ref(false)
  const submitted = ref(false)
  const formError = ref('')
  const fields = reactive({
    emergencyContactName: '',
    emergencyContactPhone: '',
    medicalNotes: '',
    additionalInfo: '',
    consent: false
  })
  const errors = reactive<Record<string, string>>({})

  function validate(): boolean {
    const e: Record<string, string> = {}
    if (!fields.emergencyContactName.trim()) e.ecn = 'Обязательно'
    if (!PHONE_RE.test(normalizePhone(fields.emergencyContactPhone))) e.ecp = '10–15 цифр, допускается ведущий +'
    if (!fields.consent) e.consent = 'Нужно согласие'
    Object.keys(errors).forEach((k) => delete errors[k])
    Object.assign(errors, e)
    return Object.keys(e).length === 0
  }

  function openModal() {
    open.value = true
    submitted.value = false
    formError.value = ''
  }

  function close() {
    open.value = false
  }

  async function submit() {
    if (!validate()) return
    submitting.value = true
    formError.value = ''
    try {
      await registrationsApi.create({
        eventId: eventId.value,
        emergencyContactName: fields.emergencyContactName.trim(),
        emergencyContactPhone: normalizePhone(fields.emergencyContactPhone),
        medicalNotes: fields.medicalNotes.trim() || undefined,
        additionalInfo: fields.additionalInfo.trim() || undefined
      })
      submitted.value = true
      onDone()
    } catch (e) {
      const s = errorStatus(e)
      formError.value = s === 409
        ? 'Вы уже записаны на это событие.'
        : (s === 400 || s === 422 ? errorMessage(e) : 'Не удалось отправить заявку. Попробуйте позже.')
    } finally {
      submitting.value = false
    }
  }

  return { open, submitting, submitted, formError, fields, errors, openModal, close, submit }
}