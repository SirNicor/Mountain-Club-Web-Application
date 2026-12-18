import { ref, watch, type Ref } from 'vue'
import { equipmentApi } from '@/api/equipment'
import { errorMessage } from '@/api/client'
import { useUiStore } from '@/stores/ui'
import type { EventEquipmentDto } from '@/api/types'

export function useEventEquipment(idRef: Ref<number | null>) {
  const ui = useUiStore()
  const items = ref<EventEquipmentDto[] | null>(null)
  const loading = ref(false)
  const failed = ref(false)
  const busy = ref(false)
  const modalOpen = ref(false)
  const modalMode = ref<'issue' | 'return'>('issue')
  const modalItem = ref<EventEquipmentDto | null>(null)
  const modalError = ref<string | null>(null)

  async function load() {
    failed.value = false
    if (idRef.value === null) { items.value = null; return }
    loading.value = true
    items.value = null
    try {
      const { data } = await equipmentApi.byEvent(idRef.value)
      items.value = data
    } catch { failed.value = true } finally { loading.value = false }
  }

  const remaining = (i: EventEquipmentDto) => i.issuedCount - i.returnedCount

  function open(item: EventEquipmentDto, mode: 'issue' | 'return') {
    modalItem.value = item
    modalMode.value = mode
    modalError.value = null
    modalOpen.value = true
  }
  function close() { modalOpen.value = false }

  async function confirm(count: number) {
    const item = modalItem.value
    if (!item || idRef.value === null) return
    busy.value = true
    modalError.value = null
    try {
      if (modalMode.value === 'issue') {
        await equipmentApi.issue({ eventId: idRef.value, equipmentId: item.equipmentId, count })
        ui.toast('Снаряжение выдано', 'info')
      } else {
        await equipmentApi.return({ eventId: idRef.value, equipmentId: item.equipmentId, count })
        ui.toast('Возврат принят', 'info')
      }
      modalOpen.value = false
      await load()
    } catch (e) { modalError.value = errorMessage(e) } finally { busy.value = false }
  }

  watch(idRef, () => { void load() }, { immediate: true })

  return { items, loading, failed, busy, modalOpen, modalMode, modalItem, modalError, load, remaining, open, close, confirm }
}