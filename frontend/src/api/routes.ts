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
  admin: { approveUser: (id: number) => `/api/admin/users/${id}/approve` },
  adminEventEditor: {
    create: '/api/admin/events',
    update: (id: number) => `/api/admin/events/${id}`
  },
  equipmentOps: {
    issue: '/api/equipment/issue',
    return: '/api/equipment/return'
  }
}