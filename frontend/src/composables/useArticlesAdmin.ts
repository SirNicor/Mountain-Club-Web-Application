import { computed, ref } from 'vue'
import { adminArticlesApi } from '@/api/adminArticles'
import { errorMessage } from '@/api/client'
import { useUiStore } from '@/stores/ui'
import type { ArticleDto, ArticleSortField, SortDirection } from '@/api/types'

export function useArticlesAdmin() {
  const ui = useUiStore()
  const items = ref<ArticleDto[] | null>(null)
  const loading = ref(false)
  const failed = ref(false)
  const page = ref(1)
  const pageSize = ref(12)
  const total = ref(0)
  const totalPages = ref(0)
  const search = ref('')
  const sportCategoryId = ref('0')
  const status = ref<'any' | 'published' | 'draft'>('any')
  const sortBy = ref<ArticleSortField>(0)
  const direction = ref<SortDirection>(1)
  const busyId = ref<number | null>(null)

  async function load() {
    loading.value = true
    failed.value = false
    items.value = null
    try {
      const { data } = await adminArticlesApi.list({
        page: page.value,
        pageSize: pageSize.value,
        search: search.value.trim() || undefined,
        sportCategoryId: Number(sportCategoryId.value) > 0 ? Number(sportCategoryId.value) : undefined,
        isPublished: status.value === 'published' ? true : status.value === 'draft' ? false : undefined,
        sortBy: sortBy.value,
        direction: direction.value
      })
      items.value = data.items
      total.value = data.totalCount
      totalPages.value = data.totalPages
    } catch { failed.value = true } finally { loading.value = false }
  }

  const rangeLabel = computed(() => {
    if (!items.value) return ''
    const from = (page.value - 1) * pageSize.value + 1
    return `${from}–${from + items.value.length - 1} из ${total.value}`
  })

  async function togglePublish(a: ArticleDto) {
    busyId.value = a.id
    try {
      if (a.isPublished) await adminArticlesApi.unpublish(a.id)
      else await adminArticlesApi.publish(a.id)
      ui.toast(a.isPublished ? 'Статья снята с публикации' : 'Статья опубликована', 'info')
      await load()
    } catch (e) { ui.toast(errorMessage(e), 'error') } finally { busyId.value = null }
  }

  async function remove(a: ArticleDto) {
    if (!window.confirm(`Удалить статью «${a.title}»?`)) return
    busyId.value = a.id
    try { await adminArticlesApi.remove(a.id); ui.toast('Статья удалена', 'info'); await load() }
    catch (e) { ui.toast(errorMessage(e), 'error') } finally { busyId.value = null }
  }

  return {
    items, loading, failed, page, pageSize, total, totalPages,
    search, sportCategoryId, status, sortBy, direction, busyId,
    load, rangeLabel, togglePublish, remove
  }
}