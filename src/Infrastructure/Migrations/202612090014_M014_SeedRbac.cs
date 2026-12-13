using FluentMigrator;

namespace Infrastructure.Migrations;

[Migration(202612090014)]
public class M014_SeedRbac : Migration
{
    public override void Up()
    {
        Execute.Sql(@"
INSERT INTO public.access_page (page_key, name_page, description, route_path) VALUES
    ('home',            'Главная страница',          'Публичная главная страница клуба.',                    '/'),
    ('about',           'О клубе',                   'Публичная страница с описанием клуба.',                 '/about'),
    ('auth',            'Вход / регистрация',        'Страница аутентификации.',                              '/auth'),
    ('events',          'Список событий',            'Каталог событий с фильтрами.',                          '/events'),
    ('event_detail',    'Детали события',            'Страница события с описанием и программой.',            '/events/:id'),
    ('event_create',    'Создание события',          'Форма создания нового события.',                        '/events/new'),
    ('event_edit',      'Редактирование события',    'Форма редактирования события.',                         '/events/:id/edit'),
    ('registration',    'Заявка на событие',         'Форма подачи заявки на участие.',                       '/events/:id/register'),
    ('my_events',       'Мои события',               'События, на которые записан пользователь.',             '/profile/events'),
    ('profile',         'Личный кабинет',            'Профиль пользователя и настройки.',                     '/profile'),
    ('articles',        'Статьи',                    'Список статей и новостей клуба.',                       '/articles'),
    ('article_detail',  'Детали статьи',             'Полный текст статьи.',                                  '/articles/:slug'),
    ('article_create',  'Создание статьи',           'Форма создания новой статьи.',                          '/articles/new'),
    ('article_edit',    'Редактирование статьи',     'Форма редактирования статьи.',                          '/articles/:slug/edit'),
    ('albums',          'Фотоальбомы',               'Галерея фотоальбомов клуба.',                           '/albums'),
    ('album_detail',    'Детали альбома',            'Фотографии альбома.',                                   '/albums/:id'),
    ('album_create',    'Создание альбома',          'Загрузка и создание нового альбома.',                   '/albums/new'),
    ('admin_panel',     'Админ-панель',              'Панель администратора.',                                '/admin'),
    ('admin_users',     'Управление пользователями', 'Список пользователей, блокировки, роли.',               '/admin/users'),
    ('admin_approvals', 'Подтверждения заявок',      'Очередь заявок, требующих подтверждения.',             '/admin/approvals')
ON CONFLICT (page_key) DO UPDATE SET
    name_page = EXCLUDED.name_page,
    description = EXCLUDED.description,
    route_path = EXCLUDED.route_path;
");

        Execute.Sql(@"
INSERT INTO public.access_activity (activity_key, name_activity, description, http_method) VALUES
    ('view',    'Просмотр',              'Просмотр отдельного ресурса.',            'GET'),
    ('list',    'Список',                'Получение списка ресурсов.',              'GET'),
    ('create',  'Создание',              'Создание нового ресурса.',                'POST'),
    ('update',  'Обновление',            'Полное обновление ресурса.',              'PUT'),
    ('patch',   'Частичное обновление',  'Частичное обновление ресурса.',           'PATCH'),
    ('delete',  'Удаление',              'Удаление ресурса.',                       'DELETE'),
    ('confirm', 'Подтверждение',         'Подтверждение (заявки, email).',          'PATCH'),
    ('cancel',  'Отмена',                'Отмена ресурса (события, заявки).',       'PATCH'),
    ('approve', 'Одобрение',             'Одобрение заявки администратором.',       'PATCH'),
    ('reject',  'Отклонение',            'Отклонение заявки.',                      'PATCH'),
    ('manage',  'Управление',            'Административные действия над ресурсом.', 'POST')
ON CONFLICT (activity_key) DO UPDATE SET
    name_activity = EXCLUDED.name_activity,
    description = EXCLUDED.description,
    http_method = EXCLUDED.http_method;
");

        Execute.Sql(@"
INSERT INTO public.role_permission (role_id, access_page_id, access_activity_id, is_active)
SELECT r.id, p.id, a.id, true
FROM public.role r
CROSS JOIN public.access_page p
CROSS JOIN public.access_activity a
WHERE r.code = 'Guest'
  AND (
      (p.page_key IN ('home','about','auth') AND a.activity_key = 'view')
   OR (p.page_key = 'events'         AND a.activity_key = 'list')
   OR (p.page_key = 'event_detail'   AND a.activity_key = 'view')
   OR (p.page_key = 'articles'       AND a.activity_key = 'list')
   OR (p.page_key = 'article_detail' AND a.activity_key = 'view')
   OR (p.page_key = 'albums'         AND a.activity_key = 'list')
   OR (p.page_key = 'album_detail'   AND a.activity_key = 'view')
  )
ON CONFLICT (role_id, access_page_id, access_activity_id) DO UPDATE SET is_active = true;

INSERT INTO public.role_permission (role_id, access_page_id, access_activity_id, is_active)
SELECT r.id, p.id, a.id, true
FROM public.role r
CROSS JOIN public.access_page p
CROSS JOIN public.access_activity a
WHERE r.code = 'Member'
  AND (
      (p.page_key IN ('home','about','auth','events','articles','albums') AND a.activity_key IN ('view','list'))
   OR (p.page_key IN ('event_detail','article_detail','album_detail','my_events','profile') AND a.activity_key = 'view')
   OR (p.page_key = 'profile'      AND a.activity_key = 'update')
   OR (p.page_key = 'registration' AND a.activity_key = 'create')
  )
ON CONFLICT (role_id, access_page_id, access_activity_id) DO UPDATE SET is_active = true;

INSERT INTO public.role_permission (role_id, access_page_id, access_activity_id, is_active)
SELECT r.id, p.id, a.id, true
FROM public.role r
CROSS JOIN public.access_page p
CROSS JOIN public.access_activity a
WHERE r.code = 'Instructor'
  AND (
      (p.page_key IN ('home','about','auth','events','articles','albums') AND a.activity_key IN ('view','list'))
   OR (p.page_key IN ('event_detail','article_detail','album_detail','my_events','profile') AND a.activity_key = 'view')
   OR (p.page_key = 'profile' AND a.activity_key = 'update')
   OR (p.page_key = 'registration' AND a.activity_key = 'create')
   OR (p.page_key = 'event_create' AND a.activity_key = 'create')
   OR (p.page_key = 'event_edit'   AND a.activity_key IN ('update','delete'))
   OR (p.page_key = 'event_detail' AND a.activity_key = 'confirm')
   OR (p.page_key = 'registration' AND a.activity_key IN ('approve','reject','confirm'))
   OR (p.page_key = 'album_create' AND a.activity_key = 'create')
   OR (p.page_key = 'album_detail' AND a.activity_key = 'update')
  )
ON CONFLICT (role_id, access_page_id, access_activity_id) DO UPDATE SET is_active = true;

INSERT INTO public.role_permission (role_id, access_page_id, access_activity_id, is_active)
SELECT r.id, p.id, a.id, true
FROM public.role r
CROSS JOIN public.access_page p
CROSS JOIN public.access_activity a
WHERE r.code = 'Coach'
  AND (
      (p.page_key IN ('home','about','auth','events','articles','albums') AND a.activity_key IN ('view','list'))
   OR (p.page_key IN ('event_detail','article_detail','album_detail','my_events','profile') AND a.activity_key = 'view')
   OR (p.page_key = 'profile' AND a.activity_key = 'update')
   OR (p.page_key = 'registration' AND a.activity_key = 'create')
   OR (p.page_key = 'article_create' AND a.activity_key = 'create')
   OR (p.page_key = 'article_edit'   AND a.activity_key IN ('update','delete'))
  )
ON CONFLICT (role_id, access_page_id, access_activity_id) DO UPDATE SET is_active = true;

INSERT INTO public.role_permission (role_id, access_page_id, access_activity_id, is_active)
SELECT r.id, p.id, a.id, true
FROM public.role r
CROSS JOIN public.access_page p
CROSS JOIN public.access_activity a
WHERE r.code = 'Copywriter'
  AND (
      (p.page_key IN ('home','about','auth','events','articles','albums') AND a.activity_key IN ('view','list'))
   OR (p.page_key IN ('event_detail','article_detail','album_detail','my_events','profile') AND a.activity_key = 'view')
   OR (p.page_key = 'profile' AND a.activity_key = 'update')
   OR (p.page_key = 'registration' AND a.activity_key = 'create')
   OR (p.page_key = 'article_create' AND a.activity_key = 'create')
   OR (p.page_key = 'article_edit'   AND a.activity_key = 'update')
  )
ON CONFLICT (role_id, access_page_id, access_activity_id) DO UPDATE SET is_active = true;

INSERT INTO public.role_permission (role_id, access_page_id, access_activity_id, is_active)
SELECT r.id, p.id, a.id, true
FROM public.role r
CROSS JOIN public.access_page p
CROSS JOIN public.access_activity a
WHERE r.code = 'Admin'
ON CONFLICT (role_id, access_page_id, access_activity_id) DO UPDATE SET is_active = true;
");
    }

    public override void Down()
    {
        Execute.Sql("DELETE FROM public.role_permission;");
        Execute.Sql("DELETE FROM public.access_activity;");
        Execute.Sql("DELETE FROM public.access_page;");
    }
}
