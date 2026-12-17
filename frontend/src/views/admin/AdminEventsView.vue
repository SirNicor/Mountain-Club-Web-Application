<script setup lang="ts">
import { computed, onMounted, ref } from 'vue'
import { RouterLink } from 'vue-router'
import { useUiStore } from '@/stores/ui'
import { useAdminEvents } from '@/composables/useAdminEvents'
import { EventSortField, SortDirection, type EventDto } from '@/api/types'
import { formatDate } from '@/utils/format'
import BaseTable from '@/components/ui/BaseTable.vue'
import BaseInput from '@/components/ui/BaseInput.vue'
import BaseSelect from '@/components/ui/BaseSelect.vue'
import BaseButton from '@/components/ui/BaseButton.vue'
import BaseModal from '@/components/ui/BaseModal.vue'
import BaseTextarea from '@/components/ui/BaseTextarea.vue'
import BasePagination from '@/components/ui/BasePagination.vue'
import SortSelect from '@/components/ui/SortSelect.vue'
import SkeletonBlock from '@/components/ui/SkeletonBlock.vue'
import ErrorState from '@/components/ui/ErrorState.vue'

const ui = useUiStore()
const admin = useAdminEvents()
const { refs, items, totalCount, totalPages, failed, search, statusId, typeId, sortBy, direction, page, busyId } = admin

onMounted(() => { refs.loadAll(); admin.load() })

const columns = [
  { key: 'title', label: 'Событие' },
  { key: 'meta', label: 'Дата / тип' },
  { key: 'difficulty', label: 'Сложность' },
  { key: 'status', label: 'Статус' },
  { key: 'published', label: 'Публикация' },
  { key: 'seats', label: 'Места' },
  { key: 'actions', label: 'Действия' }
]
const statusOptions = computed(() => [
  { value: '', label: 'Все статусы' },
  ...[...refs.eventStatuses].sort((a, b) => a.displayOrder - b.displayOrder).map((s) => ({ value: String(s.id), label: s.name }))
])
const typeOptions = computed(() => [
  { value: '', label: 'Все типы' },
  ...refs.eventTypes.map((t) => ({ value: String(t.id), label: t.name }))
])
const sortOptions = [
  { value: String(EventSortField.EventDate), label: 'Дата выезда' },
  { value: String(EventSortField.Title), label: 'Название' },
  { value: String(EventSortField.Price), label: 'Цена' },
  { value: String(EventSortField.DifficultyLevel), label: 'Сложность' }
]

const modal = ref<{ type: 'cancel' | 'unpublish'; id: number; title: string } | null>(null)
const cancelReason = ref('')
const cancelReasonError = ref('')

function openCancel(row: EventDto) { modal.value = { type: 'cancel', id: row.id, title: row.title }; cancelReason.value = ''; cancelReasonError.value = '' }
function openUnpublish(row: EventDto) { modal.value = { type: 'unpublish', id: row.id, title: row.title } }
function close() { modal.value = null }

