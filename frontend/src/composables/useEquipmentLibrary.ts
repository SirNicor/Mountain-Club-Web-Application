import { computed, ref } from 'vue'
import { equipmentApi } from '@/api/equipment'
import type { EquipmentDto } from '@/api/types'

export type EquipmentSortKey = 'name' | 'category' | 'condition'
export const EQUIPMENT_PAGE_SIZE = 12

export function useEquipmentLibrary() {
  const all = ref<EquipmentDto[] | null>(null)
  const failed = ref(false)
  const search = ref('')
  const category = ref('')
  const condition = ref('')
  const sort = ref<EquipmentSortKey>('name')
  const desc = ref(false)
  const page = ref(1)

  async function load() {
    failed.value = false
    all.value = null
    try {
      const { data } = await equipmentApi.list({ pageSize: 50 })
      all.value = data.items
    } catch {
      failed.value = true
    }
  }

  const categories = computed(() =>
    Array.from(new Set((all.value ?? []).map((e) => e.category))).sort((a, b) => a.localeCompare(b, 'ru')))
  const conditions = computed(() =>
    Array.from(new Set((all.value ?? []).map((e) => e.condition))).sort((a, b) => a.localeCompare(b, 'ru')))

  const filtered = computed(() => {
    let list = all.value ?? []
    const q = search.value.trim().toLowerCase()
    if (q) list = list.filter((e) => e.name.toLowerCase().includes(q) || e.description.toLowerCase().includes(q))
    if (category.value) list = list.filter((e) => e.category === category.value)
    if (condition.value) list = list.filter((e) => e.condition === condition.value)
    const dir = desc.value ? -1 : 1
    return [...list].sort((a, b) => {
      if (sort.value === 'category') return dir * a.category.localeCompare(b.category, 'ru')
      if (sort.value === 'condition') return dir * a.condition.localeCompare(b.condition, 'ru')
      return dir * a.name.localeCompare(b.name, 'ru')
    })
  })

  const totalPages = computed(() => Math.max(1, Math.ceil(filtered.value.length / EQUIPMENT_PAGE_SIZE)))
  const safePage = computed(() => Math.min(page.value, totalPages.value))
  const paged = computed(() =>
    filtered.value.slice((safePage.value - 1) * EQUIPMENT_PAGE_SIZE, safePage.value * EQUIPMENT_PAGE_SIZE))
  const rangeFrom = computed(() => (filtered.value.length === 0 ? 0 : (safePage.value - 1) * EQUIPMENT_PAGE_SIZE + 1))
  const rangeTo = computed(() => Math.min(safePage.value * EQUIPMENT_PAGE_SIZE, filtered.value.length))

  const touch = () => { page.value = 1 }
  const setPage = (p: number) => { page.value = p }
  function reset() {
    search.value = ''; category.value = ''; condition.value = ''
    sort.value = 'name'; desc.value = false; page.value = 1
  }

  return { all, failed, search, category, condition, sort, desc, page,
    categories, conditions, filtered, totalPages, safePage, paged, rangeFrom, rangeTo, load, touch, setPage, reset }
}