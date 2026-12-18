import { computed, ref } from 'vue'
import { adminRbacApi } from '@/api/adminRbac'
import { errorMessage } from '@/api/client'
import { useUiStore } from '@/stores/ui'
import type { RbacActivityDto, RbacPageDto, RbacPermissionDto } from '@/api/types'

export function useRbacMatrix() {
  const ui = useUiStore()
  const pages = ref<RbacPageDto[]>([])
  const activities = ref<RbacActivityDto[]>([])
  const roleId = ref<number | null>(null)
  const granted = ref<Set<string>>(new Set())
  const loading = ref(false)
  const failed = ref(false)
  const saving = ref(false)
  const error = ref<string | null>(null)
  let snapshot = ''
  const key = (p: string, a: string) => `${p}|${a}`
  const take = () => { snapshot = Array.from(granted.value).sort().join(',') }
  const dirty = computed(() => Array.from(granted.value).sort().join(',') !== snapshot)

  async function loadBase() {
    const [p, a] = await Promise.all([adminRbacApi.pages(), adminRbacApi.activities()])
    pages.value = p.data; activities.value = a.data
  }
  async function loadRole(id: number) {
    roleId.value = id
    loading.value = true; failed.value = false; error.value = null
    try {
      if (!pages.value.length) await loadBase()
      const { data } = await adminRbacApi.rolePermissions(id)
      granted.value = new Set(data.permissions.map((x) => key(x.pageKey, x.activityKey)))
      take()
    } catch { failed.value = true } finally { loading.value = false }
  }
  function toggle(p: string, a: string) {
    const k = key(p, a)
    const next = new Set(granted.value)
    if (next.has(k)) next.delete(k); else next.add(k)
    granted.value = next
  }
  const has = (p: string, a: string) => granted.value.has(key(p, a))
  async function save() {
    if (roleId.value === null) return
    saving.value = true; error.value = null
    try {
      const permissions: RbacPermissionDto[] = Array.from(granted.value).map((k) => {
        const [pageKey, activityKey] = k.split('|')
        return { pageKey, activityKey }
      })
      await adminRbacApi.updateRolePermissions(roleId.value, permissions)
      take()
      ui.toast('Матрица прав сохранена', 'info')
    } catch (e) { error.value = errorMessage(e) } finally { saving.value = false }
  }
  return { pages, activities, roleId, loading, failed, saving, error, dirty, loadRole, toggle, has, save }
}