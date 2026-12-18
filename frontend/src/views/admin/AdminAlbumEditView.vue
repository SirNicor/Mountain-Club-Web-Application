<script setup lang="ts">
import { computed, onMounted, ref } from 'vue'
import { RouterLink, useRoute, useRouter } from 'vue-router'
import { useAlbumEditor } from '@/composables/useAlbumEditor'
import { usePhotoUpload } from '@/composables/usePhotoUpload'
import { eventsApi } from '@/api/events'
import { formatDate } from '@/utils/format'
import { PHOTO_ACCEPT } from '@/constants/media'
import type { EventDto } from '@/api/types'

const route = useRoute()
const router = useRouter()
const albumId = computed(() => Number(route.params.id))
const ed = useAlbumEditor(albumId.value)
const { album, photos, loading, failed, saving, error, meta, orderDirty, metaDirty, load, move, saveOrder, setCover, removePhoto, saveMeta, togglePublish, removeAlbum } = ed
const upload = usePhotoUpload(async () => { await load() })
const { queue, rejected, busy: uploadBusy, serverError: uploadError, addFiles, remove: dropQueued, submit: submitUpload } = upload
const fileInput = ref<HTMLInputElement | null>(null)
const events = ref<EventDto[]>([])
const dragIndex = ref<number | null>(null)

