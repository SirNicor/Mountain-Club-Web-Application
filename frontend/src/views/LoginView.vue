<script setup lang="ts">
import { ref } from 'vue'
import { useRoute, useRouter, RouterLink } from 'vue-router'
import { useAuthStore } from '@/stores/auth'
import { errorMessage, errorStatus } from '@/api/client'
import AuthShell from '@/components/auth/AuthShell.vue'
import BaseInput from '@/components/ui/BaseInput.vue'
import BaseButton from '@/components/ui/BaseButton.vue'

const auth = useAuthStore()
const router = useRouter()
const route = useRoute()
const loginOrEmail = ref('')
const password = ref('')
const errors = ref<{ loginOrEmail?: string; password?: string; form?: string }>({})
const submitting = ref(false)

function validate(): boolean {
  const e: { loginOrEmail?: string; password?: string } = {}
  if (!loginOrEmail.value.trim()) e.loginOrEmail = 'Укажите логин или email'
  if (!password.value) e.password = 'Укажите пароль'
  errors.value = e
  return Object.keys(e).length === 0
}

async function submit() {
  if (!validate()) return
  submitting.value = true
  try {
    await auth.login({ loginOrEmail: loginOrEmail.value.trim(), password: password.value })
    const target = typeof route.query.redirect === 'string' ? route.query.redirect : '/'
    await router.push(target)
  } catch (e) {
    const s = errorStatus(e)
    errors.value = { form: s !== null && s < 500 ? errorMessage(e) : 'Ошибка входа. Попробуйте позже.' }
  } finally {
    submitting.value = false
  }
}
</script>
<template>
  <AuthShell eyebrow="ГОРНЫЙ КЛУБ НПИ · вместе дальше" title="С возвращением в команду."
    sub="Личный кабинет — твои выезды, фотографии и важные новости клуба в одном месте." variant="team" :seed="9">
    <p class="text-xs uppercase tracking-[0.2em] text-pine">Личный кабинет</p>
    <h1 class="mt-3">Рады видеть тебя</h1>
    <p class="mt-3 text-muted">Войди, чтобы посмотреть заявки и планы на следующие выходные.</p>
    <form class="mt-8 flex flex-col gap-4" novalidate @submit.prevent="submit">
      <p v-if="errors.form" role="alert" class="rounded-control bg-[#C62828]/10 px-3 py-2 text-sm text-[#C62828]">{{ errors.form }}</p>
      <BaseInput id="login" v-model="loginOrEmail" label="Логин или email" :error="errors.loginOrEmail" required autocomplete="username" />
      <BaseInput id="password" v-model="password" label="Пароль" type="password" :error="errors.password" required autocomplete="current-password" />
      <BaseButton type="submit" size="lg" :disabled="submitting">
        {{ submitting ? 'Входим…' : 'Войти' }} <span v-if="!submitting" aria-hidden="true">↗</span>
      </BaseButton>
    </form>
    <p class="mt-6 text-sm text-muted">
      Пока нет аккаунта?
      <RouterLink to="/register" class="font-medium text-secondary underline-offset-4 hover:underline">Зарегистрироваться ↗</RouterLink>
    </p>
  </AuthShell>
</template>