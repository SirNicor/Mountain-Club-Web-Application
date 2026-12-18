<script setup lang="ts">
import { computed, onMounted, ref } from 'vue'
import { RouterLink } from 'vue-router'
import { useArticlePage } from '@/composables/useArticlePage'
import { useReveal } from '@/composables/useReveal'
import { formatDate } from '@/utils/format'
import ArticleCard from '@/components/library/ArticleCard.vue'
import SceneArt from '@/components/art/SceneArt.vue'
import ErrorState from '@/components/ui/ErrorState.vue'
import EmptyState from '@/components/ui/EmptyState.vue'
import SkeletonBlock from '@/components/ui/SkeletonBlock.vue'
import EntityGallery from '@/components/media/EntityGallery.vue'

const props = defineProps<{ slug: string }>()
const slugRef = computed(() => props.slug)
const page = useArticlePage(slugRef)
const { refs, article, state, related, toc, rendered, tags } = page
const root = ref<HTMLElement | null>(null)
useReveal(root)
onMounted(() => { refs.loadAll(); page.load() })

const scene = computed(() => {
  const name = (article.value?.sportCategoryName ?? '').toLowerCase()
  if (name.includes('скалолаз')) return 'cliff'
  if (name.includes('ориент')) return 'map'
  if (name.includes('альпин')) return 'ridge'
  return 'forest'
})
</script>
<template>
  <div ref="root" class="mx-auto max-w-6xl px-6 py-8">
    <div v-if="state === 'loading'" class="flex flex-col gap-6">
      <SkeletonBlock h="h-5" class="w-64" />
      <SkeletonBlock h="h-12" class="w-3/4" />
      <SkeletonBlock h="h-64" />
      <div class="grid grid-cols-4 gap-8"><SkeletonBlock h="h-40" /><SkeletonBlock h="h-40" class="col-span-3" /></div>
    </div>

    <EmptyState v-else-if="state === 'empty'" title="Статья не найдена"
      text="Возможно, материал снят с публикации или ссылка устарела.">
      <RouterLink to="/glossary" class="mt-4 inline-flex h-10 items-center gap-2 rounded-control border border-pine/40 px-4 text-sm font-semibold text-pine hover:bg-pine/10">
        В библиотеку ↗
      </RouterLink>
    </EmptyState>

    <ErrorState v-else-if="state === 'error'" message="Не удалось загрузить статью" @retry="page.load" />

    <template v-else-if="article">
      <nav aria-label="Хлебные крошки" class="text-sm text-muted">
        <RouterLink to="/" class="hover:text-pine">Главная</RouterLink>
        <span aria-hidden="true"> / </span>
        <RouterLink to="/glossary" class="hover:text-pine">Снаряжение и теория</RouterLink>
        <span aria-hidden="true"> / </span>
        <span class="text-text">{{ article.sportCategoryName }}</span>
      </nav>

      <div class="reveal mt-5 flex flex-wrap items-center gap-2" data-reveal>
        <span class="rounded-control bg-band px-2.5 py-0.5 text-xs font-medium text-pine">{{ article.sportCategoryName }}</span>
        <span v-for="t in tags" :key="t.id" class="rounded-control bg-mist px-2.5 py-0.5 text-xs font-medium text-secondary">{{ t.name }}</span>
      </div>
      <h1 class="reveal mt-4 max-w-4xl" data-reveal style="--d:80ms">{{ article.title }}</h1>
      <p class="reveal mt-3 text-sm text-muted" data-reveal style="--d:140ms">
        {{ article.authorName }} · {{ formatDate(article.publishDate) }} · {{ article.viewsCount }} просмотров
      </p>

      <div class="reveal mt-6 h-[240px] overflow-hidden rounded-card shadow-[0_18px_40px_rgba(18,59,44,0.12)]" data-reveal style="--d:200ms">
        <SceneArt :variant="scene" :seed="article.id" />
      </div>

      <div class="mt-10 grid grid-cols-4 items-start gap-8">
        <aside v-if="toc.length" class="sticky top-24 rounded-card bg-band p-5">
          <p class="text-xs uppercase tracking-[0.18em] text-pine">В этой статье</p>
          <nav aria-label="Оглавление" class="mt-4 flex flex-col gap-2">
            <a v-for="item in toc" :key="item.id" :href="`#${item.id}`"
              class="text-sm text-muted underline-offset-4 hover:text-pine hover:underline"
              :class="item.level === 3 ? 'pl-3' : ''">{{ item.text }}</a>
          </nav>
        </aside>
        <div :class="toc.length ? 'col-span-3' : 'col-span-4'">
          <div class="static-content text-text" v-html="rendered" />

          <section class="mt-10 rounded-card border border-black/5 bg-surface p-5 shadow-sm">
            <p class="font-semibold">{{ article.authorName }}</p>
            <p class="mt-1 text-sm text-muted">Автор клуба по направлению «{{ article.sportCategoryName }}».</p>
            <RouterLink :to="`/glossary?author=${encodeURIComponent(article.authorName)}`"
              class="mt-3 inline-block text-sm font-medium text-secondary underline-offset-4 hover:underline">
              Все статьи автора ↗
            </RouterLink>
          </section>
        </div>
      </div>

      <section v-if="related.length" class="mt-14 rounded-card bg-band px-6 py-8">
        <h2>Пригодится на маршруте</h2>
        <div class="mt-6 grid grid-cols-3 gap-6">
          <ArticleCard v-for="r in related" :key="r.id" :article="r" />
        </div>
      </section>
    </template>
  </div>
</template>