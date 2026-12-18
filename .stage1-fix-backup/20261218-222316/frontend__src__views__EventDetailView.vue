<script setup lang="ts">
import { computed, onMounted, ref, watch } from 'vue'
import { useRoute, useRouter, RouterLink } from 'vue-router'
import { useAuthStore } from '@/stores/auth'
import { useEventDetails } from '@/composables/useEventDetails'
import { useRegistrationForm } from '@/composables/useRegistrationForm'
import { useClubContacts } from '@/composables/useClubContacts'
import { useReveal } from '@/composables/useReveal'
import { difficultyColor } from '@/constants/ui'
import { formatDate, formatMoney, pluralRu, daysBetweenInclusive } from '@/utils/format'
import { albumsApi } from '@/api/albums'
import { resolveMediaUrl } from '@/utils/media'
import SceneArt from '@/components/art/SceneArt.vue'
import BaseBadge from '@/components/ui/BaseBadge.vue'
import BaseButton from '@/components/ui/BaseButton.vue'
import BaseModal from '@/components/ui/BaseModal.vue'
import BaseInput from '@/components/ui/BaseInput.vue'
import BaseTextarea from '@/components/ui/BaseTextarea.vue'
import BaseCheckbox from '@/components/ui/BaseCheckbox.vue'
import ErrorState from '@/components/ui/ErrorState.vue'
import EmptyState from '@/components/ui/EmptyState.vue'
import SkeletonBlock from '@/components/ui/SkeletonBlock.vue'
import EntityGallery from '@/components/media/EntityGallery.vue'

const route = useRoute()
const router = useRouter()
const auth = useAuthStore()
const eventId = computed(() => Number(route.params.id))
const details = useEventDetails(eventId)
const { refs, event, failed, notFound, albums, albumsFailed, instructor } = details
const contacts = useClubContacts()
const reg = useRegistrationForm(eventId, () => { void details.load() })
const root = ref<HTMLElement | null>(null)
useReveal(root)
onMounted(() => { refs.loadAll(); contacts.load(); void details.load() })

const coverUrl = computed(() => {
  const list = albums.value ?? []
  const a = list.find((x) => !!x.coverPhotoUrl) ?? list[0]
  return a ? resolveMediaUrl(a.coverPhotoUrl) : null
})
const gallery = ref<{ url: string; alt: string }[]>([])
const galleryAlbumId = ref<number | null>(null)
async function loadGallery() {
  const list = albums.value ?? []
  const alb = list.find((x) => !!x.coverPhotoUrl) ?? list[0]
  if (!alb) { gallery.value = []; galleryAlbumId.value = null; return }
  galleryAlbumId.value = alb.id
  try {
    const { data } = await albumsApi.photos(alb.id, 1, 8)
    gallery.value = (data.items ?? []).map((p) => ({
      url: resolveMediaUrl(p.thumbnailUrl || p.fileUrl) ?? (p.thumbnailUrl || p.fileUrl),
      alt: p.description || p.fileName
    }))
  } catch { gallery.value = [] }
}
watch(albums, (v) => { if (v) void loadGallery() }, { immediate: true })

const SCENES: Record<string, string> = {
  Hike: 'forest', Climb: 'ridge', Training: 'cliff', Competition: 'map', Lecture: 'backpack'
}
const scene = computed(() => {
  const code = refs.eventTypes.find((t) => t.id === event.value?.eventTypeId)?.code ?? ''
  return SCENES[code] ?? 'karelia'
})
const difficulty = computed(() => refs.difficulty(event.value?.difficultyLevelId ?? 0))
const badgeColor = computed(() => difficultyColor(difficulty.value?.colorCode, difficulty.value?.code))
const location = computed(() => refs.locations.find((l) => l.id === event.value?.locationId) ?? null)
const statusName = computed(() => refs.eventStatusName(event.value?.statusId ?? 0))
const typeName = computed(() => refs.eventTypeName(event.value?.eventTypeId ?? 0))
const days = computed(() => event.value ? daysBetweenInclusive(event.value.eventDate, event.value.endDate) : 1)
const freeSlots = computed(() => event.value ? Math.max(0, event.value.maxParticipants - event.value.currentParticipants) : 0)
const prepItems = computed(() => (event.value?.preparation ?? '')
  .split(/[,;]/).map((s) => s.trim().replace(/\.$/, '')).filter(Boolean))
const programBlocks = computed(() => (event.value?.program ?? '')
  .split(/(?<=\.)\s+/).map((s) => s.trim()).filter(Boolean))
