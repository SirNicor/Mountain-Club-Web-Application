import { computed, ref } from 'vue'
import { articlesApi } from '@/api/articles'
import type { ArticleDto, ArticleFilter, ArticleSortField, SortDirection } from '@/api/types'

const PAGE_SIZE = 12

export function useLibraryArticles() {
  const items = ref<ArticleDto[] | null>(null)
  const loading = ref(false)
  const failed = ref(false)
  const page = ref(1)
  const total = ref(0)
  const totalPages = ref(0)
  const search = ref('')
  const sportCategoryId = ref('0')
  const author = ref('')
  const authors = ref<string[]>([])
  const sortBy = ref<ArticleSortField>(0)
  const direction = ref<SortDirection>(1)

  const serverParams = (): ArticleFilter => ({
    search: search.value.trim() || undefined,
    sportCategoryId: Number(sportCategoryId.value) > 0 ? Number(sportCategoryId.value) : undefined,
    sortBy: sortBy.value,
    direction: direction.value
  })

  async function fetchLoop(params: ArticleFilter): Promise<ArticleDto[]> {
    const acc: ArticleDto[] = []
    let p = 1
    for (;;) {
      const { data } = await articlesApi.list({ page: p, pageSize: 50, ...params })
      acc.push(...(data.items ?? []))
      if (!data.hasNext || p >= 20) break
      p++
    }
    return acc
  }

  async function load() {
    loading.value = true
    failed.value = false
    items.value = null
    try {
      if (author.value) {
        const all = (await fetchLoop(serverParams())).filter((a) => (a.authorName ?? '') === author.value)
        total.value = all.length
        totalPages.value = Math.max(1, Math.ceil(all.length / PAGE_SIZE))
        if (page.value > totalPages.value) page.value = totalPages.value
        items.value = all.slice((page.value - 1) * PAGE_SIZE, page.value * PAGE_SIZE)
      } else {
        const { data } = await articlesApi.list({ page: page.value, pageSize: PAGE_SIZE, ...serverParams() })
        items.value = data.items ?? []
        total.value = data.totalCount
        totalPages.value = data.totalPages
      }
    } catch {
      failed.value = true
    } finally {
      loading.value = false
    }
  }

  async function loadAuthors() {
    try {
      const all = await fetchLoop({ sortBy: sortBy.value, direction: direction.value })
      const set = new Set<string>()
      for (const a of all) if (a.authorName) set.add(a.authorName)
      authors.value = Array.from(set).sort((x, y) => x.localeCompare(y, 'ru'))
    } catch {
      authors.value = []
    }
  }

  const rangeLabel = computed(() => {
    if (!items.value || items.value.length === 0) return ''
    const from = (page.value - 1) * PAGE_SIZE + 1
    return `${from}–${from + items.value.length - 1} из ${total.value} материалов`
  })

  return {
    items, loading, failed, page, total, totalPages,
    search, sportCategoryId, author, authors, sortBy, direction,
    load, loadAuthors, rangeLabel
  }
}