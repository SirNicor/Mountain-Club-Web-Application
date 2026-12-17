import { createRouter, createWebHistory, RouteRecordRaw } from 'vue-router'
import { useAuthStore } from '@/stores/auth'
import { ADMIN_PAGE_ROLES } from '@/constants/rbac'
import PublicLayout from '@/layouts/PublicLayout.vue'
import AdminLayout from '@/layouts/AdminLayout.vue'
import StubView from '@/views/stub/StubView.vue'

const routes: RouteRecordRaw[] = [
  { path: '/', component: PublicLayout, children: [
    { path: '', name: 'home', component: () => import('@/views/HomeView.vue') },
    { path: 'about', name: 'about', component: () => import('@/views/AboutView.vue') },
    { path: 'about/:direction', name: 'about-direction', component: () => import('@/views/AboutDirectionView.vue') },
    { path: 'events', name: 'events', component: () => import('@/views/EventsView.vue') },
    { path: 'events/:id', name: 'event-details', component: () => import('@/views/EventDetailView.vue') },
    { path: 'media', name: 'media', component: StubView, props: { title: 'Медиа' } },
    { path: 'media/:id', name: 'media-details', component: StubView, props: (r) => ({ title: `Альбом #${r.params.id}` }) },
    { path: 'glossary', name: 'glossary', component: StubView, props: { title: 'Снаряжение и теория' } },
    { path: 'glossary/:slug', name: 'glossary-article', component: StubView, props: (r) => ({ title: `Статья: ${r.params.slug}` }) },
    { path: 'login', name: 'login', component: () => import('@/views/LoginView.vue') },
    { path: 'register', name: 'register', component: () => import('@/views/RegisterView.vue') },
    { path: 'profile', name: 'profile', meta: { requiresAuth: true }, component: StubView, props: { title: 'Личный кабинет' } }
  ]},
  { path: '/admin', component: AdminLayout, meta: { requiresAuth: true }, children: [
    { path: '', name: 'admin-index', redirect: () => {
      const auth = useAuthStore()
      if (!auth.accessToken) return { name: 'login', query: { redirect: '/admin' } }
      const first = Object.entries(ADMIN_PAGE_ROLES).find(([, roles]) => roles.some((r) => auth.roles.includes(r)))
      return first ? `/${first[0]}` : { name: 'forbidden' }
    } },
    { path: 'events', name: 'admin-events', meta: { adminPage: 'admin/events' }, component: StubView, props: { title: 'Админ: события' } },
    { path: 'events/:id/edit', name: 'admin-event-edit', meta: { adminPage: 'admin/events' }, component: StubView, props: (r) => ({ title: `Админ: событие #${r.params.id}` }) },
    { path: 'events/:id/registrations', name: 'admin-event-registrations', meta: { adminPage: 'admin/events' }, component: StubView, props: (r) => ({ title: `Админ: заявки события #${r.params.id}` }) },
    { path: 'articles', name: 'admin-articles', meta: { adminPage: 'admin/articles' }, component: StubView, props: { title: 'Админ: статьи' } },
    { path: 'articles/:id/edit', name: 'admin-article-edit', meta: { adminPage: 'admin/articles' }, component: StubView, props: (r) => ({ title: `Админ: статья #${r.params.id}` }) },
    { path: 'users', name: 'admin-users', meta: { adminPage: 'admin/users' }, component: StubView, props: { title: 'Админ: пользователи' } },
    { path: 'media', name: 'admin-media', meta: { adminPage: 'admin/media' }, component: StubView, props: { title: 'Админ: медиа' } },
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