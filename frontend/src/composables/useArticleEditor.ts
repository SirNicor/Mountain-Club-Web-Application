import { computed, reactive, ref, watch, type Ref } from 'vue'
import { adminArticlesApi } from '@/api/adminArticles'
import { errorFieldErrors, errorMessage } from '@/api/client'
import { slugify } from '@/utils/format'
import type { CreateArticleRequest } from '@/api/types'

const FIELD_MAP: Record<string, string> = {
  Title: 'title', Content: 'content', SportCategoryId: 'sportCategoryId',
  IsGuestVisible: 'isGuestVisible', MetaDescription: 'metaDescription', TagIds: 'tagIds'
}

export function useArticleEditor(idRef: Ref<number | null>) {
  const loading = ref(false)
  const loadFailed = ref(false)
  const saving = ref(false)
  const banner = ref<string | null>(null)
  const errors = ref<Record<string, string>>({})
  const slugTouched = ref(false)
  const originalPublished = ref<boolean | null>(null)
  const form = reactive({
    title: '', slug: '', content: '', metaDescription: '',
    sportCategoryId: '0', isGuestVisible: true, isPublished: false
  })
  const tagIds = ref<number[]>([])
  const authorName = ref('')
  const publishDate = ref<string | null>(null)
  let snapshot = ''
  const takeSnapshot = () => { snapshot = JSON.stringify({ form, tags: tagIds.value }) }
  const dirty = computed(() => JSON.stringify({ form, tags: tagIds.value }) !== snapshot)
  const mode = computed(() => (idRef.value === null ? 'new' : 'edit'))

  watch(() => form.title, (v) => { if (!slugTouched.value) form.slug = slugify(v) })

  async function load() {
    banner.value = null
    errors.value = {}
    loadFailed.value = false
    if (idRef.value === null) { takeSnapshot(); return }
    loading.value = true
    try {
      const { data } = await adminArticlesApi.byId(idRef.value)
      form.title = data.title
      form.slug = data.slug
      form.content = data.content
      form.metaDescription = ''
      form.sportCategoryId = String(data.sportCategoryId)
      form.isGuestVisible = data.isGuestVisible
      form.isPublished = data.isPublished
      originalPublished.value = data.isPublished
      authorName.value = data.authorName
      publishDate.value = data.publishDate
      tagIds.value = []
      takeSnapshot()
    } catch { loadFailed.value = true } finally { loading.value = false }
  }

  function toggleTag(id: number) {
    const i = tagIds.value.indexOf(id)
    if (i >= 0) tagIds.value.splice(i, 1)
    else tagIds.value.push(id)
  }

  function validate(): boolean {
    const e: Record<string, string> = {}
    if (!form.title.trim()) e.title = 'Обязательно'
    if (!form.content.trim()) e.content = 'Обязательно'
    if (Number(form.sportCategoryId) <= 0) e.sportCategoryId = 'Выберите категорию'
    if (form.metaDescription.length > 300) e.metaDescription = 'Максимум 300 символов'
    errors.value = e
    return Object.keys(e).length === 0
  }

  async function submit(): Promise<boolean> {
    banner.value = null
    if (!validate()) return false
    const payload: CreateArticleRequest = {
      title: form.title.trim(),
      content: form.content,
      sportCategoryId: Number(form.sportCategoryId),
      isGuestVisible: form.isGuestVisible,
      metaDescription: form.metaDescription.trim() || undefined,
      tagIds: tagIds.value.length ? [...tagIds.value] : undefined
    }
    saving.value = true
    try {
      if (idRef.value === null) {
        const { data } = await adminArticlesApi.create(payload)
        if (form.isPublished) await adminArticlesApi.publish(data.id)
      } else {
        await adminArticlesApi.update(idRef.value, { ...payload, slug: form.slug.trim() || slugify(form.title) })
        if (originalPublished.value !== null && form.isPublished !== originalPublished.value) {
          if (form.isPublished) await adminArticlesApi.publish(idRef.value)
          else await adminArticlesApi.unpublish(idRef.value)
        }
      }
      takeSnapshot()
      return true
    } catch (e) {
      const fields = errorFieldErrors(e)
      if (fields) {
        const mapped: Record<string, string> = {}
        for (const [k, v] of Object.entries(fields)) {
          const key = FIELD_MAP[k] ?? k.charAt(0).toLowerCase() + k.slice(1)
          mapped[key] = v[0] ?? 'Ошибка'
        }
        errors.value = { ...errors.value, ...mapped }
        banner.value = 'Сервер отклонил форму — проверьте выделенные поля. Черновик сохранён в форме.'
      } else {
        banner.value = errorMessage(e) + ' Черновик сохранён в форме.'
      }
      return false
    } finally { saving.value = false }
  }

  watch(idRef, () => { void load() }, { immediate: true })

  return { mode, loading, loadFailed, saving, banner, errors, form, tagIds, dirty, slugTouched, authorName, publishDate, load, submit, toggleTag }
}