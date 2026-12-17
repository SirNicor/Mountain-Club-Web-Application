<script setup lang="ts">
import { ref } from 'vue'
import { RouterLink } from 'vue-router'
import { useAuthStore } from '@/stores/auth'
import { errorFieldErrors, errorMessage } from '@/api/client'
import PageHeader from '@/components/ui/PageHeader.vue'
import BaseInput from '@/components/ui/BaseInput.vue'
import BaseSelect from '@/components/ui/BaseSelect.vue'
import BaseCheckbox from '@/components/ui/BaseCheckbox.vue'
import BaseButton from '@/components/ui/BaseButton.vue'
import BaseCard from '@/components/ui/BaseCard.vue'

const auth = useAuthStore()
const form = ref({
  login: '', email: '', phone: '', password: '', password2: '',
  firstName: '', lastName: '', gender: 'Male',
  dateOfBirth: '', experienceMonths: '',
  emergencyContactName: '', emergencyContactPhone: '',
  consent: false
})
const errors = ref<Record<string, string>>({})
const submitting = ref(false)
const registeredLogin = ref<string | null>(null)

const normalizePhone = (v: string) => v.replace(/[^\d+]/g, '')
const PHONE_RE = /^\+?\d{10,15}$/

function validate(): boolean {
  const e: Record<string, string> = {}
  if (!form.value.login.trim()) e.login = 'Обязательно'
  if (!/.+@.+\..+/.test(form.value.email)) e.email = 'Некорректный email'
  if (!PHONE_RE.test(normalizePhone(form.value.phone))) e.phone = '10–15 цифр, допускается ведущий +'
  if (form.value.password.length < 8) e.password = 'Минимум 8 символов'
  if (form.value.password.length > 128) e.password = 'Максимум 128 символов'
  if (form.value.password !== form.value.password2) e.password2 = 'Пароли не совпадают'
  if (!form.value.firstName.trim()) e.firstName = 'Обязательно'
  if (!form.value.lastName.trim()) e.lastName = 'Обязательно'
  if (!form.value.gender) e.gender = 'Выберите пол'
  const exp = Number(form.value.experienceMonths)
  if (form.value.experienceMonths !== '' && (!Number.isFinite(exp) || exp < 0))
    e.experienceMonths = 'Неотрицательное число'
  if (!form.value.emergencyContactName.trim()) e.ecn = 'Обязательно'
  if (!PHONE_RE.test(normalizePhone(form.value.emergencyContactPhone))) e.ecp = '10–15 цифр, допускается ведущий +'
  if (!form.value.consent) e.consent = 'Нужно согласие'
  errors.value = e
  return Object.keys(e).length === 0
}

const SERVER_FIELD_MAP: Record<string, string> = {
  Login: 'login', Email: 'email', Phone: 'phone', Password: 'password',
  FirstName: 'firstName', LastName: 'lastName', Gender: 'gender',
  ExperienceMonths: 'experienceMonths', EmergencyContactName: 'ecn', EmergencyContactPhone: 'ecp'
}

async function submit() {
  if (!validate()) return
  submitting.value = true
  try {
    const user = await auth.register({
      login: form.value.login.trim(),
      email: form.value.email.trim(),
      phone: normalizePhone(form.value.phone),
      password: form.value.password,
      firstName: form.value.firstName.trim(),
      lastName: form.value.lastName.trim(),
      gender: form.value.gender,
      dateOfBirth: form.value.dateOfBirth || undefined,
      experienceMonths: Number(form.value.experienceMonths) || 0,
      emergencyContactName: form.value.emergencyContactName.trim(),
      emergencyContactPhone: normalizePhone(form.value.emergencyContactPhone),
      consentToPdProcessing: true
    })
    registeredLogin.value = user.login
  } catch (err) {
    const fieldErrors = errorFieldErrors(err)
    if (fieldErrors) {
      for (const [k, msgs] of Object.entries(fieldErrors)) {
        const key = SERVER_FIELD_MAP[k]
        if (key && msgs[0]) errors.value[key] = msgs[0]
      }
    }
    errors.value.form = errorMessage(err)
  } finally {
    submitting.value = false
  }
}
</script>
<template>
  <div class="mx-auto max-w-3xl px-6 py-12">
    <PageHeader title="Регистрация в клубе" subtitle="Администратор подтвердит заявку — после этого вы сможете войти." />
    <BaseCard v-if="registeredLogin">
      <div class="flex flex-col items-start gap-4">
        <h3>Заявка принята</h3>
        <p>Аккаунт «{{ registeredLogin }}» создан. Вход станет доступен после подтверждения администратором клуба.</p>
        <RouterLink to="/login" class="text-secondary underline-offset-4 hover:underline">Перейти ко входу</RouterLink>
      </div>
    </BaseCard>
    <BaseCard v-else>
      <form class="grid grid-cols-2 gap-4" novalidate @submit.prevent="submit">
        <p v-if="errors.form" role="alert" class="col-span-2 rounded-control bg-[#C62828]/10 px-3 py-2 text-sm text-[#C62828]">{{ errors.form }}</p>
        <BaseInput id="login" v-model="form.login" label="Логин" :error="errors.login" required />
        <BaseInput id="email" v-model="form.email" label="Email" type="email" :error="errors.email" required />
        <BaseInput id="phone" v-model="form.phone" label="Телефон" :error="errors.phone" required placeholder="+7 900 000-00-00" />
        <BaseSelect id="gender" v-model="form.gender" label="Пол" :error="errors.gender"
          :options="[{ value: 'Male', label: 'Мужской' }, { value: 'Female', label: 'Женский' }]" />
        <BaseInput id="password" v-model="form.password" label="Пароль" type="password" :error="errors.password" required autocomplete="new-password" />
        <BaseInput id="password2" v-model="form.password2" label="Пароль ещё раз" type="password" :error="errors.password2" required autocomplete="new-password" />
        <BaseInput id="firstName" v-model="form.firstName" label="Имя" :error="errors.firstName" required />
        <BaseInput id="lastName" v-model="form.lastName" label="Фамилия" :error="errors.lastName" required />
        <BaseInput id="dob" v-model="form.dateOfBirth" label="Дата рождения" type="date" />
        <BaseInput id="exp" v-model="form.experienceMonths" label="Опыт (месяцев)" type="number" :error="errors.experienceMonths" />
        <BaseInput id="ecn" v-model="form.emergencyContactName" label="Экстренный контакт: имя" :error="errors.ecn" required />
        <BaseInput id="ecp" v-model="form.emergencyContactPhone" label="Экстренный контакт: телефон" :error="errors.ecp" required placeholder="+7 900 000-00-00" />
        <div class="col-span-2">
          <BaseCheckbox id="consent" v-model="form.consent" label="Согласен на обработку персональных данных" />
          <p v-if="errors.consent" class="mt-1 text-sm text-[#C62828]">{{ errors.consent }}</p>
        </div>
        <div class="col-span-2 flex items-center gap-4">
          <BaseButton type="submit" size="lg" :disabled="submitting || !form.consent">
            {{ submitting ? 'Регистрируем…' : 'Зарегистрироваться' }}
          </BaseButton>
          <p class="text-sm text-muted">
            Уже есть аккаунт? <RouterLink to="/login" class="text-secondary underline-offset-4 hover:underline">Войти</RouterLink>
          </p>
        </div>
      </form>
    </BaseCard>
  </div>
</template>