const organizerEmail = computed(() =>
  contacts.contacts.value?.find((c) => c.type === 'email')?.value ?? '')
const canRegister = computed(() => !!event.value && !event.value.isPast && event.value.isPublished && !event.value.isCancelled)
const registerHint = computed(() => {
  const e = event.value
  if (!e) return ''
  if (e.isCancelled) return e.cancellationReason || 'Событие отменено организаторами.'
  if (e.isPast) return 'Событие завершилось: запись закрыта.'
  if (!e.isPublished) return 'Событие ещё не опубликовано.'
  if (!e.isRegistrationOpen) return 'Регистрация на это событие закрыта.'
  if (!e.hasAvailableSlots) return 'Свободных мест не осталось.'
  return ''
})
const onCta = () => {
  if (!auth.accessToken) {
    void router.push({ name: 'login', query: { redirect: route.fullPath } })
    return
  }
  reg.openModal()
}
</script>
<template>
  <div ref="root" class="mx-auto max-w-6xl px-6 py-10">
    <div v-if="failed" class="py-16"><ErrorState message="Не удалось загрузить событие" @retry="details.load" /></div>
    <EmptyState v-else-if="notFound" title="Событие не найдено" text="Возможно, оно снято с публикации или ссылка устарела.">
      <RouterLink to="/events" class="mt-4 inline-flex h-10 items-center gap-2 rounded-control border border-pine/40 px-4 text-sm font-semibold text-pine hover:bg-pine/10">Все события ↗</RouterLink>
    </EmptyState>
    <div v-else-if="!event" class="flex flex-col gap-8">
      <SkeletonBlock h="h-6" class="w-72" />
      <SkeletonBlock h="h-14" class="w-2/3" />
      <SkeletonBlock h="h-72" />
      <div class="grid grid-cols-3 gap-8"><SkeletonBlock h="h-64" class="col-span-2" /><SkeletonBlock h="h-64" /></div>
    </div>

    <template v-else>
      <nav aria-label="Хлебные крошки" class="text-sm text-muted">
        <RouterLink to="/" class="hover:text-pine">Главная</RouterLink>
        <span aria-hidden="true"> / </span>
        <RouterLink to="/events" class="hover:text-pine">События</RouterLink>
        <span aria-hidden="true"> / </span>
        <span class="text-text">{{ event.isPast ? 'Прошедшие' : 'Предстоящие' }}</span>
      </nav>

      <div class="reveal mt-6 flex flex-wrap items-center gap-2" data-reveal>
        <span class="rounded-control bg-band px-3 py-1 text-xs font-medium text-pine">{{ typeName }}</span>
        <span v-if="statusName" class="rounded-control bg-band px-3 py-1 text-xs font-medium text-pine">{{ statusName }}</span>
        <BaseBadge v-if="difficulty" :color="badgeColor" :label="`${difficulty.name} сложность`" />
      </div>
      <h1 class="reveal mt-5" data-reveal style="--d:80ms">{{ event.title }}</h1>
      <p class="reveal mt-4 text-muted" data-reveal style="--d:140ms">
        {{ formatDate(event.eventDate) }}<template v-if="days > 1"> – {{ formatDate(event.endDate) }}</template>
        · {{ location?.name ?? 'Локация уточняется' }} · {{ days }} {{ pluralRu(days, 'день', 'дня', 'дней') }}
      </p>

      <div class="reveal mt-8 h-[340px] overflow-hidden rounded-card shadow-[0_18px_40px_rgba(18,59,44,0.12)]" data-reveal style="--d:200ms">
        <img v-if="coverUrl" :src="coverUrl" :alt="event.title" class="h-full w-full object-cover" />
        <SceneArt v-else :variant="scene" :seed="event.id" />
      </div>

      <section v-if="gallery.length" class="reveal mt-6" data-reveal>
        <p class="text-xs uppercase tracking-[0.2em] text-pine">Фотографии выезда</p>
        <div class="mt-3 grid grid-cols-4 gap-3">
          <RouterLink v-for="(g, i) in gallery" :key="i" :to="`/media/${galleryAlbumId}`" class="block overflow-hidden rounded-card border border-black/5">
            <img :src="g.url" :alt="g.alt" loading="lazy" class="h-28 w-full object-cover transition-transform duration-300 hover:scale-[1.03]" />
          </RouterLink>
        </div>
      </section>

      <div class="mt-12 grid grid-cols-3 items-start gap-10">
        <div class="col-span-2 flex flex-col gap-12">
          <section class="reveal" data-reveal>
            <p class="text-xs uppercase tracking-[0.2em] text-pine">О маршруте</p>
            <h2 class="mt-3">{{ event.title }}</h2>
            <p class="mt-5 text-muted">{{ event.description }}</p>
          </section>

          <section class="reveal" data-reveal>
            <h2>Программа по дням</h2>
            <div class="mt-6 flex flex-col gap-4">
              <article v-for="(block, i) in programBlocks" :key="i"
                class="rounded-card border border-black/5 bg-surface p-5 shadow-sm">
                <p class="text-xs font-semibold uppercase tracking-[0.12em] text-accent">День {{ i + 1 }}</p>
                <p class="mt-2 text-sm text-text">{{ block }}</p>
              </article>
            </div>
          </section>

          <section class="reveal" data-reveal>
            <h2>Что взять и как подготовиться</h2>
            <p class="mt-3 text-sm text-muted">Сложность, теория и вот это всё</p>
            <ul class="mt-5 flex flex-col gap-3">
              <li v-for="(item, i) in prepItems" :key="i" class="flex items-start gap-3 text-sm">
                <span class="mt-0.5 flex h-5 w-5 shrink-0 items-center justify-center rounded bg-pine text-white" aria-hidden="true">✓</span>
                <span>{{ item }}</span>
              </li>
            </ul>
            <RouterLink to="/glossary" class="mt-5 inline-block text-sm font-medium text-text underline-offset-4 hover:text-pine hover:underline">
              Как собрать рюкзак для осеннего похода ↗
            </RouterLink>
          </section>
        </div>

        <aside class="reveal flex flex-col gap-6 rounded-card bg-band p-6" data-reveal style="--d:120ms">
          <div>
            <p class="text-xs uppercase tracking-[0.2em] text-pine">Идём вместе</p>
            <p class="mt-3 text-[28px] font-bold leading-tight">
              {{ freeSlots }} {{ pluralRu(freeSlots, 'свободное место', 'свободных места', 'свободных мест') }}
            </p>
            <p class="mt-2 text-sm text-muted">Группа до {{ event.maxParticipants }} участников</p>
            <p class="mt-1 text-sm text-muted">Выезд {{ formatDate(event.eventDate) }} · {{ location?.name ?? '' }}</p>
          </div>
          <div class="border-t border-pine/15 pt-5">
            <p class="text-xs uppercase tracking-[0.2em] text-pine">Цена</p>
            <p class="mt-2 text-[24px] font-bold">{{ event.price === 0 ? 'Бесплатно' : formatMoney(event.price) }}</p>
            <p class="mt-2 text-xs text-muted">Трансфер, общие продукты и организация. Личное снаряжение и страховка оплачиваются отдельно.</p>
          </div>
          <template v-if="canRegister">
            <BaseButton size="lg" class="w-full" :disabled="!!registerHint" @click="onCta">
              Записаться на поход <span aria-hidden="true">↗</span>
            </BaseButton>
            <p v-if="registerHint" role="status" class="text-xs text-accent">{{ registerHint }}</p>
            <p v-else class="text-xs text-muted">После заявки руководитель уточнит опыт и подтвердит участие. Нужен аккаунт клуба.</p>
          </template>
          <template v-else>
            <p role="status" class="text-sm font-medium text-accent">{{ registerHint }}</p>
            <div v-if="event.isPast" class="border-t border-pine/15 pt-5">
              <p class="text-xs uppercase tracking-[0.2em] text-pine">Фотоотчёт</p>
              <div v-if="albumsFailed" class="mt-3">
                <ErrorState message="Не удалось загрузить альбомы" @retry="details.loadAlbums" />
              </div>
              <SkeletonBlock v-else-if="!albums" h="h-16" class="mt-3" />
              <p v-else-if="albums.length === 0" class="mt-3 text-sm text-muted">Фотоотчёт появится после обработки снимков с маршрута.</p>
              <ul v-else class="mt-3 flex flex-col gap-2">
                <li v-for="a in albums.slice(0, 3)" :key="a.id">
                  <RouterLink :to="`/media/${a.id}`" class="text-sm font-medium text-text underline-offset-4 hover:text-pine hover:underline">
                    {{ a.title }} · {{ a.photosCount }} фото ↗
                  </RouterLink>
                </li>
              </ul>
            </div>
          </template>
          <div class="border-t border-pine/15 pt-5">
            <p class="text-xs uppercase tracking-[0.2em] text-pine">Руководитель выезда</p>
            <p class="mt-2 text-[20px] font-semibold">{{ instructor?.name ?? 'Инструктор клуба' }}</p>
            <p class="mt-1 text-sm text-muted">{{ instructor?.note ?? 'Инструктор клуба ЮРГПУ (НПИ).' }}</p>
            <a v-if="organizerEmail" :href="`mailto:${organizerEmail}`"
              class="mt-3 inline-block text-sm font-medium text-text underline-offset-4 hover:text-pine hover:underline">
              контакты организатора
            </a>
          </div>
        </aside>
      </div>

      <section class="reveal mt-16" data-reveal>
        <h2>Куда идём</h2>
        <div class="relative mt-6 h-[300px] overflow-hidden rounded-card shadow-sm">
          <SceneArt variant="map" :seed="event.locationId" />
          <div class="absolute left-4 top-4 rounded-control bg-surface/90 px-4 py-3 text-sm shadow-sm backdrop-blur">
            <p class="font-semibold">{{ location?.name ?? 'Локация уточняется' }}</p>
            <p class="mt-1 text-muted">{{ location?.address ?? '' }}</p>
            <p v-if="location" class="mt-1 text-xs text-muted">
              {{ location.latitude.toFixed(4) }}, {{ location.longitude.toFixed(4) }}
            </p>
          </div>
        </div>
        <div class="mt-6 grid grid-cols-3 gap-6">
          <div class="border-t border-muted/25 pt-4">
            <p class="text-[24px] font-semibold text-pine">{{ days }} {{ pluralRu(days, 'день', 'дня', 'дней') }}</p>
            <p class="mt-1 text-sm text-muted">на маршруте</p>
          </div>
          <div class="border-t border-muted/25 pt-4">
            <p class="text-[24px] font-semibold text-pine">{{ event.currentParticipants }} / {{ event.maxParticipants }}</p>
            <p class="mt-1 text-sm text-muted">участников записано</p>
          </div>
          <div class="border-t border-muted/25 pt-4">
            <p class="text-[24px] font-semibold text-pine">{{ event.price === 0 ? 'Бесплатно' : formatMoney(event.price) }}</p>
            <p class="mt-1 text-sm text-muted">взнос за участие</p>
          </div>
        </div>
        <p class="mt-8 flex items-start gap-3 rounded-card bg-accent/10 px-5 py-4 text-sm text-accent">
          <span aria-hidden="true">⚠</span>
          <span>{{ event.cancellationPolicy }}</span>
        </p>
      </section>
    </template>

    <BaseModal :open="reg.open.value" title="Запись на событие" @close="reg.close">
      <div v-if="reg.submitted.value" class="flex flex-col items-start gap-4">
        <h3>Заявка отправлена</h3>
        <p class="text-sm text-muted">Руководитель выезда рассмотрит заявку и подтвердит участие. Статус заявки появится в личном кабинете.</p>
        <BaseButton variant="ghost" @click="reg.close">Закрыть</BaseButton>
      </div>
      <form v-else class="flex flex-col gap-4" novalidate @submit.prevent="reg.submit">
        <p v-if="reg.formError.value" role="alert" class="rounded-control bg-[#C62828]/10 px-3 py-2 text-sm text-[#C62828]">{{ reg.formError.value }}</p>
        <BaseInput id="reg-ecn" v-model="reg.fields.emergencyContactName" label="Экстренный контакт: имя" :error="reg.errors.ecn" required />
        <BaseInput id="reg-ecp" v-model="reg.fields.emergencyContactPhone" label="Экстренный контакт: телефон" :error="reg.errors.ecp" required placeholder="+7 900 000-00-00" />
        <BaseTextarea id="reg-med" v-model="reg.fields.medicalNotes" label="Медицинские заметки (необязательно)" :rows="2" />
        <BaseTextarea id="reg-add" v-model="reg.fields.additionalInfo" label="Дополнительно (необязательно)" :rows="2" />
        <div>
          <BaseCheckbox id="reg-consent" v-model="reg.fields.consent" label="Согласен на обработку персональных данных" />
          <p v-if="reg.errors.consent" class="mt-1 text-sm text-[#C62828]">{{ reg.errors.consent }}</p>
        </div>
        <BaseButton type="submit" size="lg" :disabled="reg.submitting.value || !reg.fields.consent">
          {{ reg.submitting.value ? 'Отправляем…' : 'Отправить заявку' }}
        </BaseButton>
      </form>
    </BaseModal>
  </div>
</template>