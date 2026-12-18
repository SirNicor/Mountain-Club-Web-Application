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
const confirmOpen = ref(false)
const fileInput = ref<HTMLInputElement | null>(null)

async function onFile(ev: Event) {
  const input = ev.target as HTMLInputElement
  const file = input.files?.[0]
  if (file) await img.upload(file, description.value)
  description.value = ''
  input.value = ''
}
async function confirmDelete() {
  await img.remove()
  confirmOpen.value = false
}
</script>
<template>
  <section class="rounded-card border border-black/5 bg-surface p-5">
    <h2 class="text-text">Обложка {{ kind === 'article' ? 'статьи' : 'события' }}</h2>
    <p class="mt-1 text-[12px] text-muted">Одна фотография для шапки страницы. Новая загрузка заменяет предыдущую. Если обложка не загружена, в шапке используется обложка первого привязанного альбома, затем иллюстрация по умолчанию.</p>

    <div v-if="img.loading.value" class="mt-4 h-32 animate-pulse rounded-card bg-black/5"></div>
    <div v-else class="mt-4 flex flex-wrap items-start gap-4">
      <div class="h-32 w-52 overflow-hidden rounded-card border border-black/5 bg-band/40">
        <img v-if="img.cover.value" :src="img.urlOf(img.cover.value.thumbnailUrl ?? img.cover.value.fileUrl) ?? img.cover.value.fileUrl"
          :alt="img.cover.value.description || img.cover.value.fileName" class="h-full w-full object-cover" />
        <p v-else class="flex h-full items-center justify-center text-[12px] text-muted">Обложки нет</p>
      </div>
      <div class="flex min-w-[240px] flex-1 flex-col gap-3">
        <input v-model="description" type="text" placeholder="Подпись к обложке (необязательно)"
          class="rounded-control border border-black/10 bg-surface px-3 py-2 text-sm text-text" />
        <input ref="fileInput" type="file" accept="image/jpeg,image/png,image/webp,image/gif" class="hidden" @change="onFile" />
        <div class="flex flex-wrap gap-2">
          <BaseButton size="sm" :disabled="img.busy.value" @click="fileInput?.click()">
            {{ img.busy.value ? 'Загрузка…' : (img.cover.value ? 'Заменить обложку ↗' : 'Загрузить обложку ↗') }}
          </BaseButton>
          <BaseButton v-if="img.cover.value" size="sm" variant="danger" :disabled="img.busy.value" @click="confirmOpen = true">Удалить</BaseButton>
        </div>
        <p v-if="img.error.value" class="text-[13px] text-[#C62828]">{{ img.error.value }}</p>
        <p v-if="img.failed.value" class="text-[13px] text-[#C62828]">
          Не удалось загрузить обложку. <button class="underline" @click="img.load()">Повторить</button>
        </p>
      </div>
    </div>

    <BaseModal :open="confirmOpen" title="Удалить обложку" @close="confirmOpen = false">
      <p class="text-sm text-muted">Файл обложки и превью будут удалены безвозвратно. Шапка страницы вернётся к иллюстрации по умолчанию.</p>
      <div class="mt-4 flex gap-3">
        <BaseButton variant="danger" :disabled="img.busy.value" @click="confirmDelete">Удалить</BaseButton>
        <BaseButton variant="ghost" @click="confirmOpen = false">Вернуться</BaseButton>
      </div>
    </BaseModal>
  </section>
</template>