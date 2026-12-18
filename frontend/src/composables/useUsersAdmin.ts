import { computed, ref } from 'vue'
import { adminUsersApi } from '@/api/adminUsers'
import { errorMessage } from '@/api/client'
import { useUiStore } from '@/stores/ui'
import type { AdminUserDto, SortDirection, UserSortField } from '@/api/types'

export function useUsersAdmin() {
  const ui = useUiStore()
  const items = ref<AdminUserDto[] | null>(null)
  const loading = ref(false)
  const failed = ref(false)
  const page = ref(1)
  const pageSize = ref(12)
  const total = ref(0)
  const totalPages = ref(0)
  const search = ref('')
  const roleId = ref('0')
  const access = ref<'any' | 'active' | 'blocked'>('any')
  const sortBy = ref<UserSortField>(2)
  const direction = ref<SortDirection>(1)
  const busyId = ref<number | null>(null)

  async function load() {
    loading.value = true; failed.value = false; items.value = null
    try {
      const { data } = await adminUsersApi.list({
        page: page.value, pageSize: pageSize.value,
        search: search.value.trim() || undefined,
        roleId: Number(roleId.value) > 0 ? Number(roleId.value) : undefined,
        isBlocked: access.value === 'blocked' ? true : access.value === 'active' ? false : undefined,
        sortBy: sortBy.value, direction: direction.value
      })
      items.value = data.items; total.value = data.totalCount; totalPages.value = data.totalPages
    } catch { failed.value = true } finally { loading.value = false }
  }
  const rangeLabel = computed(() => {
    if (!items.value) return ''
    const from = (page.value - 1) * pageSize.value + 1
    return `${from}–${from + items.value.length - 1} из ${total.value} пользователей`
  })
  async function setBlocked(u: AdminUserDto, blocked: boolean) {
    busyId.value = u.id
    try {
      if (blocked) await adminUsersApi.block(u.id); else await adminUsersApi.unblock(u.id)
      ui.toast(blocked ? 'Пользователь заблокирован' : 'Пользователь разблокирован', 'info')
      await load()
    } catch (e) { ui.toast(errorMessage(e), 'error') } finally { busyId.value = null }
  }
  async function approve(u: AdminUserDto) {
    busyId.value = u.id
    try { await adminUsersApi.approve(u.id); ui.toast('Регистрация подтверждена', 'info'); await load() }
    catch (e) { ui.toast(errorMessage(e), 'error') } finally { busyId.value = null }
  }
  return { items, loading, failed, page, pageSize, total, totalPages, search, roleId, access, sortBy, direction, busyId, load, rangeLabel, setBlocked, approve }
}