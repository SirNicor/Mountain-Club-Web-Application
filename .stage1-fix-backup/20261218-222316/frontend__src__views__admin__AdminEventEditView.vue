<script setup lang="ts">
import { computed, onBeforeUnmount, onMounted, ref } from 'vue'
import { onBeforeRouteLeave, RouterLink, useRoute, useRouter } from 'vue-router'
import { useEventEditor } from '@/composables/useEventEditor'
import { useReferencesStore } from '@/stores/references'
import { useAuthStore } from '@/stores/auth'
import { useUiStore } from '@/stores/ui'
import { formatDate, formatDateTime } from '@/utils/format'
import { difficultyColor } from '@/constants/ui'
import { INSTRUCTOR_SEED } from '@/api/mocks/instructors'
import { useEventCover } from '@/composables/useEventCover'
import EntityImageManager from '@/components/media/EntityImageManager.vue'

const route = useRoute()
const router = useRouter()
const refs = useReferencesStore()
const auth = useAuthStore()
const ui = useUiStore()

const eventId = computed(() => (route.params.id ? Number(route.params.id) : null))
const {
  mode, event, loading, loadFailed, saving, banner, errors, form, tagIds, dirty,
  load, submit, publish, unpublish, cancel, toggleTag
} = useEventEditor(eventId)
const {
  available: coverAvailable, loading: coverLoading, busy: coverBusy,
  error: coverError, selectedId: coverSelected, newTitle: coverNewTitle,
  cover: coverAlbum, link: linkCover, createAndLink: createCoverAlbum
} = useEventCover(eventId)

const justSaved = ref(false)
const cancelOpen = ref(false)
const cancelReason = ref('')
const cancelBusy = ref(false)

const instructorName = computed(() => {
  if (mode.value === 'edit' && event.value) {
    const id = event.value.instructorId
    return INSTRUCTOR_SEED.find((i) => i.id === id)?.name ?? `Инструктор #${id}`
  }
  const n = `${auth.user?.firstName ?? ''} ${auth.user?.lastName ?? ''}`.trim()
  return n || auth.user?.login || 'Текущий пользователь'
})
const statusLabel = computed(() => {
  if (!event.value) return 'Черновик'
  if (event.value.isCancelled) return 'Отменено'
  return event.value.isPublished ? 'Опубликовано' : 'Черновик'
})
const difficulty = computed(() =>
  event.value ? refs.difficulty(event.value.difficultyLevelId) : refs.difficulty(Number(form.difficultyLevelId)))

