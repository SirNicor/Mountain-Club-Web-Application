<script setup lang="ts">
import { computed, nextTick, onBeforeUnmount, onMounted, reactive, ref, watch } from 'vue'
import { useUsersAdmin } from '@/composables/useUsersAdmin'
import { useUserAccess } from '@/composables/useUserAccess'
import { useRbacMatrix } from '@/composables/useRbacMatrix'
import { useReferencesStore } from '@/stores/references'
import { useUiStore } from '@/stores/ui'
import { authApi } from '@/api/auth'
import { adminUsersApi } from '@/api/adminUsers'
import { errorMessage } from '@/api/client'
import { formatDate } from '@/utils/format'
import { ROLE_DESCRIPTIONS, adminSectionsForRole } from '@/constants/rbac'
import type { AdminUserDto, SortDirection, UserSortField } from '@/api/types'

const refs = useReferencesStore()
const ui = useUiStore()
const list = useUsersAdmin()
const matrix = useRbacMatrix()
const access = useUserAccess(async () => { await list.load() })
const tab = ref<'users' | 'matrix'>('users')

const { items, loading, failed, page, totalPages, search, roleId, access: accessFilter, sortBy, direction, busyId, load, rangeLabel, setBlocked, approve } = list
const { user: edited, saving: accessSaving, error: accessError, form: accessForm, roleIds, dirty: accessDirty, open: openAccess, close: closeAccess, toggleRole, save: saveAccess } = access
const { pages, activities, roleId: matrixRoleId, loading: matrixLoading, failed: matrixFailed, saving: matrixSaving, error: matrixError, dirty: matrixDirty, loadRole, toggle, has, save: saveMatrix } = matrix

const roleIdByCode = computed(() => Object.fromEntries(refs.roles.map((r) => [r.code, r.id])))
const statusOf = (u: AdminUserDto) => (u.isBlocked ? 'Заблокирован' : !u.isApproved ? 'Приглашён' : 'Активен')
const nameOf = (u: AdminUserDto) => `${u.firstName ?? ''} ${u.lastName ?? ''}`.trim() || u.login

const accessPanel = ref<HTMLElement | null>(null)
watch(edited, async (v) => {
  document.body.style.overflow = v ? 'hidden' : ''
  if (v) {
    await nextTick()
    accessPanel.value?.querySelector<HTMLInputElement>('input')?.focus()
  }
})
const onKeydown = (e: KeyboardEvent) => { if (e.key === 'Escape' && edited.value) closeAccess() }

const inviteOpen = ref(false)
const inviteBusy = ref(false)
const inviteError = ref<string | null>(null)
const invite = reactive({
  login: '', email: '', phone: '', password: '', firstName: '', lastName: '',
  gender: 'Male', experienceMonths: '0', emergencyContactName: '', emergencyContactPhone: '', roleId: '3'
})
async function submitInvite() {
  inviteError.value = null
  if (!invite.login.trim() || !invite.email.trim() || !invite.password || !invite.firstName.trim() || !invite.lastName.trim() || !invite.emergencyContactName.trim() || !invite.emergencyContactPhone.trim()) {
    inviteError.value = 'Заполните обязательные поля'
    return
  }
  inviteBusy.value = true
  try {
    const { data } = await authApi.register({
      login: invite.login.trim(), email: invite.email.trim(), phone: invite.phone.trim(),
      password: invite.password, firstName: invite.firstName.trim(), lastName: invite.lastName.trim(),
      gender: invite.gender, experienceMonths: Number(invite.experienceMonths) || 0,
      emergencyContactName: invite.emergencyContactName.trim(), emergencyContactPhone: invite.emergencyContactPhone.trim(),
      consentToPdProcessing: true
    })
    await adminUsersApi.approve(data.id)
    await adminUsersApi.setRoles(data.id, [Number(invite.roleId)])
    ui.toast('Пользователь приглашён и подтверждён', 'info')
    inviteOpen.value = false
    await load()
  } catch (e) { inviteError.value = errorMessage(e) } finally { inviteBusy.value = false }
}

