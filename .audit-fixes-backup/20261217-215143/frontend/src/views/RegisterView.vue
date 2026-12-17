<script setup lang="ts">
import { ref } from 'vue'
import { useRouter, RouterLink } from 'vue-router'
import { useAuthStore } from '@/stores/auth'
import { errorStatus, errorMessage } from '@/api/client'
import PageHeader from '@/components/ui/PageHeader.vue'
import BaseInput from '@/components/ui/BaseInput.vue'
import BaseSelect from '@/components/ui/BaseSelect.vue'
import BaseCheckbox from '@/components/ui/BaseCheckbox.vue'
import BaseButton from '@/components/ui/BaseButton.vue'
import BaseCard from '@/components/ui/BaseCard.vue'

const auth = useAuthStore(); const router = useRouter()
const form = ref({
  login: '', email: '', phone: '', password: '', password2: '',
  firstName: '', lastName: '', gender: 'Male',
  dateOfBirth: '', experienceMonths: 0,
  emergencyContactName: '', emergencyContactPhone: '',
  consent: false
})
const errors = ref<Record<string, string>>({})
const submitting = ref(false)

function validate(): boolean {
  const e: Record<string, string> = {}
  if (!form.value.login.trim()) e.login = 'Обязательно'
  if (!/.+@.+\..+/.test(form.value.email)) e.email = 'Некорректный email'
  if (!/^\+?\d[\d\s\-()]{6,}$/.test(form.value.phone)) e.phone = 'Некорректный телефон'
  if (form.value.password.length < 6) e.password = 'Минимум 6 символов'
  if (form.value.password !== form.value.password2) e.password2 = 'Пароли не совпадают'
  if (!form.value.firstName.trim()) e.firstName = 'Обязательно'
  if (!form.value.lastName.trim()) e.lastName = 'Обязательно'
  if (!form.value.gender) e.gender = 'Выберите пол'
  if (!form.value.emergencyContactName.trim()) e.ecn = 'Обязательно'
  if (!/^\+?\d[\d\s\-()]{6,}$/.test(form.value.emergencyContactPhone)) e.ecp = 'Некорректный телефон'
  if (!form.value.consent) e.consent = 'Нужно согласие'
  errors.value = e
  return Object.keys(e).length === 0
}

async function submit() {
  if (!validate()) return
  submitting.value = true
  try {
    await auth.register({
      login: form.value.login.trim(),
      email: form.value.email.trim(),
      phone: form.value.phone.trim(),
      password: form.value.password,
      firstName: form.value.firstName.trim(),
      lastName: form.value.lastName.trim(),
      gender: form.value.gender,
      dateOfBirth: form.value.dateOfBirth || undefined,
      experienceMonths: Number(form.value.experienceMonths) || 0,
      emergencyContactName: form.value.emergencyContactName.trim(),
      emergencyContactPhone: form.value.emergencyContactPhone.trim(),
      consentToPdProcessing: true
    })
    await router.push('/profile')
  } catch (err) {
    errors.value.form = errorStatus(err) ? errorMessage(err) : 'Ошибка регистрации'
  } finally { submitting.value = false }
}
</script>
<template>
  <div class="mx-auto max-w-3xl px-6 py-12">
    <PageHeader title="Регистрация в клубе" subtitle="После регистрации выполните вход — мы отправим токены." />
    <BaseCard>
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
        <BaseInput id="exp" v-model="form.experienceMonths" label="Опыт (месяцев)" type="number" />
        <BaseInput id="ecn" v-model="form.emergencyContactName" label="Экстренный контакт: имя" :error="errors.ecn" required />
        <BaseInput id="ecp" v-model="form.emergencyContactPhone" label="Экстренный контакт: телефон" :error="errors.ecp" required placeholder="+7 900 000-00-00" />
        <div class="col-span-2">
          <BaseCheckbox id="consent" v-model="form.consent"
            label="Согласен на обработку персональных данных" />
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