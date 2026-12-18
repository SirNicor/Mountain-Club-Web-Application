import { computed, reactive, ref } from 'vue'
import { adminUsersApi } from '@/api/adminUsers'
import { errorMessage } from '@/api/client'
import { useUiStore } from '@/stores/ui'
import type { AdminUserDto } from '@/api/types'

export function useUserAccess(onSaved: () => Promise<void>) {
  const ui = useUiStore()
  const user = ref<AdminUserDto | null>(null)
  const saving = ref(false)
  const error = ref<string | null>(null)
  const form = reactive({ login: '', email: '', phone: '', access: 'active' as 'active' | 'blocked' })
  const roleIds = ref<number[]>([])
  let snapshot = ''
  const take = () => { snapshot = JSON.stringify({ form, roles: roleIds.value }) }
  const dirty = computed(() => JSON.stringify({ form, roles: roleIds.value }) !== snapshot)

  function open(u: AdminUserDto, roleIdByCode: Record<string, number>) {
    user.value = u
    form.login = u.login; form.email = u.email; form.phone = u.phone ?? ''
    form.access = u.isBlocked ? 'blocked' : 'active'
    roleIds.value = u.roles.map((c) => roleIdByCode[c]).filter((x) => typeof x === 'number')
    error.value = null
    take()
  }
  function close() { user.value = null }
  function toggleRole(id: number) {
    const i = roleIds.value.indexOf(id)
    if (i >= 0) roleIds.value.splice(i, 1); else roleIds.value.push(id)
  }
  async function save() {
    const u = user.value
    if (!u) return
    saving.value = true; error.value = null
    try {
      if (form.login !== u.login || form.email !== u.email || form.phone !== (u.phone ?? '')) {
        await adminUsersApi.update(u.id, { login: form.login.trim(), email: form.email.trim(), phone: form.phone.trim() })
      }
      await adminUsersApi.setRoles(u.id, [...roleIds.value])
      const wantBlocked = form.access === 'blocked'
      if (wantBlocked !== u.isBlocked) {
        if (wantBlocked) await adminUsersApi.block(u.id); else await adminUsersApi.unblock(u.id)
      }
      ui.toast('Доступ сохранён', 'info')
      await onSaved()
      close()
    } catch (e) { error.value = errorMessage(e) } finally { saving.value = false }
  }
  return { user, saving, error, form, roleIds, dirty, open, close, toggleRole, save }
}