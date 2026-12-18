<script setup lang="ts">
import { computed, onMounted, ref } from 'vue'
import { RouterLink } from 'vue-router'
import { useUiStore } from '@/stores/ui'
import { useAdminRegistrations } from '@/composables/useAdminRegistrations'
import type { EventRegistrationDto } from '@/api/types'
import { formatDate, formatDateTime, formatMoney } from '@/utils/format'
import { paymentStatusLabel } from '@/constants/ui'
import BaseTable from '@/components/ui/BaseTable.vue'
import BaseSelect from '@/components/ui/BaseSelect.vue'
import BaseButton from '@/components/ui/BaseButton.vue'
import BaseModal from '@/components/ui/BaseModal.vue'
import BasePagination from '@/components/ui/BasePagination.vue'
import SkeletonBlock from '@/components/ui/SkeletonBlock.vue'
import ErrorState from '@/components/ui/ErrorState.vue'
import EmptyState from '@/components/ui/EmptyState.vue'

const props = defineProps<{ id: number }>()
const ui = useUiStore()
const eventId = computed(() => props.id)
const admin = useAdminRegistrations(eventId)
const { refs, event, regs, totalCount, totalPages, failed, statusId, page, busyId } = admin

onMounted(() => { refs.loadAll(); admin.loadEvent(); admin.load() })

const columns = [
  { key: 'user', label: 'Пользователь' },
  { key: 'date', label: 'Дата заявки' },
  { key: 'status', label: 'Статус' },
  { key: 'payment', label: 'Оплата' },
  { key: 'actions', label: 'Действия' }
]
const statusOptions = computed(() => [
  { value: '', label: 'Все статусы' },
  ...[...refs.registrationStatuses].sort((a, b) => a.displayOrder - b.displayOrder).map((s) => ({ value: String(s.id), label: s.name }))
])
const attendanceOptions = computed(() =>
  refs.registrationStatuses.filter((s) => s.code === 'Attended' || s.code === 'NoShow'))

const modal = ref<{ type: 'reject' | 'attend'; reg: EventRegistrationDto } | null>(null)
const attendCode = ref('')

function openReject(reg: EventRegistrationDto) { modal.value = { type: 'reject', reg }; }
function openAttend(reg: EventRegistrationDto) { modal.value = { type: 'attend', reg }; attendCode.value = '' }
function close() { modal.value = null }

