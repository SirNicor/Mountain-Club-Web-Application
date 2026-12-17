<script setup lang="ts">
import { computed, onMounted, ref, watch } from 'vue'
import { RouterLink, useRouter } from 'vue-router'
import { useAuthStore } from '@/stores/auth'
import { useUiStore } from '@/stores/ui'
import { useReferencesStore } from '@/stores/references'
import { useProfile } from '@/composables/useProfile'
import { useMyActivity, type ActivityRow } from '@/composables/useMyActivity'
import { useNotifications } from '@/composables/useNotifications'
import { errorMessage } from '@/api/client'
import { formatDate, formatDateTime } from '@/utils/format'
import SceneArt from '@/components/art/SceneArt.vue'
import BaseTabs from '@/components/ui/BaseTabs.vue'
import BaseButton from '@/components/ui/BaseButton.vue'
import BaseInput from '@/components/ui/BaseInput.vue'
import BaseSwitch from '@/components/ui/BaseSwitch.vue'
import ErrorState from '@/components/ui/ErrorState.vue'
import EmptyState from '@/components/ui/EmptyState.vue'
import SkeletonBlock from '@/components/ui/SkeletonBlock.vue'

const auth = useAuthStore()
const ui = useUiStore()
const refs = useReferencesStore()
const router = useRouter()
const profile = useProfile()
const activity = useMyActivity()
const notifs = useNotifications()

const tab = ref('events')
const period = ref<'upcoming' | 'past'>('upcoming')
const phone = ref('')
const phoneTouched = ref(false)
const formError = ref('')

watch(profile.profile, (p) => {
  if (p && !phoneTouched.value) {
    phone.value = p.phone ?? ''
  }
})

onMounted(() => {
  refs.loadAll()
  profile.load()
  activity.load()
  notifs.load()
  notifs.loadUnread()
})

const tabs = computed(() => [
  { key: 'events', label: 'Мои события' },
  { key: 'regs', label: 'Мои заявки' },
  { key: 'notifs', label: notifs.unread.value > 0 ? `Уведомления · ${notifs.unread.value}` : 'Уведомления' },
  { key: 'settings', label: 'Настройки' }
])
const periodTabs = computed(() => [
  { key: 'upcoming', label: `Предстоящие · ${activity.upcoming.value.length}` },
  { key: 'past', label: `Прошедшие · ${activity.past.value.length}` }
])
const periodRows = computed<ActivityRow[]>(() =>
  period.value === 'upcoming' ? activity.upcoming.value : activity.past.value)

const initials = computed(() => {
  const p = profile.profile.value
  const src = [p?.firstName, p?.lastName].filter(Boolean).join(' ') || p?.login || ''
  return src.split(' ').map((w) => w.charAt(0)).join('').slice(0, 2).toUpperCase() || '—'
})
const roleNames = computed(() => auth.roles.map((r) => refs.roleName(r)))
const sceneOf = (typeId: number) => {
  const code = refs.eventTypes.find((t) => t.id === typeId)?.code ?? ''
  if (code === 'Climb') return 'ridge'
  if (code === 'Training') return 'cliff'
  if (code === 'Competition') return 'map'
  if (code === 'Lecture') return 'backpack'
  return 'forest'
}

async function saveProfile() {
  formError.value = ''
  const p = profile.profile.value
  if (!p) {
    formError.value = 'Профиль ещё не загружен.'
    return
  }
  const err = await profile.save({
    login: p.login,
    email: p.email,
    phone: phone.value.trim()
  })
  if (err) formError.value = err
  else ui.toast('Телефон сохранён', 'success')
}

