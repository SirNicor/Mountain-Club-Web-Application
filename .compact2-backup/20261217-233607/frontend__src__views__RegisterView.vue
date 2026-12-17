<script setup lang="ts">
import { ref } from 'vue'
import { RouterLink } from 'vue-router'
import { useAuthStore } from '@/stores/auth'
import { errorFieldErrors, errorMessage, errorStatus } from '@/api/client'
import type { UserDto } from '@/api/types'
import AuthShell from '@/components/auth/AuthShell.vue'
import BaseInput from '@/components/ui/BaseInput.vue'
import BaseSelect from '@/components/ui/BaseSelect.vue'
import BaseCheckbox from '@/components/ui/BaseCheckbox.vue'
import BaseButton from '@/components/ui/BaseButton.vue'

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
const created = ref<UserDto | null>(null)

const normalizePhone = (v: string) => v.replace(/[^\d+]/g, '')
const PHONE_RE = /^\+?\d{10,15}$/

const SERVER_FIELD_MAP: Record<string, string> = {
  Login: 'login', Email: 'email', Phone: 'phone', Password: 'password',
  FirstName: 'firstName', LastName: 'lastName', Gender: 'gender',
  ExperienceMonths: 'experienceMonths', EmergencyContactName: 'ecn', EmergencyContactPhone: 'ecp'
}

