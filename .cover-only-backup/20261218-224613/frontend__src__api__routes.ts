export const ROUTES = {
  health: '/health',
  auth: { register: '/api/auth/register', login: '/api/auth/login', logout: '/api/auth/logout', refresh: '/api/auth/refresh' },
  registrations: {
    create: '/api/registrations',
    approve: (id: number) => `/api/registrations/${id}/approve`,
    reject: (id: number) => `/api/registrations/${id}/reject`,
    cancel: (id: number) => `/api/registrations/${id}/cancel`,
    attendance: (id: number, sc: string) => `/api/registrations/${id}/attendance/${sc}`,
    bulkAttendance: (eventId: number, sc: string) => `/api/events/${eventId}/attendance/${sc}/bulk`,
    byEvent: (eventId: number) => `/api/events/${eventId}/registrations`,
    mine: '/api/my/registrations'
  },
  events: {
    list: '/api/events', upcoming: '/api/events/upcoming', past: '/api/events/past',
    byId: (id: number) => `/api/events/${id}`,
    albums: (eventId: number) => `/api/events/${eventId}/albums`,
    equipment: (eventId: number) => `/api/events/${eventId}/equipment`
  },
  articles: { list: '/api/articles', bySlug: (slug: string) => `/api/articles/${slug}` },
  albums: { list: '/api/albums', byId: (id: number) => `/api/albums/${id}`, photos: (id: number) => `/api/albums/${id}/photos` },
  equipment: { list: '/api/equipment', byId: (id: number) => `/api/equipment/${id}` },
  lookups: {
    roles: '/api/roles', tags: '/api/tags', locations: '/api/locations',
    locationById: (id: number) => `/api/locations/${id}`,
    eventTypes: '/api/event-types', difficultyLevels: '/api/difficulty-levels',
    sportCategories: '/api/sport-categories',
    page: (k: string) => `/api/pages/${k}`, contacts: '/api/contacts'
  },
  profile: { me: '/api/profile' },
  notifications: {
    list: '/api/notifications',
    unreadCount: '/api/notifications/unread-count',
    read: (id: number) => `/api/notifications/${id}/read`,
    readAll: '/api/notifications/read-all'
  },
  adminEvents: {
    create: '/api/admin/events',
    update: (id: number) => `/api/admin/events/${id}`,
    publish: (id: number) => `/api/admin/events/${id}/publish`,
    unpublish: (id: number) => `/api/admin/events/${id}/unpublish`,
    cancel: (id: number) => `/api/admin/events/${id}/cancel`,
    remove: (id: number) => `/api/admin/events/${id}`
  },
  entityImages: {
    articleList: (id: number) => `/api/articles/${id}/images`,
    eventList: (id: number) => `/api/events/${id}/images`,
    articleUpload: (id: number) => `/api/admin/articles/${id}/images`,
    eventUpload: (id: number) => `/api/admin/events/${id}/images`,
    articleDelete: (id: number) => `/api/admin/articles/images/${id}`,
    eventDelete: (id: number) => `/api/admin/events/images/${id}`,
    articleCover: (id: number, imageId: number) => `/api/admin/articles/${id}/images/${imageId}/cover`,
    eventCover: (id: number, imageId: number) => `/api/admin/events/${id}/images/${imageId}/cover`
  },
  admin: { approveUser: (id: number) => `/api/admin/users/${id}/approve` },
  adminEventEditor: {
    create: '/api/admin/events',
    update: (id: number) => `/api/admin/events/${id}`
  },
  equipmentOps: {
    issue: '/api/equipment/issue',
    return: '/api/equipment/return'
  },
  adminArticles: {
    list: '/api/admin/articles',
    byId: (id: number) => `/api/admin/articles/${id}`,
    create: '/api/admin/articles',
    publish: (id: number) => `/api/admin/articles/${id}/publish`,
    unpublish: (id: number) => `/api/admin/articles/${id}/unpublish`,
    remove: (id: number) => `/api/admin/articles/${id}`
  },
  adminPages: {
    list: '/api/admin/pages',
    update: (key: string) => `/api/admin/pages/${key}`
  },
  adminUsers: {
    list: '/api/admin/users',
    byId: (id: number) => `/api/admin/users/${id}`,
    update: (id: number) => `/api/admin/users/${id}`,
    block: (id: number) => `/api/admin/users/${id}/block`,
    unblock: (id: number) => `/api/admin/users/${id}/unblock`,
    confirmEmail: (id: number) => `/api/admin/users/${id}/confirm-email`,
    approve: (id: number) => `/api/admin/users/${id}/approve`,
    roles: (id: number) => `/api/admin/users/${id}/roles`,
    role: (id: number, roleId: number) => `/api/admin/users/${id}/roles/${roleId}`
  },
  adminRbac: {
    pages: '/api/admin/rbac/pages',
    activities: '/api/admin/rbac/activities',
    rolePermissions: (id: number) => `/api/admin/rbac/roles/${id}/permissions`
  },
  adminAlbums: {
    list: '/api/admin/albums',
    byId: (id: number) => `/api/admin/albums/${id}`,
    create: '/api/admin/albums',
    update: (id: number) => `/api/admin/albums/${id}`,
    publish: (id: number) => `/api/admin/albums/${id}/publish`,
    unpublish: (id: number) => `/api/admin/albums/${id}/unpublish`,
    remove: (id: number) => `/api/admin/albums/${id}`,
    cover: (id: number) => `/api/admin/albums/${id}/cover`,
    photos: (id: number) => `/api/admin/albums/${id}/photos`,
    upload: (id: number) => `/api/admin/albums/${id}/photos`,
    reorder: (id: number) => `/api/admin/albums/${id}/photos/reorder`
  },
  adminPhotos: {
    remove: (id: number) => `/api/admin/photos/${id}`
  }
}