async function markRead(id: number) {
  try {
    await notifs.markRead(id)
  } catch (e) {
    ui.toast(errorMessage(e), 'error')
  }
}
async function markAll() {
  try {
    await notifs.markAll()
    ui.toast('Все уведомления прочитаны', 'success')
  } catch (e) {
    ui.toast(errorMessage(e), 'error')
  }
}
async function logout() {
  await auth.logout()
  ui.toast('Вы вышли из аккаунта', 'info')
  await router.push({ name: 'home' })
}
</script>
<template>
  <div class="mx-auto max-w-6xl px-6 py-8">
    <section class="flex flex-wrap items-start justify-between gap-6">
      <div class="flex items-center gap-5">
        <span class="flex h-16 w-16 items-center justify-center rounded-full bg-band text-lg font-semibold text-pine" aria-hidden="true">{{ initials }}</span>
        <div>
          <h1>Привет, {{ profile.profile.value?.firstName || profile.profile.value?.login || 'участник' }}!</h1>
          <p class="mt-2 text-sm text-muted">
            В клубе с {{ profile.profile.value ? new Date(profile.profile.value.createdAt).getFullYear() : '—' }} · {{ profile.profile.value?.email ?? '' }}
          </p>
          <div class="mt-3 flex flex-wrap gap-2">
            <span v-for="r in roleNames" :key="r" class="rounded-control bg-band px-3 py-1 text-xs font-medium text-pine">{{ r }}</span>
          </div>
        </div>
      </div>
      <BaseButton variant="ghost" @click="tab = 'settings'">Редактировать профиль <span aria-hidden="true">↗</span></BaseButton>
    </section>

    <div class="mt-8">
      <BaseTabs v-model="tab" :items="tabs" />
    </div>

    <section v-if="tab === 'events'" class="mt-8">
      <BaseTabs v-model="period" :items="periodTabs" />
      <div class="mt-6">
        <div v-if="activity.failed.value"><ErrorState message="Не удалось загрузить ваши события" @retry="activity.load" /></div>
        <div v-else-if="!activity.regs.value" class="flex flex-col gap-4">
          <SkeletonBlock v-for="i in 3" :key="i" h="h-24" />
        </div>
        <EmptyState v-else-if="periodRows.length === 0"
          :title="period === 'upcoming' ? 'Предстоящих событий нет' : 'Прошедших событий нет'"
          text="Запишитесь на маршрут в календаре — и он появится здесь.">
          <RouterLink to="/events" class="mt-4 inline-flex h-10 items-center gap-2 rounded-control border border-pine/40 px-4 text-sm font-semibold text-pine hover:bg-pine/10">К событиям ↗</RouterLink>
        </EmptyState>
        <div v-else class="flex flex-col gap-4">
          <article v-for="row in periodRows" :key="row.reg.id"
            class="flex items-center gap-5 rounded-card border border-black/5 bg-surface p-4 shadow-sm transition-shadow hover:shadow-md">
            <div class="h-16 w-24 shrink-0 overflow-hidden rounded-control">
              <SceneArt :variant="row.event ? sceneOf(row.event.eventTypeId) : 'forest'" :seed="row.reg.eventId" />
            </div>
            <div class="min-w-0 flex-1">
              <RouterLink :to="`/events/${row.reg.eventId}`" class="truncate font-semibold hover:text-pine">{{ row.reg.eventTitle }}</RouterLink>
              <p class="mt-1 text-sm text-muted">
                {{ row.event ? formatDate(row.event.eventDate) : formatDate(row.reg.registrationDate) }} · заявка от {{ formatDate(row.reg.registrationDate) }}
              </p>
            </div>
            <span class="shrink-0 rounded-control bg-band px-3 py-1 text-xs font-medium text-pine">
              {{ refs.registrationStatus(row.reg.statusId)?.name ?? row.reg.statusName }}
            </span>
          </article>
        </div>
      </div>
    </section>

    <section v-else-if="tab === 'regs'" class="mt-8">
      <div v-if="activity.failed.value"><ErrorState message="Не удалось загрузить заявки" @retry="activity.load" /></div>
      <div v-else-if="!activity.regs.value" class="flex flex-col gap-4">
        <SkeletonBlock v-for="i in 3" :key="i" h="h-16" />
      </div>
      <EmptyState v-else-if="activity.rows.value.length === 0" title="Заявок пока нет" text="Подайте первую заявку на странице события.">
        <RouterLink to="/events" class="mt-4 inline-flex h-10 items-center gap-2 rounded-control border border-pine/40 px-4 text-sm font-semibold text-pine hover:bg-pine/10">К событиям ↗</RouterLink>
      </EmptyState>
      <div v-else class="overflow-hidden rounded-card border border-black/5 bg-surface shadow-sm">
        <div v-for="(row, i) in activity.rows.value" :key="row.reg.id"
          class="flex flex-wrap items-center justify-between gap-3 px-5 py-4" :class="i > 0 ? 'border-t border-black/5' : ''">
          <div class="min-w-0">
            <RouterLink :to="`/events/${row.reg.eventId}`" class="font-semibold hover:text-pine">{{ row.reg.eventTitle }}</RouterLink>
            <p class="mt-1 text-sm text-muted">Заявка от {{ formatDateTime(row.reg.registrationDate) }}</p>
          </div>
          <span class="rounded-control bg-band px-3 py-1 text-xs font-medium text-pine">
            {{ refs.registrationStatus(row.reg.statusId)?.name ?? row.reg.statusName }}
          </span>
        </div>
      </div>
    </section>

    <section v-else-if="tab === 'notifs'" class="mt-8">
      <div class="flex flex-wrap items-center justify-between gap-4">
        <BaseSwitch id="unreadOnly" v-model="notifs.unreadOnly.value" label="Только непрочитанные" />
        <BaseButton variant="ghost" size="sm" @click="markAll">Отметить все прочитанными</BaseButton>
      </div>
      <div class="mt-6">
        <div v-if="notifs.failed.value"><ErrorState message="Не удалось загрузить уведомления" @retry="notifs.load" /></div>
        <div v-else-if="!notifs.items.value" class="flex flex-col gap-4">
          <SkeletonBlock v-for="i in 3" :key="i" h="h-20" />
        </div>
        <EmptyState v-else-if="notifs.visible.value.length === 0"
          :title="notifs.unreadOnly.value ? 'Непрочитанных нет' : 'Уведомлений пока нет'"
          text="Здесь появятся подтверждения заявок, новости маршрутов и фотоальбомы." />
        <div v-else class="flex flex-col gap-3">
          <article v-for="n in notifs.visible.value" :key="n.id"
            class="rounded-card border border-black/5 bg-surface p-4 shadow-sm" :class="n.isRead ? '' : 'border-l-4 border-l-pine'">
            <div class="flex items-start justify-between gap-4">
              <div>
                <p class="font-semibold">{{ n.title }}</p>
                <p class="mt-1 text-sm text-muted">{{ n.message }}</p>
                <p class="mt-2 text-xs text-muted">{{ formatDateTime(n.createdAt) }}</p>
                <RouterLink v-if="n.actionUrl" :to="n.actionUrl" class="mt-2 inline-block text-sm font-medium text-secondary underline-offset-4 hover:underline">Открыть ↗</RouterLink>
              </div>
              <BaseButton v-if="!n.isRead" variant="ghost" size="sm" @click="markRead(n.id)">Прочитано</BaseButton>
            </div>
          </article>
        </div>
      </div>
    </section>

    <section v-else class="mt-8 max-w-xl">
      <h2>Данные профиля</h2>
      <div v-if="profile.failed.value" class="mt-6"><ErrorState message="Не удалось загрузить профиль" @retry="profile.load" /></div>
      <form v-else class="mt-6 flex flex-col gap-4" novalidate @submit.prevent="saveProfile">
        <p v-if="formError" role="alert" class="rounded-control bg-[#C62828]/10 px-3 py-2 text-sm text-[#C62828]">{{ formError }}</p>
        <SkeletonBlock v-if="!profile.profile.value" h="h-40" />
        <template v-else>
          <BaseInput id="pf-login" :model-value="profile.profile.value.login" label="Логин" disabled />
          <BaseInput id="pf-email" :model-value="profile.profile.value.email" label="Email" type="email" disabled />
          <p class="-mt-2 text-xs text-muted">Логин и email меняет администратор клуба.</p>
          <BaseInput id="pf-firstname" :model-value="profile.profile.value.firstName ?? ''" label="Имя" disabled />
          <BaseInput id="pf-lastname" :model-value="profile.profile.value.lastName ?? ''" label="Фамилия" disabled />
          <p class="-mt-2 text-xs text-muted">Имя и фамилию меняет администратор клуба (они хранятся отдельно от учётной записи).</p>
          <BaseInput id="pf-phone" v-model="phone" label="Телефон" required placeholder="+7 900 000-00-00"
            @update:model-value="phoneTouched = true" />
          <BaseButton type="submit" :disabled="profile.saving.value">
            {{ profile.saving.value ? 'Сохраняем…' : 'Сохранить телефон' }}
          </BaseButton>
        </template>
      </form>
      <div class="mt-10 border-t border-muted/25 pt-6">
        <BaseButton variant="danger" @click="logout">Выйти из аккаунта</BaseButton>
      </div>
    </section>
  </div>
</template>