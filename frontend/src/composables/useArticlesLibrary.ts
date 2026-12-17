import { computed, ref } from 'vue'
import { articlesApi } from '@/api/articles'
import type { ArticleDto } from '@/api/types'

export type ArticleSortKey = 'publishDate' | 'title' | 'views'
export const ARTICLES_PAGE_SIZE = 6

export function useArticlesLibrary() {
  const all = ref<ArticleDto[] | null>(null)
  const failed = ref(false)
  const search = ref('')
  const categoryId = ref<number | null>(null)
  const author = ref('')
  const dateFrom = ref('')
  const dateTo = ref('')
  const sort = ref<ArticleSortKey>('publishDate')
  const desc = ref(true)
  const page = ref(1)

  async function load() {
    failed.value = false
    all.value = null
    try {
      const { data } = await articlesApi.list(1, 50)
      all.value = data.items
    } catch {
      failed.value = true
    }
  }

  const authors = computed(() =>
    Array.from(new Set((all.value ?? []).map((a) => a.authorName))).sort((a, b) => a.localeCompare(b, 'ru')))

  const filtered = computed(() => {
    let list = all.value ?? []
    const q = search.value.trim().toLowerCase()
    if (q) list = list.filter((a) => a.title.toLowerCase().includes(q))
    if (categoryId.value !== null) list = list.filter((a) => a.sportCategoryId === categoryId.value)
    if (author.value) list = list.filter((a) => a.authorName === author.value)
    if (dateFrom.value) list = list.filter((a) => a.publishDate.slice(0, 10) >= dateFrom.value)
    if (dateTo.value) list = list.filter((a) => a.publishDate.slice(0, 10) <= dateTo.value)
    const dir = desc.value ? -1 : 1
    return [...list].sort((a, b) => {
      if (sort.value === 'title') return dir * a.title.localeCompare(b.title, 'ru')
      if (sort.value === 'views') return dir * (a.viewsCount - b.viewsCount)
      return dir * (new Date(a.publishDate).getTime() - new Date(b.publishDate).getTime())
    })
  })

  const totalPages = computed(() => Math.max(1, Math.ceil(filtered.value.length / ARTICLES_PAGE_SIZE)))
  const safePage = computed(() => Math.min(page.value, totalPages.value))
  const paged = computed(() =>
    filtered.value.slice((safePage.value - 1) * ARTICLES_PAGE_SIZE, safePage.value * ARTICLES_PAGE_SIZE))
  const rangeFrom = computed(() => (filtered.value.length === 0 ? 0 : (safePage.value - 1) * ARTICLES_PAGE_SIZE + 1))
  const rangeTo = computed(() => Math.min(safePage.value * ARTICLES_PAGE_SIZE, filtered.value.length))

  const touch = () => { page.value = 1 }
  const setPage = (p: number) => { page.value = p }
  function reset() {
    search.value = ''; categoryId.value = null; author.value = ''
    dateFrom.value = ''; dateTo.value = ''
    sort.value = 'publishDate'; desc.value = true; page.value = 1
  }

  return { all, failed, search, categoryId, author, dateFrom, dateTo, sort, desc, page,
    authors, filtered, totalPages, safePage, paged, rangeFrom, rangeTo, load, touch, setPage, reset }
}