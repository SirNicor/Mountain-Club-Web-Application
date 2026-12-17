<script setup lang="ts">
import { onMounted, ref } from 'vue'
import { RouterLink } from 'vue-router'
import { healthApi } from '@/api/health'
import { registrationsApi } from '@/api/registrations'
import { eventsApi } from '@/api/events'
import { errorStatus } from '@/api/client'
import { useAuthStore } from '@/stores/auth'
import type { EventDto, HealthDto } from '@/api/types'
import BaseCard from '@/components/ui/BaseCard.vue'
import BaseInput from '@/components/ui/BaseInput.vue'
import BaseTextarea from '@/components/ui/BaseTextarea.vue'
import BaseCheckbox from '@/components/ui/BaseCheckbox.vue'
import BaseButton from '@/components/ui/BaseButton.vue'
import BaseTable from '@/components/ui/BaseTable.vue'
import ErrorState from '@/components/ui/ErrorState.vue'
import SkeletonBlock from '@/components/ui/SkeletonBlock.vue'
import { formatDateTime } from '@/utils/format'

const auth = useAuthStore()
const health = ref<HealthDto | null>(null); const healthError = ref(false)
const events = ref<EventDto[] | null>(null); const eventsError = ref(false)
const ecn = ref(''); const ecp = ref(''); const mn = ref(''); const ai = ref('')
const consent = ref(false); const regResult = ref<string | null>(null); const sending = ref(false)

async function loadHealth() {
  healthError.value = false; health.value = null
  try { const { data } = await healthApi.get(); health.value = data } catch { healthError.value = true }
}
async function loadEvents() {
  eventsError.value = false; events.value = null
  try { const { data } = await eventsApi.list({ pageSize: 5 }); events.value = data.items } catch { eventsError.value = true }
}
onMounted(() => { loadHealth(); loadEvents() })

async function submitReg() {
  sending.value = true; regResult.value = null
  try {
    const { data } = await registrationsApi.create({
      eventId: 3,
      emergencyContactName: ecn.value,
      emergencyContactPhone: ecp.value,
      medicalNotes: mn.value || undefined,
      additionalInfo: ai.value || undefined
    })
    regResult.value = `201 Created: заявка #${data.id} «${data.eventTitle}», статус «${data.statusName}»`
  } catch (e) {
    const s = errorStatus(e)
    regResult.value = s === 409 ? '409 Conflict: дубликат заявки' : `Ошибка: ${s ?? 'network'}`
  } finally { sending.value = false }
}
</script>
<template>
  <div class="mx-auto max-w-4xl px-6 py-10">
    <h1 class="mb-6 text-[32px] font-bold">DEV · /dev/health</h1>
    <BaseCard class="mb-6">
      <h2 class="mb-3 text-[20px] font-semibold">REAL GET /health</h2>
      <ErrorState v-if="healthError" message="Backend недоступен" @retry="loadHealth" />
      <SkeletonBlock v-else-if="!health" h="h-16" />
      <pre v-else class="overflow-x-auto rounded-control bg-black/5 p-3 text-sm">{{ health }}</pre>
    </BaseCard>
    <BaseCard class="mb-6">
      <h2 class="mb-3 text-[20px] font-semibold">REAL POST /api/registrations (eventId = 3)</h2>
      <p v-if="!auth.accessToken" class="text-sm text-muted">
        Требуется вход: <RouterLink class="text-secondary underline" to="/login">/login</RouterLink>
      </p>
      <form v-else class="grid grid-cols-2 gap-4" novalidate @submit.prevent="submitReg">
        <BaseInput id="ecn" v-model="ecn" label="Экстренный контакт (имя)" required />
        <BaseInput id="ecp" v-model="ecp" label="Экстренный контакт (телефон)" required />
        <BaseTextarea id="mn" v-model="mn" label="Медицинские заметки" :rows="2" />
        <BaseTextarea id="ai" v-model="ai" label="Дополнительно" :rows="2" />
        <div class="col-span-2">
          <BaseCheckbox id="consent" v-model="consent" label="Согласен на обработку персональных данных (в запрос не передаётся)" />
        </div>
        <div class="col-span-2 flex items-center gap-4">
          <BaseButton type="submit" :disabled="!consent || !ecn || !ecp || sending">Отправить заявку</BaseButton>
          <span v-if="regResult" class="text-sm">{{ regResult }}</span>
        </div>
      </form>
    </BaseCard>
    <BaseCard>
      <h2 class="mb-3 text-[20px] font-semibold">REAL GET /api/events (первые 5)</h2>
      <ErrorState v-if="eventsError" @retry="loadEvents" />
      <SkeletonBlock v-else-if="!events" h="h-32" />
      <BaseTable v-else :columns="[{ key: 'id', label: 'ID' }, { key: 'title', label: 'Событие' }, { key: 'date', label: 'Дата' }, { key: 'state', label: 'Состояние' }]"
        :rows="events as unknown as Record<string, unknown>[]">
        <template #cell-date="{ row }">{{ formatDateTime((row as unknown as EventDto).eventDate) }}</template>
        <template #cell-state="{ row }">
          {{ (row as unknown as EventDto).isCancelled ? 'Отменено' : (row as unknown as EventDto).isPublished ? 'Опубликовано' : 'Черновик' }}
        </template>
      </BaseTable>
    </BaseCard>
  </div>
</template>