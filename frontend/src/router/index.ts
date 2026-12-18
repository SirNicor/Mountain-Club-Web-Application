import { createRouter, createWebHistory, RouteRecordRaw } from 'vue-router'
import { useAuthStore } from '@/stores/auth'
import { ADMIN_PAGE_ROLES } from '@/constants/rbac'
import PublicLayout from '@/layouts/PublicLayout.vue'
import AdminLayout from '@/layouts/AdminLayout.vue'
import StubView from '@/views/stub/StubView.vue'
import AdminAlbumEditView from '@/views/admin/AdminAlbumEditView.vue'
import AdminMediaView from '@/views/admin/AdminMediaView.vue'
import AdminUsersView from '@/views/admin/AdminUsersView.vue'
import AdminArticleEditView from '@/views/admin/AdminArticleEditView.vue'
import AdminArticlesView from '@/views/admin/AdminArticlesView.vue'
import AdminEventEditView from '@/views/admin/AdminEventEditView.vue'

const routes: RouteRecordRaw[] = [
  { path: '/', component: PublicLayout, children: [
    { path: '', name: 'home', component: () => import('@/views/HomeView.vue') },
    { path: 'about', name: 'about', component: () => import('@/views/AboutView.vue') },
    { path: 'about/:direction', name: 'about-direction', component: () => import('@/views/AboutDirectionView.vue') },
    { path: 'events', name: 'events', component: () => import('@/views/EventsView.vue') },
    { path: 'events/:id', name: 'event-details', component: () => import('@/views/EventDetailView.vue') },
    { path: 'media', name: 'media', component: () => import('@/views/MediaView.vue') },
    { path: 'media/:id', name: 'media-details', component: () => import('@/views/AlbumView.vue'), props: (r) => ({ id: Number(r.params.id) }) },
    { path: 'glossary', name: 'glossary', component: () => import('@/views/GlossaryView.vue') },
    { path: 'glossary/:slug', name: 'glossary-article', component: () => import('@/views/ArticleView.vue'), props: true },
    { path: 'login', name: 'login', component: () => import('@/views/LoginView.vue') },
    { path: 'register', name: 'register', component: () => import('@/views/RegisterView.vue') },
    { path: 'profile', name: 'profile', meta: { requiresAuth: true }, component: () => import('@/views/ProfileView.vue') }
  ]},
  { path: '/admin', component: AdminLayout, meta: { requiresAuth: true }, children: [
    { path: '', name: 'admin-index', redirect: () => {
      const auth = useAuthStore()
      if (!auth.accessToken) return { name: 'login', query: { redirect: '/admin' } }
      const first = Object.entries(ADMIN_PAGE_ROLES).find(([, roles]) => roles.some((r) => auth.roles.includes(r)))
      return first ? `/${first[0]}` : { name: 'forbidden' }
    } },
    { path: 'events', name: 'admin-events', meta: { adminPage: 'admin/events' }, component: () => import('@/views/admin/AdminEventsView.vue') },
    { path: 'events/create', name: 'admin-event-create', meta: { adminPage: 'admin/events' }, component: AdminEventEditView, props: { title: 'Создание события', note: 'Форма создания — этап P11.' } },
    { path: 'events/:id/edit', name: 'admin-event-edit', meta: { adminPage: 'admin/events' }, component: AdminEventEditView, props: (r) => ({ title: `Админ: событие #${r.params.id}`, note: 'Форма редактирования — этап P11.' }) },
    { path: 'events/:id/registrations', name: 'admin-event-registrations', meta: { adminPage: 'admin/events' }, component: () => import('@/views/admin/AdminEventRegistrationsView.vue'), props: (r) => ({ id: Number(r.params.id) }) },
    { path: 'articles', name: 'admin-articles', meta: { adminPage: 'admin/articles' }, component: AdminArticlesView, props: { title: 'Админ: статьи' } },
    { path: 'articles/:id/edit', name: 'admin-article-edit', meta: { adminPage: 'admin/articles' }, component: AdminArticleEditView, props: (r) => ({ title: `Админ: статья #${r.params.id}` }) },
    { path: 'articles/new', name: 'admin-article-new', component: AdminArticleEditView, meta: { adminPage: 'admin/articles' } },
    { path: 'users', name: 'admin-users', meta: { adminPage: 'admin/users' }, component: AdminUsersView, props: { title: 'Админ: пользователи' } },
    { path: 'media', name: 'admin-media', meta: { adminPage: 'admin/media' }, component: AdminMediaView, props: { title: 'Админ: медиа' } },
    { path: 'media/:id/edit', name: 'admin-album-edit', component: AdminAlbumEditView, meta: { adminPage: 'admin/media' } },
    { path: 'equipment', name: 'admin-equipment', meta: { adminPage: 'admin/equipment' }, component: StubView, props: { title: 'Админ: снаряжение' } }
  ]},
  { path: '/dev/health', name: 'dev-health', component: () => import('@/views/DevHealthView.vue') },
  { path: '/403', name: 'forbidden', component: () => import('@/views/ForbiddenView.vue') },
  { path: '/:pathMatch(.*)*', name: 'not-found', component: () => import('@/views/NotFoundView.vue') }
]

export const router = createRouter({
  history: createWebHistory(),
  routes,
  scrollBehavior(to, from, savedPosition) {
    if (savedPosition) return savedPosition
    if (to.hash) return { el: to.hash, behavior: 'smooth' }
    return { top: 0, left: 0, behavior: 'instant' }
  }
})
router.beforeEach((to) => {
  const auth = useAuthStore()
  if (to.matched.some((m) => m.meta.requiresAuth) && !auth.accessToken)
    return { name: 'login', query: { redirect: to.fullPath } }
  const page = to.matched.map((m) => m.meta.adminPage as string | undefined).find(Boolean)
  if (page) {
    const a = ADMIN_PAGE_ROLES[page] ?? []
    if (!a.some((r) => auth.roles.includes(r))) return { name: 'forbidden' }
  }
  return true
})