watch(tab, (v) => {
  if (v === 'matrix') {
    if (!matrixRoleId.value && refs.roles.length) void loadRole(refs.roles[0].id)
    else if (matrixRoleId.value === null) void refs.loadAll().then(() => { if (refs.roles.length) void loadRole(refs.roles[0].id) })
  } else void load()
})
watch([search, roleId, accessFilter, sortBy, direction], () => { page.value = 1; void load() })
watch(page, () => { void load() })
onMounted(() => {
  void refs.loadAll(); void load()
  window.addEventListener('keydown', onKeydown)
})
onBeforeUnmount(() => {
  window.removeEventListener('keydown', onKeydown)
  document.body.style.overflow = ''
})
function setSort(v: string) { sortBy.value = Number(v) as UserSortField }
function flip() { direction.value = (direction.value === 0 ? 1 : 0) as SortDirection }
function confirmBlock(u: AdminUserDto) {
  if (window.confirm(`Заблокировать «${nameOf(u)}»? Пользователь потеряет доступ к сайту.`)) void setBlocked(u, true)
}
</script>
<template>
  <div>
    <div class="flex items-start justify-between gap-6">
      <div>
        <p class="text-[13px] text-muted">Управление / Пользователи</p>
        <h1 class="mt-2 text-text">Пользователи и доступ</h1>
        <p class="mt-2 text-sm text-muted">Участники клуба, организаторы и редакция. Управление доступом — только для администраторов.</p>
      </div>
      <button class="rounded-control bg-pine px-5 py-3 font-semibold text-white hover:bg-pine/90" @click="inviteOpen = true">Пригласить пользователя ↗</button>
    </div>

    <div class="mt-6 flex gap-6 border-b border-black/10 text-sm">
      <button class="-mb-px border-b-2 pb-2" :class="tab === 'users' ? 'border-pine font-medium text-pine' : 'border-transparent text-muted hover:text-text'" @click="tab = 'users'">Пользователи</button>
      <button class="-mb-px border-b-2 pb-2" :class="tab === 'matrix' ? 'border-pine font-medium text-pine' : 'border-transparent text-muted hover:text-text'" @click="tab = 'matrix'">Матрица прав</button>
    </div>

    <div v-if="tab === 'users'" class="mt-6">
      <div class="grid grid-cols-4 gap-4">
        <div>
          <label for="au-q" class="block text-sm font-medium text-text">Поиск</label>
          <input id="au-q" v-model="search" type="text" placeholder="Имя или электронная почта" class="mt-1 w-full rounded-control border border-black/10 bg-surface px-3 py-2 text-text" />
        </div>
        <div>
          <label for="au-role" class="block text-sm font-medium text-text">Роль</label>
          <select id="au-role" v-model="roleId" class="mt-1 w-full rounded-control border border-black/10 bg-surface px-3 py-2 text-text">
            <option value="0">Все роли</option>
            <option v-for="r in refs.roles" :key="r.id" :value="String(r.id)">{{ r.name }}</option>
          </select>
        </div>
        <div>
          <label for="au-access" class="block text-sm font-medium text-text">Доступ</label>
          <select id="au-access" v-model="accessFilter" class="mt-1 w-full rounded-control border border-black/10 bg-surface px-3 py-2 text-text">
            <option value="any">Активные и заблокированные</option>
            <option value="active">Активные</option>
            <option value="blocked">Заблокированные</option>
          </select>
        </div>
        <div>
          <label for="au-sort" class="block text-sm font-medium text-text">Сортировка</label>
          <div class="mt-1 flex gap-2">
            <select id="au-sort" :value="String(sortBy)" class="w-full rounded-control border border-black/10 bg-surface px-3 py-2 text-text" @change="setSort(($event.target as HTMLSelectElement).value)">
              <option value="0">По логину</option><option value="1">По почте</option>
              <option value="2">По дате регистрации</option><option value="3">По последнему входу</option>
            </select>
            <button class="rounded-control border border-black/10 px-3 py-2 text-sm text-text hover:bg-black/5" @click="flip">{{ direction === 0 ? '↑' : '↓' }}</button>
          </div>
        </div>
      </div>

      <details class="mt-6 rounded-card border border-black/5 bg-surface p-5">
        <summary class="cursor-pointer text-sm font-medium text-pine">Справка: чем занимается каждая роль</summary>
        <div class="mt-4 grid grid-cols-2 gap-4">
          <div v-for="r in refs.roles" :key="r.id" class="rounded-control border border-black/5 bg-bg p-4">
            <p class="font-semibold text-text">{{ r.name }}</p>
            <p class="mt-1 text-[13px] text-muted">{{ ROLE_DESCRIPTIONS[r.code] ?? 'Роль без описания.' }}</p>
            <p class="mt-2 text-[12px] text-pine">Разделы админки: {{ adminSectionsForRole(r.code).join(', ') || 'только публичный сайт' }}</p>
          </div>
        </div>
      </details>

      <div v-if="loading" class="mt-6 h-64 animate-pulse rounded-card bg-black/5" />
      <div v-else-if="failed" class="mt-6 rounded-card border border-black/5 bg-surface p-8 text-center">
        <p class="text-text">Не удалось загрузить пользователей.</p>
        <button class="mt-3 rounded-control bg-pine px-4 py-2 text-sm font-semibold text-white" @click="load()">Повторить</button>
      </div>
      <p v-else-if="!items || items.length === 0" class="mt-6 rounded-card border border-black/5 bg-surface px-5 py-10 text-center text-sm text-muted">Пользователи не найдены.</p>
      <table v-else class="mt-6 w-full text-sm">
        <thead>
          <tr class="bg-band text-left text-[12px] uppercase tracking-wide text-muted">
            <th class="px-4 py-3">Пользователь</th><th class="px-4 py-3">Почта</th><th class="px-4 py-3">Роль</th>
            <th class="px-4 py-3">Доступ</th><th class="px-4 py-3">Регистрация</th><th class="px-4 py-3">Действия</th>
          </tr>
        </thead>
        <tbody>
          <tr v-for="u in items" :key="u.id" class="border-t border-black/5">
            <td class="px-4 py-3">
              <p class="font-medium text-text">{{ nameOf(u) }}</p>
              <p class="text-[12px] text-muted">{{ u.login }}</p>
            </td>
            <td class="px-4 py-3 text-muted">{{ u.email }}</td>
            <td class="px-4 py-3 text-muted">{{ u.roles.map((c) => refs.roleName(c)).join(', ') || '—' }}</td>
            <td class="px-4 py-3">
              <span class="rounded-full px-3 py-1 text-[12px] font-medium"
                :class="u.isBlocked ? 'bg-[#C62828]/10 text-[#C62828]' : !u.isApproved ? 'bg-black/5 text-muted' : 'bg-pine/10 text-pine'">
                {{ statusOf(u) }}
              </span>
            </td>
            <td class="px-4 py-3 text-muted">{{ formatDate(u.createdAt) }}</td>
            <td class="px-4 py-3">
              <div class="flex flex-wrap gap-2">
                <button class="rounded-control border border-black/10 px-3 py-1 text-[13px] text-text hover:bg-black/5" @click="openAccess(u, roleIdByCode)">Изменить</button>
                <button v-if="!u.isApproved" class="rounded-control border border-pine/30 px-3 py-1 text-[13px] font-medium text-pine hover:bg-pine/10 disabled:opacity-50" :disabled="busyId === u.id" @click="approve(u)">Подтвердить</button>
                <button v-if="!u.isBlocked" class="rounded-control px-3 py-1 text-[13px] font-medium text-[#C62828] hover:bg-[#C62828]/10 disabled:opacity-50" :disabled="busyId === u.id" @click="confirmBlock(u)">Блок</button>
                <button v-else class="rounded-control border border-pine/30 px-3 py-1 text-[13px] font-medium text-pine hover:bg-pine/10 disabled:opacity-50" :disabled="busyId === u.id" @click="setBlocked(u, false)">Разблок</button>
              </div>
            </td>
          </tr>
        </tbody>
      </table>

      <div v-if="items && items.length" class="mt-4 flex items-center justify-between text-sm text-muted">
        <span>{{ rangeLabel }}</span>
        <div class="flex gap-2">
          <button class="rounded-control border border-black/10 px-3 py-1 text-text hover:bg-black/5 disabled:opacity-50" :disabled="page <= 1" @click="page--">←</button>
          <span class="px-2 py-1">{{ page }} / {{ totalPages || 1 }}</span>
          <button class="rounded-control border border-black/10 px-3 py-1 text-text hover:bg-black/5 disabled:opacity-50" :disabled="page >= totalPages" @click="page++">→</button>
        </div>
      </div>
    </div>

    <div v-else class="mt-6">
      <div class="flex items-end justify-between gap-4">
        <div>
          <label for="mx-role" class="block text-sm font-medium text-text">Роль</label>
          <select id="mx-role" :value="matrixRoleId ?? ''" class="mt-1 w-64 rounded-control border border-black/10 bg-surface px-3 py-2 text-text"
            @change="loadRole(Number(($event.target as HTMLSelectElement).value))">
            <option v-for="r in refs.roles" :key="r.id" :value="r.id">{{ r.name }}</option>
          </select>
        </div>
        <div class="flex items-center gap-3">
          <p v-if="matrixError" class="text-[13px] text-[#C62828]">{{ matrixError }}</p>
          <button class="rounded-control bg-pine px-4 py-2 text-sm font-semibold text-white hover:bg-pine/90 disabled:opacity-60" :disabled="matrixSaving || !matrixDirty" @click="saveMatrix()">
            {{ matrixSaving ? 'Сохранение…' : 'Сохранить матрицу ↗' }}
          </button>
        </div>
      </div>
      <div v-if="matrixLoading" class="mt-6 h-64 animate-pulse rounded-card bg-black/5" />
      <div v-else-if="matrixFailed" class="mt-6 rounded-card border border-black/5 bg-surface p-8 text-center">
        <p class="text-text">Не удалось загрузить матрицу прав.</p>
        <button class="mt-3 rounded-control bg-pine px-4 py-2 text-sm font-semibold text-white" @click="matrixRoleId && loadRole(matrixRoleId)">Повторить</button>
      </div>
      <div v-else class="mt-6 overflow-x-auto rounded-card border border-black/5 bg-surface">
        <table class="w-full text-[13px]">
          <thead>
            <tr class="bg-band text-left text-[12px] uppercase tracking-wide text-muted">
              <th class="px-4 py-3">Страница</th>
              <th v-for="a in activities" :key="a.id" class="px-3 py-3 text-center">{{ a.name }}</th>
            </tr>
          </thead>
          <tbody>
            <tr v-for="p in pages" :key="p.id" class="border-t border-black/5">
              <td class="px-4 py-2">
                <p class="font-medium text-text">{{ p.name }}</p>
                <p class="text-[12px] text-muted">{{ p.pageKey }}</p>
              </td>
              <td v-for="a in activities" :key="a.id" class="px-3 py-2 text-center">
                <input type="checkbox" class="h-4 w-4 accent-pine" :checked="has(p.pageKey, a.activityKey)"
                  :aria-label="`${p.name} — ${a.name}`" @change="toggle(p.pageKey, a.activityKey)" />
              </td>
            </tr>
          </tbody>
        </table>
      </div>
      <p class="mt-3 text-[12px] text-muted">Матрица строится из справочников страниц и активностей; сохранение отправляет набор прав роли целиком.</p>
    </div>

    <div v-if="edited" class="fixed inset-0 z-50 flex items-center justify-center bg-black/40 p-6" role="dialog" aria-modal="true" aria-labelledby="access-title" @click.self="closeAccess()">
      <div ref="accessPanel" class="max-h-[85vh] w-full max-w-3xl overflow-y-auto rounded-card bg-surface p-6 shadow-2xl">
        <div class="flex items-start justify-between gap-4">
          <div>
            <h3 id="access-title" class="text-text">Изменение доступа</h3>
            <p class="mt-1 font-medium text-text">{{ nameOf(edited) }}</p>
            <p class="text-sm text-muted">{{ edited.email }} · последний вход: {{ edited.lastLoginAt ? formatDate(edited.lastLoginAt) : '—' }}</p>
          </div>
          <button class="rounded-control px-3 py-1 text-sm text-muted hover:bg-black/5" aria-label="Закрыть" @click="closeAccess()">✕</button>
        </div>

        <div class="mt-5 grid grid-cols-3 gap-4">
          <div>
            <label for="ac-login" class="block text-sm font-medium text-text">Логин</label>
            <input id="ac-login" v-model="accessForm.login" type="text" class="mt-1 w-full rounded-control border border-black/10 bg-bg px-3 py-2 text-text" />
          </div>
          <div>
            <label for="ac-email" class="block text-sm font-medium text-text">Почта</label>
            <input id="ac-email" v-model="accessForm.email" type="text" class="mt-1 w-full rounded-control border border-black/10 bg-bg px-3 py-2 text-text" />
          </div>
          <div>
            <label for="ac-phone" class="block text-sm font-medium text-text">Телефон</label>
            <input id="ac-phone" v-model="accessForm.phone" type="text" class="mt-1 w-full rounded-control border border-black/10 bg-bg px-3 py-2 text-text" />
          </div>
        </div>

        <div class="mt-5">
          <label for="ac-access" class="block text-sm font-medium text-text">Доступ</label>
          <select id="ac-access" v-model="accessForm.access" class="mt-1 w-64 rounded-control border border-black/10 bg-bg px-3 py-2 text-text">
            <option value="active">Активен</option><option value="blocked">Заблокирован</option>
          </select>
        </div>

        <div class="mt-5">
          <p class="text-sm font-medium text-text">Роли и что они дают</p>
          <div class="mt-2 space-y-2">
            <label v-for="r in refs.roles" :key="r.id"
              class="flex cursor-pointer items-start gap-3 rounded-control border p-3 transition-colors"
              :class="roleIds.includes(r.id) ? 'border-pine bg-pine/5' : 'border-black/10 hover:bg-black/5'">
              <input type="checkbox" class="mt-1 h-4 w-4 accent-pine" :checked="roleIds.includes(r.id)" @change="toggleRole(r.id)" />
              <span>
                <span class="block font-medium text-text">{{ r.name }}</span>
                <span class="mt-0.5 block text-[13px] text-muted">{{ ROLE_DESCRIPTIONS[r.code] ?? 'Роль без описания.' }}</span>
                <span class="mt-1 block text-[12px] text-pine">Разделы админки: {{ adminSectionsForRole(r.code).join(', ') || 'только публичный сайт' }}</span>
              </span>
            </label>
          </div>
        </div>

        <p v-if="accessError" class="mt-4 text-[13px] text-[#C62828]">{{ accessError }}</p>
        <div class="mt-6 flex justify-end gap-3">
          <button class="rounded-control border border-black/10 px-4 py-2 text-sm text-text hover:bg-black/5" :disabled="accessSaving" @click="closeAccess()">Отмена</button>
          <button class="rounded-control bg-pine px-4 py-2 text-sm font-semibold text-white hover:bg-pine/90 disabled:opacity-60" :disabled="accessSaving || !accessDirty" @click="saveAccess()">
            {{ accessSaving ? 'Сохранение…' : 'Сохранить доступ ↗' }}
          </button>
        </div>
      </div>
    </div>

    <div v-if="inviteOpen" class="fixed inset-0 z-50 flex items-center justify-center bg-black/40 p-6" role="dialog" aria-modal="true" @click.self="inviteOpen = false">
      <div class="max-h-[85vh] w-full max-w-2xl overflow-y-auto rounded-card bg-surface p-6 shadow-2xl">
        <h3 class="text-text">Пригласить пользователя</h3>
        <div class="mt-4 grid grid-cols-2 gap-4">
          <div><label for="iv-login" class="block text-sm font-medium text-text">Логин *</label><input id="iv-login" v-model="invite.login" type="text" class="mt-1 w-full rounded-control border border-black/10 bg-bg px-3 py-2 text-text" /></div>
          <div><label for="iv-email" class="block text-sm font-medium text-text">Почта *</label><input id="iv-email" v-model="invite.email" type="text" class="mt-1 w-full rounded-control border border-black/10 bg-bg px-3 py-2 text-text" /></div>
          <div><label for="iv-phone" class="block text-sm font-medium text-text">Телефон</label><input id="iv-phone" v-model="invite.phone" type="text" class="mt-1 w-full rounded-control border border-black/10 bg-bg px-3 py-2 text-text" /></div>
          <div><label for="iv-pass" class="block text-sm font-medium text-text">Пароль *</label><input id="iv-pass" v-model="invite.password" type="text" class="mt-1 w-full rounded-control border border-black/10 bg-bg px-3 py-2 text-text" /></div>
          <div><label for="iv-fn" class="block text-sm font-medium text-text">Имя *</label><input id="iv-fn" v-model="invite.firstName" type="text" class="mt-1 w-full rounded-control border border-black/10 bg-bg px-3 py-2 text-text" /></div>
          <div><label for="iv-ln" class="block text-sm font-medium text-text">Фамилия *</label><input id="iv-ln" v-model="invite.lastName" type="text" class="mt-1 w-full rounded-control border border-black/10 bg-bg px-3 py-2 text-text" /></div>
          <div><label for="iv-gender" class="block text-sm font-medium text-text">Пол</label><select id="iv-gender" v-model="invite.gender" class="mt-1 w-full rounded-control border border-black/10 bg-bg px-3 py-2 text-text"><option>Male</option><option>Female</option></select></div>
          <div><label for="iv-exp" class="block text-sm font-medium text-text">Опыт, мес.</label><input id="iv-exp" v-model="invite.experienceMonths" type="number" min="0" class="mt-1 w-full rounded-control border border-black/10 bg-bg px-3 py-2 text-text" /></div>
          <div><label for="iv-ecn" class="block text-sm font-medium text-text">Экстренный контакт *</label><input id="iv-ecn" v-model="invite.emergencyContactName" type="text" class="mt-1 w-full rounded-control border border-black/10 bg-bg px-3 py-2 text-text" /></div>
          <div><label for="iv-ecp" class="block text-sm font-medium text-text">Телефон контакта *</label><input id="iv-ecp" v-model="invite.emergencyContactPhone" type="text" class="mt-1 w-full rounded-control border border-black/10 bg-bg px-3 py-2 text-text" /></div>
          <div><label for="iv-role" class="block text-sm font-medium text-text">Роль</label><select id="iv-role" v-model="invite.roleId" class="mt-1 w-full rounded-control border border-black/10 bg-bg px-3 py-2 text-text"><option v-for="r in refs.roles" :key="r.id" :value="String(r.id)">{{ r.name }}</option></select></div>
        </div>
        <p v-if="inviteError" class="mt-3 text-[13px] text-[#C62828]">{{ inviteError }}</p>
        <div class="mt-5 flex justify-end gap-3">
          <button class="rounded-control border border-black/10 px-4 py-2 text-sm text-text hover:bg-black/5" :disabled="inviteBusy" @click="inviteOpen = false">Отмена</button>
          <button class="rounded-control bg-pine px-4 py-2 text-sm font-semibold text-white hover:bg-pine/90 disabled:opacity-60" :disabled="inviteBusy" @click="submitInvite">{{ inviteBusy ? 'Создание…' : 'Пригласить ↗' }}</button>
        </div>
      </div>
    </div>
  </div>
</template>