function toMinAttr(d: Date): string {
  const p = (n: number) => String(n).padStart(2, '0')
  return `-${p(d.getMonth() + 1)}-${p(d.getDate())}T${p(d.getHours())}:${p(d.getMinutes())}`
}
const minDateAttr = computed(() => (mode.value === 'new' || !event.value?.isPast ? toMinAttr(new Date()) : undefined))
async function save() {
  const ok = await submit()
  if (!ok) { ui.toast('Не удалось сохранить — черновик остался в форме', 'error'); return }
  justSaved.value = true
  ui.toast(mode.value === 'new' ? 'Событие создано' : 'Изменения сохранены', 'info')
  await router.push('/admin/events')
}
async function confirmCancel() {
  if (!cancelReason.value.trim()) return
  cancelBusy.value = true
  const ok = await cancel(cancelReason.value.trim())
  cancelBusy.value = false
  if (ok) { cancelOpen.value = false; cancelReason.value = '' }
}
const onBeforeUnload = (e: BeforeUnloadEvent) => {
  if (dirty.value && !justSaved.value) { e.preventDefault(); e.returnValue = '' }
}
onMounted(() => { void refs.loadAll(); window.addEventListener('beforeunload', onBeforeUnload) })
onBeforeUnmount(() => window.removeEventListener('beforeunload', onBeforeUnload))
onBeforeRouteLeave((_to, _from, next) => {
  if (dirty.value && !justSaved.value) next(window.confirm('Есть несохранённые изменения. Покинуть страницу?'))
  else next()
})
</script>
<template>
  <div>
    <div class="flex items-start justify-between gap-6">
      <div>
        <p class="text-[13px] text-muted"><RouterLink to="/admin/events" class="hover:text-pine">Управление</RouterLink> / События</p>
        <h1 class="mt-2 text-text">{{ mode === 'new' ? 'Создание события' : 'Редактирование события' }}</h1>
        <p class="mt-2 text-sm text-muted">
          <template v-if="mode === 'edit' && event">{{ refs.eventTypeName(event.eventTypeId) }} · {{ refs.difficulty(event.difficultyLevelId)?.name }} · {{ refs.locationName(event.locationId) }}</template>
          <template v-else>Заполните параметры — черновик сохраняется в форме до успешного ответа сервера.</template>
        </p>
      </div>
      <div class="text-right">
        <p class="text-[13px] text-muted">{{ formatDate(new Date().toISOString()) }} · Защищённая сессия</p>
        <button class="mt-3 rounded-control bg-pine px-5 py-3 font-semibold text-white hover:bg-pine/90 disabled:opacity-60" :disabled="saving" @click="save">
          {{ saving ? 'Сохранение…' : mode === 'new' ? 'Создать событие ↗' : 'Сохранить изменения ↗' }}
        </button>
      </div>
    </div>

    <div v-if="mode === 'edit' && event" class="mt-6 flex flex-wrap items-center justify-between gap-4 rounded-card border border-black/5 bg-surface px-5 py-4">
      <div class="flex flex-wrap items-center gap-3">
        <span class="rounded-full px-3 py-1 text-[13px] font-medium"
          :class="event.isCancelled ? 'bg-[#C62828]/10 text-[#C62828]' : event.isPublished ? 'bg-pine/10 text-pine' : 'bg-black/5 text-muted'">
          {{ statusLabel }}
        </span>
        <span class="text-sm text-muted">{{ event.currentParticipants }} подтверждённых участников из {{ event.maxParticipants }}</span>
      </div>
      <RouterLink :to="`/events/${event.id}`" class="rounded-control border border-pine/30 px-4 py-2 text-sm font-medium text-pine hover:bg-pine/10">Предпросмотр ↗</RouterLink>
    </div>

    <div v-if="loading" class="mt-8 space-y-4">
      <div class="h-10 animate-pulse rounded-card bg-black/5" />
      <div class="h-40 animate-pulse rounded-card bg-black/5" />
      <div class="h-64 animate-pulse rounded-card bg-black/5" />
    </div>
    <div v-else-if="loadFailed" class="mt-8 rounded-card border border-black/5 bg-surface p-8 text-center">
      <p class="text-text">Не удалось загрузить событие.</p>
      <button class="mt-3 rounded-control bg-pine px-4 py-2 text-sm font-semibold text-white" @click="load()">Повторить</button>
    </div>
    <div v-else class="mt-8 grid grid-cols-[1fr_340px] items-start gap-6">
      <div class="space-y-6">
        <p v-if="banner" class="rounded-card border border-[#C62828]/30 bg-[#C62828]/5 px-4 py-3 text-sm text-[#C62828]">{{ banner }}</p>

                <section v-if="mode === 'edit'" class="rounded-card border border-black/5 bg-band p-5">
          <h2 class="text-text">Обложка события</h2>
          <p class="mt-1 text-[12px] text-muted">Обложка — это обложка первого привязанного альбома. Фотографии и сама обложка настраиваются в редакторе альбома.</p>
          <div v-if="coverLoading" class="mt-3 h-24 animate-pulse rounded-card bg-black/5"></div>
          <template v-else>
            <div v-if="coverAlbum" class="mt-3 flex items-center gap-4">
              <img :src="coverAlbum.coverPhotoUrl" :alt="coverAlbum.title" class="h-20 w-32 rounded-control object-cover" />
              <div>
                <p class="text-sm font-medium text-text">{{ coverAlbum.title }}</p>
                <RouterLink :to="`/admin/media/${coverAlbum.id}/edit`" class="text-[13px] text-secondary underline-offset-4 hover:underline">Открыть альбом ↗</RouterLink>
              </div>
            </div>
            <p v-else class="mt-3 text-sm text-muted">Обложки пока нет: привяжите альбом с фотографиями или создайте новый.</p>
            <div class="mt-4 grid grid-cols-2 gap-4">
              <div>
                <label for="cv-link" class="block text-[12px] font-medium text-text">Привязать существующий альбом</label>
                <select id="cv-link" v-model="coverSelected" class="mt-1 w-full rounded-control border border-black/10 bg-surface px-3 py-2 text-sm text-text">
                  <option value="0" disabled>Выберите альбом</option>
                  <option v-for="a in coverAvailable" :key="a.id" :value="String(a.id)">{{ a.title }}</option>
                </select>
                <button class="mt-2 rounded-control border border-pine/30 px-3 py-1.5 text-[13px] font-medium text-pine hover:bg-pine/10 disabled:opacity-50"
                  :disabled="coverBusy || coverSelected === '0'" @click="linkCover()">Привязать</button>
              </div>
              <div>
                <label for="cv-new" class="block text-[12px] font-medium text-text">Новый альбом события</label>
                <input id="cv-new" v-model="coverNewTitle" type="text" placeholder="Название альбома" class="mt-1 w-full rounded-control border border-black/10 bg-surface px-3 py-2 text-sm text-text" />
                <button class="mt-2 rounded-control bg-pine px-3 py-1.5 text-[13px] font-semibold text-white hover:bg-pine/90 disabled:opacity-50"
                  :disabled="coverBusy || !coverNewTitle.trim()" @click="createCoverAlbum()">Создать и привязать</button>
              </div>
            </div>
            <p v-if="coverError" class="mt-2 text-[13px] text-[#C62828]">{{ coverError }}</p>
          </template>
        </section>