async function onPublish(row: EventDto) {
  const err = await admin.publish(row.id)
  ui.toast(err ?? `Событие «${row.title}» опубликовано`, err ? 'error' : 'success')
}
async function confirmModal() {
  if (!modal.value) return
  if (modal.value.type === 'cancel') {
    if (!cancelReason.value.trim()) { cancelReasonError.value = 'Укажите причину отмены'; return }
    const err = await admin.cancel(modal.value.id, cancelReason.value.trim())
    ui.toast(err ?? `Событие «${modal.value.title}» отменено`, err ? 'error' : 'success')
  } else {
    const err = await admin.unpublish(modal.value.id)
    ui.toast(err ?? `Событие «${modal.value.title}» снято с публикации`, err ? 'error' : 'success')
  }
  modal.value = null
}
</script>
<template>
  <div class="p-8">
    <div class="flex flex-wrap items-start justify-between gap-6">
      <div>
        <p class="text-sm text-muted">Управление / События</p>
        <h1 class="mt-3">Управление событиями</h1>
        <p class="mt-3 text-muted">Походы, соревнования и тренировки. Публикации и заявки участников.</p>
      </div>
      <RouterLink to="/admin/events/create"
        class="inline-flex h-11 items-center gap-2 rounded-control bg-pine px-5 font-semibold text-white shadow-lg transition-all hover:-translate-y-0.5 hover:bg-pineDeep">
        Создать событие <span aria-hidden="true">↗</span>
      </RouterLink>
    </div>

    <div class="mt-8 grid grid-cols-3 gap-4">
      <BaseInput id="ae-q" label="Поиск" placeholder="Название или организатор" :model-value="search"
        @update:model-value="(v: string) => { search = v; admin.touch(); admin.load() }" />
      <BaseSelect id="ae-status" label="Статус" :model-value="String(statusId ?? '')" :options="statusOptions"
        @update:model-value="(v: string) => { statusId = v ? Number(v) : null; admin.touch(); admin.load() }" />
      <BaseSelect id="ae-type" label="Тип события" :model-value="String(typeId ?? '')" :options="typeOptions"
        @update:model-value="(v: string) => { typeId = v ? Number(v) : null; admin.touch(); admin.load() }" />
    </div>

    <div class="mt-6 flex items-center justify-between gap-6">
      <p v-if="items" class="text-sm text-muted">{{ totalCount }} событий · страница {{ page }} из {{ totalPages }}</p>
      <SkeletonBlock v-else h="h-4" class="w-56" />
      <SortSelect id="ae-sort" :field="String(sortBy)" :direction="direction" :options="sortOptions"
        @update:field="(v: string) => { sortBy = Number(v) as EventSortField; admin.touch(); admin.load() }"
        @update:direction="(v: SortDirection) => { direction = v; admin.touch(); admin.load() }" />
    </div>

    <div class="mt-6">
      <div v-if="failed"><ErrorState message="Не удалось загрузить события" @retry="admin.load" /></div>
      <div v-else-if="!items" class="flex flex-col gap-3"><SkeletonBlock v-for="i in 6" :key="i" h="h-12" /></div>
      <BaseTable v-else :columns="columns" :rows="items as unknown as Record<string, unknown>[]">
        <template #cell-title="{ row }">
          <span class="font-semibold">{{ (row as unknown as EventDto).title }}</span>
        </template>
        <template #cell-meta="{ row }">
          <span class="text-sm text-muted">{{ formatDate((row as unknown as EventDto).eventDate) }} · {{ refs.eventTypeName((row as unknown as EventDto).eventTypeId) }}</span>
        </template>
        <template #cell-difficulty="{ row }">
          <span class="text-sm">{{ refs.difficulty((row as unknown as EventDto).difficultyLevelId)?.name ?? '—' }}</span>
        </template>
        <template #cell-status="{ row }">
          <span class="rounded-control bg-band px-2.5 py-0.5 text-xs font-medium text-pine">{{ refs.eventStatusName((row as unknown as EventDto).statusId) || '—' }}</span>
        </template>
        <template #cell-published="{ row }">
          <span v-if="(row as unknown as EventDto).isCancelled" class="text-xs font-medium text-[#C62828]">Отменено</span>
          <span v-else-if="(row as unknown as EventDto).isPublished" class="text-xs font-medium text-pine">Опубликовано</span>
          <span v-else class="text-xs text-muted">Черновик</span>
        </template>
        <template #cell-seats="{ row }">
          <span class="text-sm">{{ (row as unknown as EventDto).currentParticipants }} / {{ (row as unknown as EventDto).maxParticipants }}</span>
        </template>
        <template #cell-actions="{ row }">
          <div class="flex flex-wrap items-center gap-2">
            <RouterLink :to="`/admin/events/${(row as unknown as EventDto).id}/registrations`"
              class="rounded-control border border-pine/40 px-3 py-1 text-xs font-semibold text-pine hover:bg-pine/10">Заявки</RouterLink>
            <RouterLink :to="`/admin/events/${(row as unknown as EventDto).id}/edit`"
              class="rounded-control border border-muted/40 px-3 py-1 text-xs font-semibold text-text hover:bg-black/5">Изменить</RouterLink>
            <BaseButton v-if="!(row as unknown as EventDto).isPublished" size="sm" variant="ghost"
              :disabled="busyId === (row as unknown as EventDto).id" @click="onPublish(row as unknown as EventDto)">Опубликовать</BaseButton>
            <BaseButton v-else-if="!(row as unknown as EventDto).isCancelled" size="sm" variant="ghost"
              :disabled="busyId === (row as unknown as EventDto).id" @click="openUnpublish(row as unknown as EventDto)">Снять</BaseButton>
            <BaseButton v-if="!(row as unknown as EventDto).isCancelled" size="sm" variant="danger"
              :disabled="busyId === (row as unknown as EventDto).id" @click="openCancel(row as unknown as EventDto)">Отменить</BaseButton>
          </div>
        </template>
      </BaseTable>
    </div>

    <div class="mt-6 flex justify-end">
      <BasePagination :page="page" :total-pages="totalPages" @change="(p: number) => { admin.setPage(p); admin.load() }" />
    </div>

    <BaseModal :open="modal !== null" :title="modal?.type === 'cancel' ? 'Отмена события' : 'Снять с публикации'" @close="close">
      <form class="flex flex-col gap-4" novalidate @submit.prevent="confirmModal">
        <p class="text-sm text-muted">Событие: <span class="font-semibold text-text">{{ modal?.title }}</span></p>
        <template v-if="modal?.type === 'cancel'">
          <BaseTextarea id="cancel-reason" v-model="cancelReason" label="Причина отмены" :rows="3" :error="cancelReasonError" />
          <p class="text-xs text-muted">Причина будет показана участникам на странице события и в их заявках.</p>
        </template>
        <p v-else class="text-sm text-muted">Событие исчезнет с публичного сайта. Заявки участников сохранятся.</p>
        <div class="flex gap-3">
          <BaseButton type="submit" variant="danger">{{ modal?.type === 'cancel' ? 'Отменить событие' : 'Снять с публикации' }}</BaseButton>
          <BaseButton type="button" variant="ghost" @click="close">Вернуться</BaseButton>
        </div>
      </form>
    </BaseModal>
  </div>
</template>