import { computed, ref, watch, type Ref } from 'vue'
import { articlesApi } from '@/api/articles'
import { useReferencesStore } from '@/stores/references'
import { errorStatus } from '@/api/client'
import { sanitizeHtml, type TocItem } from '@/utils/sanitize'
import { ARTICLE_TAG_LINKS } from '@/api/mocks/articleTagLinks'
import type { ArticleDto, TagDto } from '@/api/types'

export type ArticlePageState = 'loading' | 'ready' | 'empty' | 'error'

export function useArticlePage(slug: Ref<string>) {
  const refs = useReferencesStore()
  const article = ref<ArticleDto | null>(null)
  const state = ref<ArticlePageState>('loading')
  const related = ref<ArticleDto[]>([])
  const toc = ref<TocItem[]>([])
  const rendered = ref('')

  async function load() {
    state.value = 'loading'
    article.value = null
    related.value = []
    toc.value = []
    rendered.value = ''
    try {
      const { data } = await articlesApi.bySlug(slug.value)
      article.value = data
      const safe = sanitizeHtml(data.content)
      rendered.value = safe.html
      toc.value = safe.toc
      const { data: list } = await articlesApi.list(1, 50)
      related.value = list.items
        .filter((a) => a.sportCategoryId === data.sportCategoryId && a.id !== data.id)
        .slice(0, 3)
      state.value = 'ready'
    } catch (e) {
      state.value = errorStatus(e) === 404 ? 'empty' : 'error'
    }
  }

  const tags = computed<TagDto[]>(() => {
    const link = ARTICLE_TAG_LINKS.find((l) => l.articleId === article.value?.id)
    if (!link) return []
    const sorted = [...refs.tags].sort((a, b) => a.id - b.id)
    return link.tagIndexes.map((i) => sorted[i]).filter((t): t is TagDto => Boolean(t))
  })

  watch(slug, load)

  return { refs, article, state, related, toc, rendered, tags, load }
}