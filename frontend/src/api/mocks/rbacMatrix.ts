// MOCK: удалить после готовности backend (зеркало M014 + M020 + M024)
import type { RbacActivityDto, RbacPageDto, RbacPermissionDto } from '../types'

export const RBAC_PAGES: RbacPageDto[] = [
  { id: 1, pageKey: 'home', name: 'Главная страница', routePath: '/' },
  { id: 2, pageKey: 'about', name: 'О клубе', routePath: '/about' },
  { id: 3, pageKey: 'auth', name: 'Вход / регистрация', routePath: '/auth' },
  { id: 4, pageKey: 'events', name: 'Список событий', routePath: '/events' },
  { id: 5, pageKey: 'event_detail', name: 'Детали события', routePath: '/events/:id' },
  { id: 6, pageKey: 'event_create', name: 'Создание события', routePath: '/events/new' },
  { id: 7, pageKey: 'event_edit', name: 'Редактирование события', routePath: '/events/:id/edit' },
  { id: 8, pageKey: 'registration', name: 'Заявка на событие', routePath: '/events/:id/register' },
  { id: 9, pageKey: 'my_events', name: 'Мои события', routePath: '/profile/events' },
  { id: 10, pageKey: 'profile', name: 'Личный кабинет', routePath: '/profile' },
  { id: 11, pageKey: 'articles', name: 'Статьи', routePath: '/articles' },
  { id: 12, pageKey: 'article_detail', name: 'Детали статьи', routePath: '/articles/:slug' },
  { id: 13, pageKey: 'article_create', name: 'Создание статьи', routePath: '/articles/new' },
  { id: 14, pageKey: 'article_edit', name: 'Редактирование статьи', routePath: '/articles/:slug/edit' },
  { id: 15, pageKey: 'albums', name: 'Фотоальбомы', routePath: '/albums' },
  { id: 16, pageKey: 'album_detail', name: 'Детали альбома', routePath: '/albums/:id' },
  { id: 17, pageKey: 'album_create', name: 'Создание альбома', routePath: '/albums/new' },
  { id: 18, pageKey: 'admin_panel', name: 'Админ-панель', routePath: '/admin' },
  { id: 19, pageKey: 'admin_users', name: 'Управление пользователями', routePath: '/admin/users' },
  { id: 20, pageKey: 'admin_approvals', name: 'Подтверждения заявок', routePath: '/admin/approvals' },
  { id: 21, pageKey: 'admin_events', name: 'Администрирование мероприятий', routePath: '/admin/events' },
  { id: 22, pageKey: 'admin_articles', name: 'Администрирование статей', routePath: '/admin/articles' },
  { id: 23, pageKey: 'admin_albums', name: 'Администрирование альбомов', routePath: '/admin/albums' },
  { id: 24, pageKey: 'admin_audit', name: 'Журнал аудита', routePath: '/admin/audit' },
  { id: 25, pageKey: 'notifications', name: 'Уведомления', routePath: '/profile/notifications' }
]

export const RBAC_ACTIVITIES: RbacActivityDto[] = [
  { id: 1, activityKey: 'view', name: 'Просмотр', httpMethod: 'GET' },
  { id: 2, activityKey: 'list', name: 'Список', httpMethod: 'GET' },
  { id: 3, activityKey: 'create', name: 'Создание', httpMethod: 'POST' },
  { id: 4, activityKey: 'update', name: 'Обновление', httpMethod: 'PUT' },
  { id: 5, activityKey: 'patch', name: 'Частичное обновление', httpMethod: 'PATCH' },
  { id: 6, activityKey: 'delete', name: 'Удаление', httpMethod: 'DELETE' },
  { id: 7, activityKey: 'confirm', name: 'Подтверждение', httpMethod: 'PATCH' },
  { id: 8, activityKey: 'cancel', name: 'Отмена', httpMethod: 'PATCH' },
  { id: 9, activityKey: 'approve', name: 'Одобрение', httpMethod: 'PATCH' },
  { id: 10, activityKey: 'reject', name: 'Отклонение', httpMethod: 'PATCH' },
  { id: 11, activityKey: 'manage', name: 'Управление', httpMethod: 'POST' },
  { id: 12, activityKey: 'publish', name: 'Публикация', httpMethod: 'PATCH' },
  { id: 13, activityKey: 'upload', name: 'Загрузка', httpMethod: 'POST' },
  { id: 14, activityKey: 'mark_attendance', name: 'Отметка присутствия', httpMethod: 'PATCH' }
]

