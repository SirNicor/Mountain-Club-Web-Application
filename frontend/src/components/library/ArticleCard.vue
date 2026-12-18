<script setup lang="ts">
import { computed, onMounted, ref } from 'vue'
import { RouterLink } from 'vue-router'
import type { ArticleDto } from '@/api/types'
import { formatDate } from '@/utils/format'
import { entityImagesApi } from '@/api/entityImages'
import { resolveMediaUrl } from '@/utils/media'
import SceneArt from '@/components/art/SceneArt.vue'

const props = defineProps<{ article: ArticleDto }>()
const scene = computed(() => {
  const code = (props.article.sportCategoryName ?? '').toLowerCase()
  if (code.includes('скалолаз')) return 'cliff'
  if (code.includes('ориент')) return 'map'
  if (code.includes('альпин')) return 'ridge'
  return 'forest'
})
const excerpt = computed(() =>
  props.article.content.replace(/<[^>]+>/g, ' ').replace(/\s+/g, ' ').trim().slice(0, 110))

const cover = ref<string | null>(null)
const imgFailed = ref(false)
onMounted(async () => {
  try {
    const { data } = await entityImagesApi.getArticleCover(props.article.id)
    cover.value = resolveMediaUrl(data.fileUrl) ?? data.fileUrl
  } catch {
    cover.value = null
  }
})
</script>
<template>
  <RouterLink :to="`/glossary/${article.slug}`"
    class="group flex flex-col overflow-hidden rounded-card border border-black/5 bg-surface shadow-sm transition-all duration-300 hover:-translate-y-1 hover:shadow-[0_18px_40px_rgba(18,59,44,0.14)]">
    <div class="relative h-40 overflow-hidden">
      <SceneArt :variant="scene" :seed="article.id" class="absolute inset-0 h-full w-full" />
      <img v-if="cover && !imgFailed" :src="cover" :alt="article.title" loading="lazy" @error="imgFailed = true"
        class="absolute inset-0 h-full w-full object-cover transition-transform duration-500 group-hover:scale-105" />
      <span class="absolute right-3 top-3 rounded-control bg-surface/90 px-2 py-0.5 text-xs font-medium text-pine backdrop-blur">
        {{ article.viewsCount }} просм.
      </span>
    </div>
    <div class="flex flex-1 flex-col p-4">
      <span class="self-start rounded-control bg-band px-2.5 py-0.5 text-xs font-medium text-pine">{{ article.sportCategoryName }}</span>
      <h3 class="mt-3 text-[17px] font-semibold leading-snug transition-colors group-hover:text-pine">
        {{ article.title }} <span aria-hidden="true" class="inline-block text-muted transition-transform duration-300 group-hover:translate-x-0.5 group-hover:-translate-y-0.5">↗</span>
      </h3>
      <p class="mt-2 text-sm text-muted">{{ excerpt }}…</p>
      <p class="mt-auto pt-3 text-xs text-muted">{{ article.authorName }} · {{ formatDate(article.publishDate) }}</p>
    </div>
  </RouterLink>
</template>