function duplicateField(msg: string): 'login' | 'email' | 'phone' | null {
  const m = msg.toLowerCase()
  if (m.includes('email') || m.includes('почт')) return 'email'
  if (m.includes('phone') || m.includes('телефон')) return 'phone'
  if (m.includes('login') || m.includes('логин')) return 'login'
  return null
}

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
  if (form.value.experienceMonths !== '' && (!Number.isFinite(exp) || exp < 0)) e.experienceMonths = 'Неотрицательное число'
  if (!form.value.emergencyContactName.trim()) e.ecn = 'Обязательно'
  if (!PHONE_RE.test(normalizePhone(form.value.emergencyContactPhone))) e.ecp = '10–15 цифр, допускается ведущий +'
  if (!form.value.consent) e.consent = 'Нужно согласие'
  errors.value = e
  return Object.keys(e).length === 0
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
    created.value = user
  } catch (err) {
    const s = errorStatus(err)
    if (s === 409) {
      const msg = errorMessage(err)
      const field = duplicateField(msg)
      errors.value = field ? { [field]: msg, form: msg } : { form: msg }
    } else if (s === 400) {
      const next: Record<string, string> = {}
      const fe = errorFieldErrors(err)
      if (fe) {
        for (const [k, msgs] of Object.entries(fe)) {
          const key = SERVER_FIELD_MAP[k]
          if (key && msgs[0]) next[key] = msgs[0]
        }
      }
      next.form = errorMessage(err)
      errors.value = next
    } else {
      errors.value = { form: s !== null && s < 500 ? errorMessage(err) : 'Ошибка регистрации. Попробуйте позже.' }
    }
  } finally {
    submitting.value = false
  }
}
</script>
<template>
  <AuthShell eyebrow="Вне тропы · вместе дальше" title="Новые маршруты. Свои люди."
    sub="Личный кабинет — твои выезды, фотографии и важные новости клуба в одном месте." variant="karelia" :seed="6">
    <template v-if="created">
      <p class="text-xs uppercase tracking-[0.2em] text-pine">Первый шаг сделан</p>
      <h1 class="mt-3">Аккаунт создан — войдите</h1>
      <p class="mt-4 text-muted">Заявка принята, аккаунт «{{ created.login }}» зарегистрирован. Теперь войди с логином и паролем, чтобы записываться на события.</p>
      <p v-if="created.isBlocked" role="status" class="mt-4 rounded-control bg-[#C62828]/10 px-4 py-3 text-sm text-[#C62828]">
        Аккаунт заблокирован администратором: вход недоступен до снятия блокировки.
      </p>
      <p v-else-if="!created.isEmailConfirmed" role="status" class="mt-4 rounded-control bg-band px-4 py-3 text-sm text-pine">
        Email пока не подтверждён.
      </p>
      <RouterLink to="/login"
        class="mt-8 inline-flex h-12 items-center gap-2 rounded-control bg-pine px-6 font-semibold text-white shadow-lg transition-all hover:-translate-y-0.5 hover:bg-pineDeep hover:shadow-xl">
        Перейти ко входу <span aria-hidden="true">↗</span>
      </RouterLink>
    </template>

    <template v-else>
      <p class="text-xs uppercase tracking-[0.2em] text-pine">Первый шаг к приключению</p>
      <h1 class="mt-3">Присоединяйся</h1>
      <p class="mt-3 text-muted">Создай аккаунт, чтобы записываться на события и получать новости своих маршрутов.</p>
      <form class="mt-8 grid grid-cols-2 gap-4" novalidate @submit.prevent="submit">
        <p v-if="errors.form" role="alert" class="col-span-2 rounded-control bg-[#C62828]/10 px-3 py-2 text-sm text-[#C62828]">{{ errors.form }}</p>
        <BaseInput id="login" v-model="form.login" label="Логин" :error="errors.login" required autocomplete="username" />
        <BaseInput id="email" v-model="form.email" label="Электронная почта" type="email" :error="errors.email" required autocomplete="email" />
        <BaseInput id="phone" v-model="form.phone" label="Телефон" :error="errors.phone" required placeholder="+7 900 000-00-00" autocomplete="tel" />
        <BaseSelect id="gender" v-model="form.gender" label="Пол" :error="errors.gender"
          :options="[{ value: 'Male', label: 'Мужской' }, { value: 'Female', label: 'Женский' }]" />
        <BaseInput id="firstName" v-model="form.firstName" label="Имя" :error="errors.firstName" required autocomplete="given-name" />
        <BaseInput id="lastName" v-model="form.lastName" label="Фамилия" :error="errors.lastName" required autocomplete="family-name" />
        <BaseInput id="dob" v-model="form.dateOfBirth" label="Дата рождения" type="date" autocomplete="bday" />
        <BaseInput id="exp" v-model="form.experienceMonths" label="Опыт (месяцев)" type="number" :error="errors.experienceMonths" />
        <BaseInput id="password" v-model="form.password" label="Пароль" type="password" :error="errors.password" required autocomplete="new-password" />
        <BaseInput id="password2" v-model="form.password2" label="Повторите пароль" type="password" :error="errors.password2" required autocomplete="new-password" />
        <p class="col-span-2 -mt-2 text-xs text-pine">Надёжный пароль · не менее 8 символов</p>
        <BaseInput id="ecn" v-model="form.emergencyContactName" label="Экстренный контакт: имя" :error="errors.ecn" required />
        <BaseInput id="ecp" v-model="form.emergencyContactPhone" label="Экстренный контакт: телефон" :error="errors.ecp" required placeholder="+7 900 000-00-00" autocomplete="tel" />
        <div class="col-span-2">
          <BaseCheckbox id="consent" v-model="form.consent" label="Принимаю правила клуба и политику обработки персональных данных" />
          <p v-if="errors.consent" class="mt-1 text-sm text-[#C62828]">{{ errors.consent }}</p>
        </div>
        <div class="col-span-2">
          <BaseButton type="submit" size="lg" class="w-full" :disabled="submitting || !form.consent">
            {{ submitting ? 'Создаём аккаунт…' : 'Создать аккаунт' }} <span v-if="!submitting" aria-hidden="true">↗</span>
          </BaseButton>
        </div>
      </form>
      <p class="mt-6 text-sm text-muted">
        Уже с нами?
        <RouterLink to="/login" class="font-medium text-secondary underline-offset-4 hover:underline">Войти в личный кабинет ↗</RouterLink>
      </p>
    </template>
  </AuthShell>
</template>