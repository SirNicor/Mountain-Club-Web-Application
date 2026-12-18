<script setup lang="ts">
import { onMounted, reactive, ref, watch } from 'vue'
import { RouterLink } from 'vue-router'
import { useMediaLibrary } from '@/composables/useMediaLibrary'
import { usePhotoUpload } from '@/composables/usePhotoUpload'
import { useReferencesStore } from '@/stores/references'
import { useUiStore } from '@/stores/ui'
import { adminAlbumsApi } from '@/api/adminAlbums'
import { eventsApi } from '@/api/events'
import { errorMessage } from '@/api/client'
import { formatDate } from '@/utils/format'
import { PHOTO_ACCEPT } from '@/constants/media'
import type { AlbumSortField, EventDto, SortDirection } from '@/api/types'

const refs = useReferencesStore()
const ui = useUiStore()
const lib = useMediaLibrary()
const tab = ref<'albums' | 'photos' | 'unassigned'>('albums')
const { albums, loading, failed, page, totalPages, search, eventTypeId, sortBy, direction, busyId, flat, flatLoading, unassigned, rangeLabel, load, loadFlat, togglePublish, remove } = lib

const uploadAlbumId = ref('0')
const upload = usePhotoUpload(async () => { await load() })
const { queue, rejected, busy: uploadBusy, serverError: uploadError, addFiles, remove: dropQueued, submit: submitUpload } = upload
const fileInput = ref<HTMLInputElement | null>(null)

