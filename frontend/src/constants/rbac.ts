export const ADMIN_PAGE_ROLES: Record<string, string[]> = {
  'admin/events': ['Admin', 'Instructor'],
  'admin/articles': ['Admin', 'Coach', 'Copywriter'],
  'admin/media': ['Admin', 'Instructor', 'Coach', 'Copywriter'],
  'admin/equipment': ['Admin', 'Instructor'],
  'admin/users': ['Admin']
}
export const ADMIN_SECTION_LABELS: Record<string, string> = {
  'admin/events': 'События',
  'admin/articles': 'Статьи и тексты',
  'admin/media': 'Медиа',
  'admin/equipment': 'Снаряжение',
  'admin/users': 'Пользователи'
}
export const ROLE_DESCRIPTIONS: Record<string, string> = {
  Admin: 'Полный доступ к системе: все разделы, публикации, управление пользователями и ролями.',
  Instructor: 'Управление событиями: создание и редактирование, подтверждение заявок, отметка присутствия, снаряжение и альбомы своих выездов.',
  Coach: 'Наставник: методические статьи и тексты, работа с альбомами, обучение участников.',
  Copywriter: 'Создание и редактирование статей и новостей клуба, медиа и тексты сайта.',
  Member: 'Базовый доступ: просмотр событий, подача заявок, личный кабинет и уведомления.',
  Guest: 'Просмотр публичного контента: главная, события, публичные статьи и альбомы.'
}
export function hasAnyAdminRole(roles: string[]): boolean {
  return Object.values(ADMIN_PAGE_ROLES).some((a) => a.some((r) => roles.includes(r)))
}
export function firstAdminRoute(roles: string[]): string | null {
  for (const [key, allowed] of Object.entries(ADMIN_PAGE_ROLES)) {
    if (allowed.some((r) => roles.includes(r))) return '/' + key
  }
  return null
}
export function adminSectionsForRole(code: string): string[] {
  return Object.entries(ADMIN_PAGE_ROLES)
    .filter(([, roles]) => roles.includes(code))
    .map(([key]) => ADMIN_SECTION_LABELS[key] ?? key)
}