function onDrop(i: number) {
  if (dragIndex.value === null) return
  move(dragIndex.value, i)
  dragIndex.value = null
}
async function destroy() {
  const ok = await removeAlbum()
  if (ok) await router.push('/admin/media')
}
onMounted(async () => {
  void load()
  try { const { data } = await eventsApi.list({ page: 1, pageSize: 50 }); events.value = data.items } catch { events.value = [] }
})
</script>
<template>
  <div>
    <div class="flex items-start justify-between gap-6">
      <div>
        <p class="text-[13px] text-muted"><RouterLink to="/admin/media" class="hover:text-pine">Управление</RouterLink> / <RouterLink to="/admin/media" class="hover:text-pine">Медиа</RouterLink> / Альбом</p>
        <h1 class="mt-2 text-text">{{ album?.title ?? 'Альбом' }}</h1>
        <p class="mt-2 text-sm text-muted">{{ album ? `${album.photosCount} фото · загружен ${formatDate(album.uploadDate)}` : '' }}</p>
      </div>
      <div class="flex gap-2">
        <button v-if="album" class="rounded-control border border-pine/30 px-4 py-2 text-sm font-medium text-pine hover:bg-pine/10" @click="togglePublish">{{ album.isPublished ? 'Снять с публикации' : 'Опубликовать' }}</button>
        <button class="rounded-control px-4 py-2 text-sm font-medium text-[#C62828] hover:bg-[#C62828]/10" @click="destroy">Удалить альбом</button>
      </div>
    </div>

    <div v-if="loading" class="mt-8 h-64 animate-pulse rounded-card bg-black/5" />
    <div v-else-if="failed" class="mt-8 rounded-card border border-black/5 bg-surface p-8 text-center">
      <p class="text-text">Не удалось загрузить альбом.</p>
      <button class="mt-3 rounded-control bg-pine px-4 py-2 text-sm font-semibold text-white" @click="load()">Повторить</button>
    </div>
    <div v-else class="mt-8 grid grid-cols-[1fr_340px] items-start gap-6">
      <div>
        <p v-if="error" class="rounded-card border border-[#C62828]/30 bg-[#C62828]/5 px-4 py-3 text-sm text-[#C62828]">{{ error }}</p>
        <div class="mt-4 flex items-center justify-between">
          <h2 class="text-text">Фотографии</h2>
          <button class="rounded-control bg-pine px-4 py-2 text-sm font-semibold text-white hover:bg-pine/90 disabled:opacity-60" :disabled="saving || !orderDirty" @click="saveOrder">
            {{ saving ? 'Сохранение…' : 'Сохранить порядок ↗' }}
          </button>
        </div>
        <p class="mt-1 text-[12px] text-muted">Перетащите карточку на новое место или используйте стрелки; обложка помечается значком.</p>
        <p v-if="photos.length === 0" class="mt-4 rounded-card border border-black/5 bg-surface px-5 py-10 text-center text-sm text-muted">В альбоме пока нет фотографий — загрузите их справа.</p>
        <div v-else class="mt-4 grid grid-cols-3 gap-4">
          <figure v-for="(p, i) in photos" :key="p.id" draggable="true"
            class="cursor-grab overflow-hidden rounded-card border border-black/5 bg-surface active:cursor-grabbing"
            :class="dragIndex === i ? 'opacity-50' : ''"
            @dragstart="dragIndex = i" @dragover.prevent @drop.prevent="onDrop(i)" @dragend="dragIndex = null">
            <div class="relative">
              <img :src="p.thumbnailUrl || p.fileUrl" :alt="p.description || p.fileName" class="h-32 w-full object-cover" loading="lazy" />
              <span v-if="p.isCover" class="absolute left-2 top-2 rounded-full bg-pine px-2 py-0.5 text-[11px] font-semibold text-white">обложка</span>
            </div>
            <figcaption class="p-3">
              <p class="truncate text-[12px] text-muted">{{ p.fileName }}</p>
              <div class="mt-2 flex flex-wrap gap-1">
                <button class="rounded-control border border-black/10 px-2 py-0.5 text-[12px] text-text hover:bg-black/5" aria-label="Выше" @click="move(i, i - 1)">↑</button>
                <button class="rounded-control border border-black/10 px-2 py-0.5 text-[12px] text-text hover:bg-black/5" aria-label="Ниже" @click="move(i, i + 1)">↓</button>
                <button class="rounded-control border border-pine/30 px-2 py-0.5 text-[12px] font-medium text-pine hover:bg-pine/10" @click="setCover(p.id)">Обложка</button>
                <button class="rounded-control px-2 py-0.5 text-[12px] font-medium text-[#C62828] hover:bg-[#C62828]/10" @click="removePhoto(p.id)">Удалить</button>
              </div>
            </figcaption>
          </figure>
        </div>
      </div>

      <aside class="space-y-6">
        <section class="rounded-card border border-black/5 bg-surface p-6">
          <h2 class="text-text">Параметры альбома</h2>
          <div class="mt-4 space-y-4">
            <div><label for="ae-title" class="block text-sm font-medium text-text">Название</label><input id="ae-title" v-model="meta.title" type="text" class="mt-1 w-full rounded-control border border-black/10 bg-bg px-3 py-2 text-text" /></div>
            <div><label for="ae-desc" class="block text-sm font-medium text-text">Описание</label><textarea id="ae-desc" v-model="meta.description" rows="3" class="mt-1 w-full rounded-control border border-black/10 bg-bg px-3 py-2 text-text" /></div>
            <div><label for="ae-event" class="block text-sm font-medium text-text">Связанное событие</label>
              <select id="ae-event" v-model="meta.eventId" class="mt-1 w-full rounded-control border border-black/10 bg-bg px-3 py-2 text-text">
                <option value="0">Без события</option>
                <option v-for="e in events" :key="e.id" :value="String(e.id)">{{ e.title }}</option>
              </select>
            </div>
            <label class="flex items-center gap-2 text-sm text-text"><input v-model="meta.isPublic" type="checkbox" class="h-4 w-4 accent-pine" /> Публичный альбом</label>
          </div>
          <button class="mt-4 w-full rounded-control bg-pine px-4 py-2 text-sm font-semibold text-white hover:bg-pine/90 disabled:opacity-60" :disabled="saving || !metaDirty" @click="saveMeta">Сохранить альбом ↗</button>
        </section>

        <section class="rounded-card border border-black/5 bg-band p-6">
          <h2 class="text-text">Загрузить фотографии</h2>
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
          <p v-if="uploadError" class="mt-2 text-[13px] text-[#C62828]">{{ uploadError }}</p>
          <button class="mt-4 w-full rounded-control bg-pine px-4 py-3 font-semibold text-white hover:bg-pine/90 disabled:opacity-60" :disabled="uploadBusy || !queue.length" @click="submitUpload(albumId)">
            {{ uploadBusy ? 'Загрузка…' : 'Загрузить в альбом ↗' }}
          </button>
        </section>
      </aside>
    </div>
  </div>
</template>