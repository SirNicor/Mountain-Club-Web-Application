import { ref } from 'vue'
import { lookupsApi } from '@/api/lookups'
import { errorStatus } from '@/api/client'
import type { PageContentDto } from '@/api/types'

export type PageContentState = 'loading' | 'ready' | 'empty' | 'error'

export function usePageContent() {
  const page = ref<PageContentDto | null>(null)
  const state = ref<PageContentState>('loading')

  async function load(key: string) {
    state.value = 'loading'
    page.value = null
    try {
      const { data } = await lookupsApi.page(key)
      page.value = data
      state.value = 'ready'
    } catch (e) {
      state.value = errorStatus(e) === 404 ? 'empty' : 'error'
    }
  }

  return { page, state, load }
}