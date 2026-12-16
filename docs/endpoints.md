# Каталог эндпоинтов

Базовый URL: http://localhost:5220. Auth = Bearer JWT (access). RBAC = страница × активность.

## Auth
| Метод | Путь | RBAC |
|---|---|---|
| POST | /api/auth/register | public |
| POST | /api/auth/login | public |
| POST | /api/auth/refresh | cookie |
| POST | /api/auth/logout | cookie |

## Events
| GET | /api/events | events×list |
| GET | /api/events/upcoming | events×list |
| GET | /api/events/past | events×list |
| GET | /api/events/{id} | event_detail×view |
| POST | /api/admin/events | admin_events×create |
| PUT | /api/admin/events/{id} | admin_events×update |
| PATCH | /api/admin/events/{id}/publish | admin_events×publish |
| PATCH | /api/admin/events/{id}/unpublish | admin_events×publish |
| PATCH | /api/admin/events/{id}/cancel | admin_events×cancel |
| DELETE | /api/admin/events/{id} | admin_events×delete |

## Registrations
| POST | /api/registrations | registration×create |
| GET | /api/my/registrations | my_events×view |
| GET | /api/events/{eventId}/registrations | registration×list |
| PATCH | /api/registrations/{id}/approve | registration×approve |
| PATCH | /api/registrations/{id}/reject | registration×reject |
| PATCH | /api/registrations/{id}/cancel | (owner) |
| PATCH | /api/registrations/{id}/attendance/{statusCode} | registration×mark_attendance |
| PATCH | /api/events/{eventId}/attendance/{statusCode}/bulk | registration×mark_attendance |

## Articles
| GET | /api/articles | articles×list |
| GET | /api/articles/{slug} | article_detail×view |
| GET | /api/admin/articles | admin_articles×list |
| GET | /api/admin/articles/{id} | admin_articles×view |
| POST | /api/admin/articles | admin_articles×create |
| PATCH | /api/admin/articles/{id}/publish | admin_articles×publish |
| PATCH | /api/admin/articles/{id}/unpublish | admin_articles×publish |
| DELETE | /api/admin/articles/{id} | admin_articles×delete |

## Albums / Photos
| GET | /api/albums | albums×list |
| GET | /api/albums/{id} | album_detail×view |
| GET | /api/albums/{id}/photos | album_detail×view |
| GET | /api/events/{eventId}/albums | albums×list |
| GET | /api/admin/albums | admin_albums×list |
| GET | /api/admin/albums/{id} | admin_albums×view |
| POST | /api/admin/albums | admin_albums×create |
| PUT | /api/admin/albums/{id} | admin_albums×update |
| PATCH | /api/admin/albums/{id}/publish | admin_albums×publish |
| PATCH | /api/admin/albums/{id}/unpublish | admin_albums×publish |
| DELETE | /api/admin/albums/{id} | admin_albums×delete |
| PATCH | /api/admin/albums/{id}/cover | admin_albums×update |
| GET | /api/admin/albums/{id}/photos | admin_albums×view |
| POST | /api/admin/albums/{id}/photos (multipart) | admin_albums×upload |
| DELETE | /api/admin/photos/{id} | admin_albums×delete |
| PATCH | /api/admin/albums/{id}/photos/reorder | admin_albums×update |

## Equipment
| GET | /api/equipment | events×list |
| GET | /api/equipment/{id} | event_detail×view |
| GET | /api/events/{eventId}/equipment | event_detail×view |
| POST | /api/equipment/reserve | registration×create |
| POST | /api/equipment/release | registration×cancel |
| POST | /api/equipment/issue | registration×mark_attendance |
| POST | /api/equipment/return | registration×mark_attendance |
| GET | /api/admin/equipment | admin_events×list |
| POST | /api/admin/equipment | admin_events×create |
| PUT | /api/admin/equipment/{id} | admin_events×update |
| PATCH | /api/admin/equipment/{id}/activate | admin_events×publish |
| PATCH | /api/admin/equipment/{id}/deactivate | admin_events×publish |

## Lookups
| GET | /api/tags, /api/locations, /api/locations/{id}, /api/event-types, /api/difficulty-levels, /api/sport-categories, /api/contacts, /api/roles, /api/pages/{pageKey} | events×list / event_detail×view |
| POST/PUT/DELETE | /api/admin/tags[...], /api/admin/locations[...] | admin_lookups×create/update/delete |
| GET | /api/admin/pages, /api/admin/contacts | admin_lookups×list |
| PUT | /api/admin/pages/{pageKey}, /api/admin/contacts/{id} | admin_lookups×update |
| POST | /api/admin/contacts | admin_lookups×create |
| DELETE | /api/admin/contacts/{id} | admin_lookups×delete |

## Admin Users / Profile / Approvals
| GET | /api/admin/users | admin_users×list |
| GET | /api/admin/users/{id} | admin_users×view |
| PUT | /api/admin/users/{id} | admin_users×update |
| PATCH | /api/admin/users/{id}/block | admin_users×manage |
| PATCH | /api/admin/users/{id}/unblock | admin_users×manage |
| PATCH | /api/admin/users/{id}/confirm-email | admin_users×manage |
| POST | /api/admin/users/{id}/roles | admin_users×manage |
| DELETE | /api/admin/users/{id}/roles/{roleId} | admin_users×manage |
| PUT | /api/admin/users/{id}/roles | admin_users×manage |
| PATCH | /api/admin/users/{userId}/approve | admin_approvals×approve |
| GET | /api/profile | (self) |
| PUT | /api/profile | (self) |

## Admin Audit
| GET | /api/admin/audit | admin_audit×list |
| GET | /api/admin/audit/{id} | admin_audit×view |

## Notifications
| GET | /api/notifications | notifications×list |
| GET | /api/notifications/unread-count | notifications×view |
| PATCH | /api/notifications/{id}/read | notifications×update |
| PATCH | /api/notifications/read-all | notifications×update |