const createOpen = ref(false)
const createBusy = ref(false)
const createError = ref<string | null>(null)
const events = ref<EventDto[]>([])
const create = reactive({ title: '', description: '', eventId: '0', isPublic: true })
async function openCreate() {
  createOpen.value = true
  createError.value = null
  if (!events.value.length) {
    try { const { data } = await eventsApi.list({ page: 1, pageSize: 50 }); events.value = data.items } catch { events.value = [] }
  }
}
async function submitCreate() {
  if (!create.title.trim()) { createError.value = 'Укажите название альбома'; return }
  createBusy.value = true; createError.value = null
  try {
    await adminAlbumsApi.create({
      title: create.title.trim(), description: create.description.trim(),
      eventId: Number(create.eventId) > 0 ? Number(create.eventId) : undefined, isPublic: create.isPublic
    })
    ui.toast('Альбом создан', 'info')
    createOpen.value = false
    create.title = ''; create.description = ''; create.eventId = '0'; create.isPublic = true
    await load()
  } catch (e) { createError.value = errorMessage(e) } finally { createBusy.value = false }
}
async function quickUpload() {
  const id = Number(uploadAlbumId.value)
  if (id <= 0) { ui.toast('Выберите альбом для загрузки', 'error'); return }
  await submitUpload(id)
}
watch(tab, (v) => { if (v === 'photos') void loadFlat(); else void load() })
watch([search, eventTypeId, sortBy, direction], () => { page.value = 1; void load() })
watch(page, () => { void load() })
watch(albums, (v) => { if (v && v.length && uploadAlbumId.value === '0') uploadAlbumId.value = String(v[0].id) })
onMounted(() => { void refs.loadAll(); void load() })
function setSort(v: string) { sortBy.value = Number(v) as AlbumSortField }
function flip() { direction.value = (direction.value === 0 ? 1 : 0) as SortDirection }
</script>
<template>
  <div>
    <div class="flex items-start justify-between gap-6">
      <div>
        <p class="text-[13px] text-muted">Управление / Медиа</p>
        <h1 class="mt-2 text-text">Медиатека клуба</h1>
        <p class="mt-2 text-sm text-muted">Фотоальбомы, обложки и отчёты. Связывайте материалы с завершёнными событиями.</p>
      </div>
      <button class="rounded-control bg-pine px-5 py-3 font-semibold text-white hover:bg-pine/90" @click="openCreate">Создать альбом ↗</button>
    </div>

    <div class="mt-6 flex gap-6 border-b border-black/10 text-sm">
      <button class="-mb-px border-b-2 pb-2" :class="tab === 'albums' ? 'border-pine font-medium text-pine' : 'border-transparent text-muted hover:text-text'" @click="tab = 'albums'">Альбомы · {{ lib.total.value }}</button>
      <button class="-mb-px border-b-2 pb-2" :class="tab === 'photos' ? 'border-pine font-medium text-pine' : 'border-transparent text-muted hover:text-text'" @click="tab = 'photos'">Все фотографии</button>
      <button class="-mb-px border-b-2 pb-2" :class="tab === 'unassigned' ? 'border-pine font-medium text-pine' : 'border-transparent text-muted hover:text-text'" @click="tab = 'unassigned'">Не распределены · {{ unassigned.length }}</button>
    </div>

    <div class="mt-6 grid grid-cols-[1fr_340px] items-start gap-6">
      <div>
        <div v-if="tab !== 'photos'" class="grid grid-cols-3 gap-4">
          <div>
            <label for="md-q" class="block text-sm font-medium text-text">Поиск</label>
            <input id="md-q" v-model="search" type="text" placeholder="Альбом или событие" class="mt-1 w-full rounded-control border border-black/10 bg-surface px-3 py-2 text-text" />
          </div>
          <div>
            <label for="md-dir" class="block text-sm font-medium text-text">Направление</label>
            <select id="md-dir" v-model="eventTypeId" class="mt-1 w-full rounded-control border border-black/10 bg-surface px-3 py-2 text-text">
              <option value="0">Все направления</option>
              <option v-for="t in refs.eventTypes" :key="t.id" :value="String(t.id)">{{ t.name }}</option>
            </select>
          </div>
          <div>
            <label for="md-sort" class="block text-sm font-medium text-text">Сортировка</label>
            <div class="mt-1 flex gap-2">
              <select id="md-sort" :value="String(sortBy)" class="w-full rounded-control border border-black/10 bg-surface px-3 py-2 text-text" @change="setSort(($event.target as HTMLSelectElement).value)">
                <option value="0">Новые сначала</option><option value="1">По названию</option>
                <option value="2">По числу фото</option><option value="3">По дате события</option>
              </select>
              <button class="rounded-control border border-black/10 px-3 py-2 text-sm text-text hover:bg-black/5" @click="flip">{{ direction === 0 ? '↑' : '↓' }}</button>
            </div>
          </div>
        </div>

        <div v-if="tab === 'photos'">
          <div v-if="flatLoading" class="mt-6 grid grid-cols-3 gap-4"><div v-for="i in 6" :key="i" class="h-40 animate-pulse rounded-card bg-black/5" /></div>
          <p v-else-if="!flat || flat.length === 0" class="mt-6 rounded-card border border-black/5 bg-surface px-5 py-10 text-center text-sm text-muted">Фотографий пока нет.</p>
          <div v-else class="mt-6 grid grid-cols-3 gap-4">
            <figure v-for="f in flat" :key="f.photo.id" class="overflow-hidden rounded-card border border-black/5 bg-band">
              <img :src="f.photo.thumbnailUrl || f.photo.fileUrl" :alt="f.photo.description || f.photo.fileName" class="h-36 w-full object-cover" loading="lazy" @error="$event.currentTarget.style.display = 'none'" />
              <figcaption class="px-3 py-2 text-[12px] text-muted">{{ f.albumTitle }} · {{ f.photo.fileName }}</figcaption>
            </figure>
          </div>
        </div>

        <div v-else>
          <div v-if="loading" class="mt-6 grid grid-cols-2 gap-6"><div v-for="i in 4" :key="i" class="h-64 animate-pulse rounded-card bg-black/5" /></div>
          <div v-else-if="failed" class="mt-6 rounded-card border border-black/5 bg-surface p-8 text-center">
            <p class="text-text">Не удалось загрузить альбомы.</p>
            <button class="mt-3 rounded-control bg-pine px-4 py-2 text-sm font-semibold text-white" @click="load()">Повторить</button>
          </div>
          <p v-else-if="tab === 'unassigned' && unassigned.length === 0" class="mt-6 rounded-card border border-black/5 bg-surface px-5 py-10 text-center text-sm text-muted">Все альбомы привязаны к событиям.</p>
          <p v-else-if="tab === 'albums' && (!albums || albums.length === 0)" class="mt-6 rounded-card border border-black/5 bg-surface px-5 py-10 text-center text-sm text-muted">Альбомов пока нет — создайте первый.</p>
          <div v-else class="mt-6 grid grid-cols-2 gap-6">
            <article v-for="a in (tab === 'unassigned' ? unassigned : albums)" :key="a.id" class="overflow-hidden rounded-card border border-black/5 bg-surface">
              <img v-if="a.coverPhotoUrl" :src="a.coverPhotoUrl" :alt="a.title" class="h-44 w-full object-cover" loading="lazy" />
              <div v-else class="flex h-44 items-center justify-center bg-gradient-to-br from-pine/20 via-band to-secondary/20 text-sm text-muted">без обложки</div>
              <div class="p-5">
                <h2 class="text-text">{{ a.title }}</h2>
                <p class="mt-1 text-[13px] text-muted">{{ a.photosCount }} фото · {{ formatDate(a.uploadDate) }}</p>
                <span class="mt-3 inline-block rounded-full px-3 py-1 text-[12px] font-medium" :class="a.isPublished ? 'bg-pine/10 text-pine' : 'bg-black/5 text-muted'">
                  {{ a.isPublished ? 'Опубликован' : 'Черновик' }}
                </span>
                <div class="mt-4 flex flex-wrap items-center gap-3">
                  <RouterLink :to="`/admin/media/${a.id}/edit`" class="text-sm font-medium text-pine underline-offset-4 hover:underline">Редактировать альбом ↗</RouterLink>
                  <button class="text-[13px] text-muted hover:text-text disabled:opacity-50" :disabled="busyId === a.id" @click="togglePublish(a)">{{ a.isPublished ? 'Снять' : 'Опубликовать' }}</button>
                  <button class="text-[13px] font-medium text-[#C62828] hover:underline disabled:opacity-50" :disabled="busyId === a.id" @click="remove(a)">Удалить</button>
                </div>
              </div>
            </article>
          </div>
          <div v-if="tab === 'albums' && albums && albums.length" class="mt-6 flex items-center justify-between text-sm text-muted">
            <span>{{ rangeLabel }}</span>
            <div class="flex gap-2">
              <button class="rounded-control border border-black/10 px-3 py-1 text-text hover:bg-black/5 disabled:opacity-50" :disabled="page <= 1" @click="page--">←</button>
              <span class="px-2 py-1">{{ page }} / {{ totalPages || 1 }}</span>
              <button class="rounded-control border border-black/10 px-3 py-1 text-text hover:bg-black/5 disabled:opacity-50" :disabled="page >= totalPages" @click="page++">→</button>
            </div>
          </div>
        </div>
      </div>

      <aside class="rounded-card border border-black/5 bg-band p-6">
        <h2 class="text-text">Добавить фотографии</h2>
        <div class="mt-4 rounded-card border-2 border-dashed border-pine/40 bg-surface p-6 text-center"
          @dragover.prevent @drop.prevent="addFiles($event.dataTransfer?.files)">
          <p class="text-sm text-text">Перетащите фото сюда</p>
          <p class="mt-1 text-[12px] text-muted">JPG, PNG · до 20 МБ на файл</p>
          <button class="mt-4 rounded-control border border-pine/30 px-4 py-2 text-sm font-medium text-pine hover:bg-pine/10" @click="fileInput?.click()">Выбрать файлы ↗</button>
          <input ref="fileInput" type="file" multiple :accept="PHOTO_ACCEPT" class="hidden" @change="addFiles(($event.target as HTMLInputElement).files); ($event.target as HTMLInputElement).value = ''" />
        </div>
        <ul v-if="rejected.length" class="mt-3 space-y-1">
          <li v-for="(r, i) in rejected" :key="i" class="text-[12px] text-[#C62828]">{{ r }}</li>
        </ul>
        <div v-if="queue.length" class="mt-4 grid grid-cols-3 gap-2">
          <figure v-for="q in queue" :key="q.key" class="relative overflow-hidden rounded-control border border-black/10">
            <img :src="q.url" :alt="q.file.name" class="h-20 w-full object-cover" />
            <button class="absolute right-1 top-1 rounded-full bg-black/60 px-2 text-[12px] text-white" aria-label="Убрать из очереди" @click="dropQueued(q.key)">✕</button>
          </figure>
        </div>
        <div class="mt-4">
          <label for="up-album" class="block text-sm font-medium text-text">Альбом</label>
          <select id="up-album" v-model="uploadAlbumId" class="mt-1 w-full rounded-control border border-black/10 bg-surface px-3 py-2 text-text">
            <option value="0" disabled>Выберите альбом</option>
            <option v-for="a in albums ?? []" :key="a.id" :value="String(a.id)">{{ a.title }}</option>
          </select>
        </div>
        <p class="mt-3 text-[12px] text-muted">После загрузки можно изменить порядок, подписи и выбрать обложку альбома.</p>
        <p v-if="uploadError" class="mt-2 text-[13px] text-[#C62828]">{{ uploadError }}</p>
        <button class="mt-4 w-full rounded-control bg-pine px-4 py-3 font-semibold text-white hover:bg-pine/90 disabled:opacity-60" :disabled="uploadBusy || !queue.length" @click="quickUpload">
          {{ uploadBusy ? 'Загрузка…' : 'Загрузить в альбом ↗' }}
        </button>
      </aside>
    </div>

    <div v-if="createOpen" class="fixed inset-0 z-50 flex items-center justify-center bg-black/40 p-6" role="dialog" aria-modal="true" @click.self="createOpen = false">
      <div class="w-full max-w-lg rounded-card bg-surface p-6 shadow-2xl">
        <h3 class="text-text">Новый альбом</h3>
        <div class="mt-4 space-y-4">
          <div><label for="ca-title" class="block text-sm font-medium text-text">Название *</label><input id="ca-title" v-model="create.title" type="text" class="mt-1 w-full rounded-control border border-black/10 bg-bg px-3 py-2 text-text" /></div>
          <div><label for="ca-desc" class="block text-sm font-medium text-text">Описание</label><textarea id="ca-desc" v-model="create.description" rows="3" class="mt-1 w-full rounded-control border border-black/10 bg-bg px-3 py-2 text-text" /></div>
          <div><label for="ca-event" class="block text-sm font-medium text-text">Связанное событие</label>
            <select id="ca-event" v-model="create.eventId" class="mt-1 w-full rounded-control border border-black/10 bg-bg px-3 py-2 text-text">
              <option value="0">Без события</option>
              <option v-for="e in events" :key="e.id" :value="String(e.id)">{{ e.title }}</option>
            </select>
          </div>
          <label class="flex items-center gap-2 text-sm text-text"><input v-model="create.isPublic" type="checkbox" class="h-4 w-4 accent-pine" /> Публичный альбом</label>
        </div>
        <p v-if="createError" class="mt-3 text-[13px] text-[#C62828]">{{ createError }}</p>
        <div class="mt-5 flex justify-end gap-3">
          <button class="rounded-control border border-black/10 px-4 py-2 text-sm text-text hover:bg-black/5" :disabled="createBusy" @click="createOpen = false">Отмена</button>
          <button class="rounded-control bg-pine px-4 py-2 text-sm font-semibold text-white hover:bg-pine/90 disabled:opacity-60" :disabled="createBusy" @click="submitCreate">{{ createBusy ? 'Создание…' : 'Создать альбом ↗' }}</button>
        </div>
      </div>
    </div>
  </div>
</template>