const PUBLIC_READ: [string, string][] = [
  ['home', 'view'], ['about', 'view'], ['events', 'list'], ['event_detail', 'view'],
  ['articles', 'list'], ['article_detail', 'view'], ['albums', 'list'], ['album_detail', 'view']
]
const MEMBER_EXTRA: [string, string][] = [
  ['auth', 'view'], ['registration', 'create'], ['registration', 'cancel'], ['my_events', 'view'],
  ['profile', 'view'], ['profile', 'update'], ['notifications', 'view'], ['notifications', 'list']
]
const ALBUM_MANAGE: [string, string][] = [
  ['admin_albums', 'view'], ['admin_albums', 'list'], ['admin_albums', 'create'],
  ['admin_albums', 'update'], ['admin_albums', 'upload'], ['admin_albums', 'publish']
]
const INSTRUCTOR_EXTRA: [string, string][] = [
  ['event_create', 'view'], ['event_create', 'create'], ['event_edit', 'view'], ['event_edit', 'update'],
  ['registration', 'list'], ['registration', 'approve'], ['registration', 'reject'],
  ['registration', 'confirm'], ['registration', 'mark_attendance'], ['events', 'confirm'],
  ['admin_events', 'view'], ['admin_events', 'list'], ['admin_events', 'create'],
  ['admin_events', 'update'], ['admin_events', 'publish'], ...ALBUM_MANAGE
]
const COACH_EXTRA: [string, string][] = [
  ['admin_articles', 'view'], ['admin_articles', 'list'], ['admin_articles', 'create'],
  ['admin_articles', 'update'], ['admin_articles', 'delete'], ['admin_articles', 'publish'],
  ['article_create', 'view'], ['article_create', 'create'], ['article_edit', 'view'], ['article_edit', 'update'],
  ...ALBUM_MANAGE
]
const COPYWRITER_EXTRA: [string, string][] = [
  ['admin_articles', 'view'], ['admin_articles', 'list'], ['admin_articles', 'create'],
  ['admin_articles', 'update'], ['admin_articles', 'publish'],
  ['article_create', 'view'], ['article_create', 'create'], ['article_edit', 'view'], ['article_edit', 'update'],
  ...ALBUM_MANAGE, ['admin_albums', 'delete']
]

const key = (p: string, a: string) => `${p}|${a}`
const store = new Map<number, Set<string>>()
function seed(roleId: number, pairs: [string, string][]) { store.set(roleId, new Set(pairs.map(([p, a]) => key(p, a)))) }
seed(1, RBAC_PAGES.flatMap((p) => RBAC_ACTIVITIES.map((a) => [p.pageKey, a.activityKey] as [string, string])))
seed(2, [...PUBLIC_READ, ...MEMBER_EXTRA, ...INSTRUCTOR_EXTRA])
seed(3, [...PUBLIC_READ, ...MEMBER_EXTRA])
seed(4, [...PUBLIC_READ, ['auth', 'view']])
seed(5, [...PUBLIC_READ, ...MEMBER_EXTRA, ...COPYWRITER_EXTRA])
seed(6, [...PUBLIC_READ, ...MEMBER_EXTRA, ...COACH_EXTRA])

export function getRolePermissions(roleId: number): RbacPermissionDto[] {
  const set = store.get(roleId) ?? new Set<string>()
  return Array.from(set).map((k) => { const [pageKey, activityKey] = k.split('|'); return { pageKey, activityKey } })
}
export function setRolePermissions(roleId: number, permissions: RbacPermissionDto[]) {
  store.set(roleId, new Set(permissions.map((p) => key(p.pageKey, p.activityKey))))
}