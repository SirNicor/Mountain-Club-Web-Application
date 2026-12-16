# RBAC-матрица

Источник: миграции M014, M020, M021, M023, M024, M025, M027.
Роли: Admin, Instructor, Member, Guest, Copywriter, Coach.
Admin имеет ВСЕ страницы × ВСЕ активности (кросс-джойн M014 + досевы M020/M021/M025/M027).

## Публичные / общие страницы
| Страница | Guest | Member | Instructor | Coach | Copywriter |
|---|---|---|---|---|---|
| home/about/auth | view | view,list | view,list | view,list | view,list |
| events | list | view,list | view,list | view,list | view,list |
| event_detail | view | view | view,confirm | view | view |
| articles / article_detail | list / view | list / view | list / view | list / view | list / view |
| albums / album_detail | list / view | list / view | list / view,update | list / view | list / view |
| my_events | — | view | view | view | view |
| profile | — | view,update | view,update | view,update | view,update |
| registration | — | create | create,approve,reject,confirm,list,mark_attendance | create | create |
| notifications | — | view,list,update | view,list,update | view,list,update | view,list,update |

## Создание/редактирование контента
| Страница | Instructor | Coach | Copywriter |
|---|---|---|---|
| event_create | create | — | — |
| event_edit | update,delete | — | — |
| article_create | — | create | create |
| article_edit | — | update,delete | update |
| album_create | create | — | — |

## Админ-страницы
| Страница | Instructor | Coach | Copywriter | Admin |
|---|---|---|---|---|
| admin_events | view,list,create,update,publish | — | — | все |
| admin_articles | — | view,list,create,update,delete,publish | create,update,list,view,publish | все |
| admin_albums | create,update,upload,list,view,publish | create,update,upload,list,view,publish | view,list,create,update,delete,publish,upload | все |
| admin_lookups | — | — | — | все |
| admin_users | — | — | — | все |
| admin_approvals | — | — | — | все |
| admin_audit | — | — | — | все |
| admin_panel | — | — | — | все |

Примечание: справочники вынесены на отдельную `admin_lookups` (только Admin), т.к. Instructor
имеет `admin_events × create` и иначе мог бы создавать справочники (см. tz-delta E5).