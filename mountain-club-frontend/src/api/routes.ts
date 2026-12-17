export const API_ROUTES = {
  auth: { login: '/auth/login', register: '/auth/register', logout: '/auth/logout', refresh: '/auth/refresh' },
  registrations: { create: '/registrations' },
  events: { list: '/events', details: (id: string|number) => `/events/${id}`, mine: '/events/mine' },
  references: { get: (type: string) => `/references/${type}` }
};