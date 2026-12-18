import { ref } from 'vue'
import { adminPagesApi } from '@/api/adminPages'
import { errorMessage } from '@/api/client'
import { useUiStore } from '@/stores/ui'
import type { PageContentDto } from '@/api/types'

export interface PageDraft {
  title: string
  content: string
  metaDescription: string
  isPublished: boolean
}

export function usePageTexts() {
  const ui = useUiStore()
  const pages = ref<PageContentDto[] | null>(null)
  const drafts = ref<Record<string, PageDraft>>({})
  const loading = ref(false)
  const failed = ref(false)
  const savingKey = ref<string | null>(null)
  const errors = ref<Record<string, string>>({})

  async function load() {
    loading.value = true
    failed.value = false
    pages.value = null
    try {
      const { data } = await adminPagesApi.list()
      pages.value = data
      const next: Record<string, PageDraft> = {}
      for (const p of data) {
        next[p.pageKey] = {
          title: p.title,
          content: p.content,
          metaDescription: p.metaDescription ?? '',
          isPublished: p.isPublished
        }
      }
      drafts.value = next
    } catch { failed.value = true } finally { loading.value = false }
  }

  const isDirty = (key: string, source: PageContentDto) => {
    const d = drafts.value[key]
    if (!d) return false
    return d.title !== source.title || d.content !== source.content ||
      d.metaDescription !== (source.metaDescription ?? '') || d.isPublished !== source.isPublished
  }

  async function save(key: string) {
    const d = drafts.value[key]
    if (!d) return
    savingKey.value = key
    errors.value = { ...errors.value, [key]: '' }
    try {
      await adminPagesApi.update(key, {
        title: d.title.trim(),
        content: d.content,
        metaDescription: d.metaDescription.trim() || undefined,
        isPublished: d.isPublished
      })
      ui.toast('Текст страницы сохранён', 'info')
      await load()
    } catch (e) { errors.value = { ...errors.value, [key]: errorMessage(e) } } finally { savingKey.value = null }
  }

  return { pages, drafts, loading, failed, savingKey, errors, load, isDirty, save }
}