async function onApprove(reg: EventRegistrationDto) {
  const err = await admin.approve(reg.id)
  ui.toast(err ?? `Заявка ${reg.userLogin} подтверждена`, err ? 'error' : 'success')
}
async function confirmModal() {
  if (!modal.value) return
  const reg = modal.value.reg
  if (modal.value.type === 'reject') {
    const err = await admin.reject(reg.id)
    ui.toast(err ?? `Заявка ${reg.userLogin} отклонена`, err ? 'error' : 'success')
  } else {
    if (!attendCode.value) return
    const err = await admin.attend(reg.id, attendCode.value)
    ui.toast(err ?? `Присутствие отмечено: ${reg.userLogin}`, err ? 'error' : 'success')
  }
  modal.value = null
}
</script>
<template>
  <div class="p-8">
    <p class="text-sm text-muted">Управление / События / Заявки</p>
    <div class="mt-3 flex flex-wrap items-start justify-between gap-6">
      <div>
        <h1>{{ event?.title ?? 'Заявки события' }}</h1>
        <p v-if="event" class="mt-3 text-muted">
          {{ formatDate(event.eventDate) }} · {{ event.currentParticipants }} / {{ event.maxParticipants }} мест ·
          <RouterLink :to="`/events/${event.id}`" class="text-secondary underline-offset-4 hover:underline">страница события ↗</RouterLink>
        </p>
      </div>
      <RouterLink to="/admin/events" class="inline-flex h-10 items-center gap-2 rounded-control border border-pine/40 px-4 text-sm font-semibold text-pine hover:bg-pine/10">
        К списку событий
      </RouterLink>
    </div>

    <div class="mt-8 max-w-xs">
      <BaseSelect id="ar-status" label="Статус заявки" :model-value="String(statusId ?? '')" :options="statusOptions"
        @update:model-value="(v: string) => { statusId = v ? Number(v) : null; admin.touch(); admin.load() }" />
    </div>

    <div class="mt-6">
      <div v-if="failed"><ErrorState message="Не удалось загрузить заявки" @retry="admin.load" /></div>
      <div v-else-if="!regs" class="flex flex-col gap-3"><SkeletonBlock v-for="i in 5" :key="i" h="h-12" /></div>
      <EmptyState v-else-if="regs.length === 0" title="Заявок нет" text="Пока никто не записался на это событие." />
      <BaseTable v-else :columns="columns" :rows="regs as unknown as Record<string, unknown>[]">
        <template #cell-user="{ row }">
          <span class="font-semibold">{{ (row as unknown as EventRegistrationDto).userLogin }}</span>
        </template>
        <template #cell-date="{ row }">
          <span class="text-sm text-muted">{{ formatDateTime((row as unknown as EventRegistrationDto).registrationDate) }}</span>
        </template>
        <template #cell-status="{ row }">
          <span class="rounded-control bg-band px-2.5 py-0.5 text-xs font-medium text-pine">
            {{ refs.registrationStatus((row as unknown as EventRegistrationDto).statusId)?.name ?? '—' }}
          </span>
        </template>
        <template #cell-payment="{ row }">
          <span class="text-sm">{{ formatMoney((row as unknown as EventRegistrationDto).paymentAmount) }} · {{ paymentStatusLabel((row as unknown as EventRegistrationDto).paymentStatus) }}</span>
        </template>
        <template #cell-actions="{ row }">
          <div class="flex flex-wrap items-center gap-2">
            <BaseButton size="sm" variant="ghost"
              :disabled="admin.codeOf(row as unknown as EventRegistrationDto) !== 'Pending' || busyId === (row as unknown as EventRegistrationDto).id"
              @click="onApprove(row as unknown as EventRegistrationDto)">Подтвердить</BaseButton>
            <BaseButton size="sm" variant="danger"
              :disabled="!['Pending', 'Confirmed'].includes(admin.codeOf(row as unknown as EventRegistrationDto)) || busyId === (row as unknown as EventRegistrationDto).id"
              @click="openReject(row as unknown as EventRegistrationDto)">Отклонить</BaseButton>
            <BaseButton size="sm" variant="ghost"
              :disabled="admin.codeOf(row as unknown as EventRegistrationDto) !== 'Confirmed' || busyId === (row as unknown as EventRegistrationDto).id"
              @click="openAttend(row as unknown as EventRegistrationDto)">Присутствие</BaseButton>
          </div>
        </template>
      </BaseTable>
    </div>

    <div class="mt-6 flex items-center justify-between gap-6">
      <p class="text-sm text-muted">{{ totalCount }} заявок</p>
      <BasePagination :page="page" :total-pages="totalPages" @change="(p: number) => { admin.setPage(p); admin.load() }" />
    </div>

    <BaseModal :open="modal !== null" :title="modal?.type === 'reject' ? 'Отклонить заявку' : 'Отметить присутствие'" @close="close">
      <form class="flex flex-col gap-4" novalidate @submit.prevent="confirmModal">
        <p class="text-sm text-muted">Заявка участника <span class="font-semibold text-text">{{ modal?.reg.userLogin }}</span> на «{{ modal?.reg.eventTitle }}».</p>
        <template v-if="modal?.type === 'reject'">
          <p class="text-sm text-muted">Заявка перейдёт в статус «Отклонена», место участника освободится. Действие необратимо.</p>
        </template>
        <template v-else>
          <div class="flex flex-col gap-2" role="radiogroup" aria-label="Результат участия">
            <button v-for="opt in attendanceOptions" :key="opt.code" type="button" role="radio" :aria-checked="attendCode === opt.code"
              class="rounded-control border px-4 py-3 text-left text-sm font-medium transition-colors"
              :class="attendCode === opt.code ? 'border-pine bg-band text-pine' : 'border-muted/40 hover:bg-black/5'"
              @click="attendCode = opt.code">{{ opt.name }}</button>
          </div>
        </template>
        <div class="flex gap-3">
          <BaseButton type="submit" variant="danger" :disabled="modal?.type === 'attend' && !attendCode">
            {{ modal?.type === 'reject' ? 'Отклонить заявку' : 'Сохранить отметку' }}
          </BaseButton>
          <BaseButton type="button" variant="ghost" @click="close">Вернуться</BaseButton>
        </div>
      </form>
    </BaseModal>
  </div>
</template>