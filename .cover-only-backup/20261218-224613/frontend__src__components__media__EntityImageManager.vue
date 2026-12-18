<script setup lang="ts">
import { computed, ref } from 'vue'
import { useEntityImages, type EntityKind } from '@/composables/useEntityImages'
import BaseButton from '@/components/ui/BaseButton.vue'
import BaseModal from '@/components/ui/BaseModal.vue'
import SkeletonBlock from '@/components/ui/SkeletonBlock.vue'

const props = defineProps<{ kind: EntityKind; entityId: number }>()
const idRef = computed(() => props.entityId)
const img = useEntityImages(props.kind, idRef)
const description = ref('')
const pendingDelete = ref<number | null>(null)
const fileInput = ref<HTMLInputElement | null>(null)

async function onFiles(ev: Event) {
  const input = ev.target as HTMLInputElement
  const files = Array.from(input.files ?? [])
  for (const f of files) await img.upload(f, description.value)
  description.value = ''
  input.value = ''
}
async function confirmDelete() {
  if (pendingDelete.value === null) return
  await img.remove(pendingDelete.value)
  pendingDelete.value = null
}
</script>
<template>
  <section class="rounded-card border border-black/5 bg-surface p-5">
    <h2 class="text-text">Фотографии {{ kind === 'article' ? 'статьи' : 'события' }}</h2>
    <p class="mt-1 text-[12px] text-muted">Отдельные снимки, загружаемые пользователем: JPG, PNG, WebP, GIF. Первое фото становится обложкой.</p>

    <div class="mt-4 rounded-card border border-dashed border-pine/40 bg-band/40 p-5 text-center">
      <p class="text-sm text-text">Перетащите фото сюда или выберите файлы</p>
      <input ref="fileInput" type="file" accept="image/jpeg,image/png,image/webp,image/gif" multiple class="hidden" @change="onFiles" />
      <div class="mt-3 flex flex-wrap items-center justify-center gap-3">
        <input v-model="description" type="text" placeholder="Подпись к фото (необязательно)"
          class="w-64 rounded-control border border-black/10 bg-surface px-3 py-2 text-sm text-text" />
        <BaseButton size="sm" :disabled="img.busy.value" @click="fileInput?.click()">
          {{ img.busy.value ? 'Загрузка…' : 'Выбрать файлы ↗' }}
        </BaseButton>
      </div>
      <p v-if="img.error.value" class="mt-2 text-[13px] text-[#C62828]">{{ img.error.value }}</p>
    </div>

    <div v-if="img.loading.value" class="mt-4 grid grid-cols-4 gap-3">
      <SkeletonBlock v-for="i in 4" :key="i" h="h-24" />
    </div>
    <p v-else-if="img.failed.value" class="mt-4 text-sm text-[#C62828]">
      Не удалось загрузить список фото.
      <button class="underline" @click="img.load()">Повторить</button>
    </p>
    <p v-else-if="img.items.value.length === 0" class="mt-4 text-sm text-muted">Фотографий пока нет.</p>
    <div v-else class="mt-4 grid grid-cols-4 gap-3">
      <figure v-for="p in img.items.value" :key="p.id" class="relative overflow-hidden rounded-card border border-black/5">
        <img :src="img.urlOf(p.thumbnailUrl ?? p.fileUrl) ?? p.fileUrl" :alt="p.description || p.fileName" class="h-24 w-full object-cover" />
        <span v-if="p.isCover" class="absolute left-2 top-2 rounded-control bg-pine px-2 py-0.5 text-[11px] font-medium text-white">Обложка</span>
        <figcaption class="flex items-center justify-between gap-2 bg-surface px-2 py-1.5">
          <button v-if="!p.isCover" class="text-[12px] font-medium text-pine hover:underline" :disabled="img.busy.value" @click="img.setCover(p.id)">Сделать обложкой</button>
          <span v-else class="text-[12px] text-muted">обложка</span>
          <button class="text-[12px] font-medium text-[#C62828] hover:underline" :disabled="img.busy.value" @click="pendingDelete = p.id">Удалить</button>
        </figcaption>
      </figure>
    </div>

    <BaseModal :open="pendingDelete !== null" title="Удалить фотографию" @close="pendingDelete = null">
      <p class="text-sm text-muted">Файл и превью будут удалены безвозвратно. Если фото было обложкой, обложка сбросится.</p>
      <div class="mt-4 flex gap-3">
        <BaseButton variant="danger" :disabled="img.busy.value" @click="confirmDelete">Удалить</BaseButton>
        <BaseButton variant="ghost" @click="pendingDelete = null">Вернуться</BaseButton>
      </div>
    </BaseModal>
  </section>
</template>