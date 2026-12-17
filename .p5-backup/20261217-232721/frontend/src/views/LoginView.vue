<script setup lang="ts">
import { ref } from 'vue'
import { useRoute, useRouter, RouterLink } from 'vue-router'
import { useAuthStore } from '@/stores/auth'
import { errorStatus, errorMessage } from '@/api/client'
import PageHeader from '@/components/ui/PageHeader.vue'
import BaseInput from '@/components/ui/BaseInput.vue'
import BaseButton from '@/components/ui/BaseButton.vue'
import BaseCard from '@/components/ui/BaseCard.vue'
const auth = useAuthStore(); const router = useRouter(); const route = useRoute()
const loginOrEmail = ref(''); const password = ref('')
const errors = ref<{ loginOrEmail?: string; password?: string; form?: string }>({})
const submitting = ref(false)
function validate(): boolean {
  errors.value = {}
  if (!loginOrEmail.value.trim()) errors.value.loginOrEmail = 'Укажите логин или email'
  if (!password.value) errors.value.password = 'Укажите пароль'
  return Object.keys(errors.value).length === 0
}
async function submit() {
  if (!validate()) return
  submitting.value = true
  try {
    await auth.login({ loginOrEmail: loginOrEmail.value.trim(), password: password.value })
    const r = typeof route.query.redirect === 'string' ? route.query.redirect : '/profile'
    await router.push(r)
  } catch (e) {
    const s = errorStatus(e)
    errors.value.form = s !== null && s < 500 ? errorMessage(e) : 'Ошибка входа. Попробуйте позже.'
  } finally { submitting.value = false }
}
</script>
<template>
  <div class="mx-auto max-w-md px-6 py-16">
    <PageHeader title="Вход в клуб" />
    <BaseCard>
      <form class="flex flex-col gap-4" novalidate @submit.prevent="submit">
        <p v-if="errors.form" role="alert" class="rounded-control bg-[#C62828]/10 px-3 py-2 text-sm text-[#C62828]">{{ errors.form }}</p>
        <BaseInput id="login" v-model="loginOrEmail" label="Логин или email" :error="errors.loginOrEmail" required autocomplete="username" />
        <BaseInput id="password" v-model="password" label="Пароль" type="password" :error="errors.password" required autocomplete="current-password" />
        <BaseButton type="submit" size="lg" :disabled="submitting">{{ submitting ? 'Входим…' : 'Войти' }}</BaseButton>
        <p class="text-sm text-muted">
          Нет аккаунта? <RouterLink to="/register" class="text-secondary underline-offset-4 hover:underline">Зарегистрироваться</RouterLink>
        </p>
      </form>
    </BaseCard>
  </div>
</template>