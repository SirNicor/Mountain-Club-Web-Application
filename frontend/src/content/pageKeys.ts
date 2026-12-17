// VERIFY: сверить значения с M015_SeedStaticContent (чтение репозитория недоступно в этой сессии).
// Ключи соответствуют route-param страниц, на которые уже ссылается футер P0.
export const PAGE_KEYS = {
  safety: 'safety',
  privacy: 'privacy'
} as const

export type StaticPageKey = typeof PAGE_KEYS[keyof typeof PAGE_KEYS]

export function isStaticPageKey(value: string): value is StaticPageKey {
  return Object.values(PAGE_KEYS).includes(value as StaticPageKey)
}