<div>
          <label for="f-title" class="block text-sm font-medium text-text">Название события *</label>
          <input id="f-title" v-model="form.title" type="text" placeholder="Карелия. Выше леса"
            class="mt-1 w-full rounded-control border border-black/10 bg-surface px-3 py-2 text-text" />
          <p v-if="errors.title" class="mt-1 text-[13px] text-[#C62828]">{{ errors.title }}</p>
        </div>

        <div>
          <label for="f-slug" class="block text-sm font-medium text-text">Адрес страницы</label>
          <input id="f-slug" :value="mode === 'edit' && event ? `/events/${event.id}` : 'будет присвоен после сохранения'" readonly
            class="mt-1 w-full rounded-control border border-black/5 bg-bg px-3 py-2 text-muted" />
        </div>

        <div>
          <label for="f-description" class="block text-sm font-medium text-text">Описание события *</label>
          <textarea id="f-description" v-model="form.description" rows="8" placeholder="Скалы, сосны и простор Ладоги…"
            class="mt-1 w-full rounded-control border border-black/10 bg-surface px-3 py-2 text-text" />
          <p class="mt-1 text-[12px] text-muted">Текст отображается на странице события абзацами.</p>
          <p v-if="errors.description" class="mt-1 text-[13px] text-[#C62828]">{{ errors.description }}</p>
        </div>

        <div>
          <label for="f-program" class="block text-sm font-medium text-text">Программа *</label>
          <textarea id="f-program" v-model="form.program" rows="4" placeholder="24 октября — выезд в 07:00, 12 км, лагерь и общий ужин."
            class="mt-1 w-full rounded-control border border-black/10 bg-surface px-3 py-2 text-text" />
          <p v-if="errors.program" class="mt-1 text-[13px] text-[#C62828]">{{ errors.program }}</p>
        </div>

        <div>
          <label for="f-preparation" class="block text-sm font-medium text-text">Подготовка к выезду *</label>
          <textarea id="f-preparation" v-model="form.preparation" rows="4" placeholder="Опишите, как подготовиться к выезду: одежда, обувь, продукты, обязанности в группе."
            class="mt-1 w-full rounded-control border border-black/10 bg-surface px-3 py-2 text-text" />
          <p v-if="errors.preparation" class="mt-1 text-[13px] text-[#C62828]">{{ errors.preparation }}</p>
        </div>

        <div>
          <label for="f-cancellation" class="block text-sm font-medium text-text">Политика отмены *</label>
          <textarea id="f-cancellation" v-model="form.cancellationPolicy" rows="3" placeholder="Руководитель может изменить маршрут из-за погоды."
            class="mt-1 w-full rounded-control border border-black/10 bg-surface px-3 py-2 text-text" />
          <p v-if="errors.cancellationPolicy" class="mt-1 text-[13px] text-[#C62828]">{{ errors.cancellationPolicy }}</p>
        </div>

                      </div>

      <aside class="rounded-card border border-black/5 bg-surface p-6">
        <h2 class="text-text">Параметры</h2>

        <div class="mt-4">
          <label for="f-type" class="block text-sm font-medium text-text">Тип *</label>
          <select id="f-type" v-model="form.eventTypeId" class="mt-1 w-full rounded-control border border-black/10 bg-bg px-3 py-2 text-text">
            <option value="0" disabled>Выберите тип</option>
            <option v-for="t in refs.eventTypes" :key="t.id" :value="String(t.id)">{{ t.name }}</option>
          </select>
          <p v-if="errors.eventTypeId" class="mt-1 text-[13px] text-[#C62828]">{{ errors.eventTypeId }}</p>
        </div>

        <div class="mt-4">
          <label for="f-difficulty" class="block text-sm font-medium text-text">Сложность *</label>
          <select id="f-difficulty" v-model="form.difficultyLevelId" class="mt-1 w-full rounded-control border border-black/10 bg-bg px-3 py-2 text-text">
            <option value="0" disabled>Выберите сложность</option>
            <option v-for="d in refs.difficultyLevels" :key="d.id" :value="String(d.id)">{{ d.name }}</option>
          </select>
          <p v-if="difficulty" class="mt-1 flex items-center gap-2 text-[12px] text-muted">
            <span class="h-2.5 w-2.5 rounded-full" :style="{ backgroundColor: difficultyColor(difficulty.colorCode, difficulty.code) }" />
            от {{ difficulty.minExperienceMonths }} мес. опыта
          </p>
          <p v-if="errors.difficultyLevelId" class="mt-1 text-[13px] text-[#C62828]">{{ errors.difficultyLevelId }}</p>
        </div>

        <div class="mt-4">
          <label for="f-location" class="block text-sm font-medium text-text">Локация *</label>
          <select id="f-location" v-model="form.locationId" class="mt-1 w-full rounded-control border border-black/10 bg-bg px-3 py-2 text-text">
            <option value="0" disabled>Выберите локацию</option>
            <option v-for="l in refs.locations" :key="l.id" :value="String(l.id)">{{ l.name }}</option>
          </select>
          <p v-if="errors.locationId" class="mt-1 text-[13px] text-[#C62828]">{{ errors.locationId }}</p>
        </div>

        <div class="mt-4">
          <label for="f-event-date" class="block text-sm font-medium text-text">Дата выезда *</label>
          <input id="f-event-date" v-model="form.eventDate" type="datetime-local" :min="minDateAttr" class="mt-1 w-full rounded-control border border-black/10 bg-bg px-3 py-2 text-text" />
          <p v-if="errors.eventDate" class="mt-1 text-[13px] text-[#C62828]">{{ errors.eventDate }}</p>
        </div>

        <div class="mt-4">
          <label for="f-end-date" class="block text-sm font-medium text-text">Дата возвращения *</label>
          <input id="f-end-date" v-model="form.endDate" type="datetime-local" :min="minDateAttr" class="mt-1 w-full rounded-control border border-black/10 bg-bg px-3 py-2 text-text" />
          <p v-if="errors.endDate" class="mt-1 text-[13px] text-[#C62828]">{{ errors.endDate }}</p>
        </div>

        <div class="mt-4">
          <label for="f-deadline" class="block text-sm font-medium text-text">Дедлайн регистрации *</label>
          <input id="f-deadline" v-model="form.registrationDeadline" type="datetime-local" :min="minDateAttr" class="mt-1 w-full rounded-control border border-black/10 bg-bg px-3 py-2 text-text" />
          <p v-if="errors.registrationDeadline" class="mt-1 text-[13px] text-[#C62828]">{{ errors.registrationDeadline }}</p>
        </div>

        <div class="mt-4">
          <label for="f-capacity" class="block text-sm font-medium text-text">Вместимость *</label>
          <input id="f-capacity" v-model="form.maxParticipants" type="number" min="1" step="1" placeholder="14" class="mt-1 w-full rounded-control border border-black/10 bg-bg px-3 py-2 text-text" />
          <p v-if="errors.maxParticipants" class="mt-1 text-[13px] text-[#C62828]">{{ errors.maxParticipants }}</p>
        </div>

        <div class="mt-4">
          <label for="f-price" class="block text-sm font-medium text-text">Стоимость, ₽</label>
          <input id="f-price" v-model="form.price" type="number" min="0" step="0.01" placeholder="4800" class="mt-1 w-full rounded-control border border-black/10 bg-bg px-3 py-2 text-text" />
          <p v-if="errors.price" class="mt-1 text-[13px] text-[#C62828]">{{ errors.price }}</p>
        </div>

        <div class="mt-4">
          <label for="f-instructor" class="block text-sm font-medium text-text">Организатор</label>
          <input id="f-instructor" :value="instructorName" readonly class="mt-1 w-full rounded-control border border-black/5 bg-bg px-3 py-2 text-muted" />
          <p class="mt-1 text-[12px] text-muted">Назначается сервером; в контракт не передаётся.</p>
        </div>

        <div class="mt-4">
          <p class="text-sm font-medium text-text">Теги</p>
          <div class="mt-2 flex flex-wrap gap-2">
            <button v-for="t in refs.tags" :key="t.id" type="button" @click="toggleTag(t.id)"
              class="rounded-full border px-3 py-1 text-[13px]"
              :class="tagIds.includes(t.id) ? 'border-pine bg-pine/10 text-pine' : 'border-black/10 text-muted hover:bg-black/5'">
              {{ t.name }}
            </button>
          </div>
          <p class="mt-1 text-[12px] text-muted">API не возвращает текущие теги события — выбранный набор заменяет теги при сохранении.</p>
          <p v-if="errors.tagIds" class="mt-1 text-[13px] text-[#C62828]">{{ errors.tagIds }}</p>
        </div>

        <div v-if="mode === 'edit' && event" class="mt-5 border-t border-black/5 pt-4">
          <p class="text-sm font-medium text-text">Статус</p>
          <span class="mt-1 inline-block rounded-full px-3 py-1 text-[13px] font-medium"
            :class="event.isCancelled ? 'bg-[#C62828]/10 text-[#C62828]' : event.isPublished ? 'bg-pine/10 text-pine' : 'bg-black/5 text-muted'">
            {{ statusLabel }}
          </span>
          <div class="mt-3 flex flex-wrap gap-2">
            <button v-if="!event.isPublished && !event.isCancelled" class="rounded-control border border-pine/30 px-3 py-1 text-[13px] font-medium text-pine hover:bg-pine/10" @click="publish()">Опубликовать</button>
            <button v-if="event.isPublished && !event.isCancelled" class="rounded-control border border-black/10 px-3 py-1 text-[13px] text-text hover:bg-black/5" @click="unpublish()">Снять с публикации</button>
            <button v-if="!event.isCancelled" class="rounded-control px-3 py-1 text-[13px] font-medium text-[#C62828] hover:bg-[#C62828]/10" @click="cancelOpen = true">Отменить событие…</button>
          </div>
          <p class="mt-3 text-[12px] text-muted">{{ event.isRegistrationOpen ? `Регистрация открыта до ${formatDateTime(event.registrationDeadline)}` : 'Регистрация закрыта' }}</p>
        </div>

        <button class="mt-5 w-full rounded-control bg-pine px-4 py-3 font-semibold text-white hover:bg-pine/90 disabled:opacity-60" :disabled="saving" @click="save">
          {{ saving ? 'Сохранение…' : mode === 'new' ? 'Создать событие ↗' : 'Сохранить ↗' }}
        </button>
      </aside>
    </div>

    
    <div v-if="cancelOpen" class="fixed inset-0 z-50 flex items-center justify-center bg-black/40 p-6" role="dialog" aria-modal="true" @click.self="cancelOpen = false">
      <div class="w-full max-w-md rounded-card bg-surface p-6 shadow-2xl">
        <h3 class="text-text">Отменить событие</h3>
        <p class="mt-1 text-sm text-muted">Укажите причину — она будет показана участникам.</p>
        <label for="cancel-reason" class="mt-4 block text-sm font-medium text-text">Причина отмены</label>
        <textarea id="cancel-reason" v-model="cancelReason" rows="3" class="mt-1 w-full rounded-control border border-black/10 bg-bg px-3 py-2 text-text" />
        <p v-if="banner" class="mt-2 text-[13px] text-[#C62828]">{{ banner }}</p>
        <div class="mt-4 flex justify-end gap-3">
          <button class="rounded-control border border-black/10 px-4 py-2 text-sm text-text hover:bg-black/5" :disabled="cancelBusy" @click="cancelOpen = false">Назад</button>
          <button class="rounded-control bg-[#C62828] px-4 py-2 text-sm font-semibold text-white hover:bg-[#C62828]/90 disabled:opacity-60" :disabled="cancelBusy || !cancelReason.trim()" @click="confirmCancel">
            {{ cancelBusy ? 'Отмена…' : 'Отменить событие' }}
          </button>
        </div>
      </div>
    </div>
  </div>
</template>