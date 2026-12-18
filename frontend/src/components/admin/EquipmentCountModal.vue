<script setup lang="ts">
import { ref, watch } from 'vue'
import type { EventEquipmentDto } from '@/api/types'

const props = defineProps<{
  open: boolean
  mode: 'issue' | 'return'
  item: EventEquipmentDto | null
  busy: boolean
  error: string | null
}>()
const emit = defineEmits<{ (e: 'close'): void; (e: 'confirm', count: number): void }>()
const count = ref('1')
const localError = ref<string | null>(null)
watch(() => props.open, (v) => { if (v) { count.value = '1'; localError.value = null } })
function submit() {
  const n = Number(count.value)
  const max = props.mode === 'return' && props.item ? props.item.issuedCount - props.item.returnedCount : null
  if (!Number.isInteger(n) || n < 1) { localError.value = 'Целое число ≥ 1'; return }
  if (max !== null && n > max) { localError.value = `Не больше ${max} (выдано − возвращено)`; return }
  localError.value = null
  emit('confirm', n)
}
</script>
<template>
  <div v-if="open && item" class="fixed inset-0 z-50 flex items-center justify-center bg-black/40 p-6" role="dialog" aria-modal="true" @click.self="emit('close')">
    <div class="w-full max-w-md rounded-card bg-surface p-6 shadow-2xl">
      <h3 class="text-text">{{ mode === 'issue' ? 'Выдать снаряжение' : 'Принять возврат' }}</h3>
      <p class="mt-1 text-sm text-muted">{{ item.equipmentName }}</p>
      <p class="mt-1 text-[13px] text-muted">Требуется {{ item.requiredCount }} · выдано {{ item.issuedCount }} · возвращено {{ item.returnedCount }}</p>
      <label for="eq-count" class="mt-4 block text-sm font-medium text-text">Количество</label>
      <input id="eq-count" v-model="count" type="number" min="1" step="1"
        class="mt-1 w-full rounded-control border border-black/10 bg-bg px-3 py-2 text-text" />
      <p v-if="localError" class="mt-2 text-[13px] text-[#C62828]">{{ localError }}</p>
      <p v-if="error" class="mt-2 text-[13px] text-[#C62828]">{{ error }}</p>
      <div class="mt-5 flex justify-end gap-3">
        <button class="rounded-control border border-black/10 px-4 py-2 text-sm text-text hover:bg-black/5" :disabled="busy" @click="emit('close')">Отмена</button>
        <button class="rounded-control bg-pine px-4 py-2 text-sm font-semibold text-white hover:bg-pine/90 disabled:opacity-60" :disabled="busy" @click="submit">
          {{ busy ? 'Сохранение…' : mode === 'issue' ? 'Выдать' : 'Принять' }}
        </button>
      </div>
    </div>
  </div>
</template>