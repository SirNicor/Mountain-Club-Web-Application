using FluentMigrator;

namespace Infrastructure.Migrations;

[Migration(202612090020)]
public class M020_RbacMatrixAndAttendanceStatuses : Migration
{
    public override void Up()
    {
        Execute.Sql(@"
INSERT INTO public.registration_status (id, display_order, code, name, description)
VALUES
    (5, 5, 'Attended', 'Присутствовал', 'Участник подтвердил присутствие на мероприятии.'),
    (6, 6, 'NoShow', 'Неявка', 'Участник не явился на мероприятие.')
ON CONFLICT (code) DO UPDATE SET
    display_order = EXCLUDED.display_order,
    name = EXCLUDED.name,
    description = EXCLUDED.description;

SELECT setval(pg_get_serial_sequence('public.registration_status', 'id'),
              (SELECT MAX(id) FROM public.registration_status));
");

        Execute.Sql(@"
INSERT INTO public.access_page (page_key, name_page, description, route_path) VALUES
    ('admin_events', 'Администрирование мероприятий', 'CRUD мероприятий, публикация, отмена.', '/admin/events'),
    ('admin_articles', 'Администрирование статей', 'CRUD статей, публикация.', '/admin/articles'),
    ('admin_albums', 'Администрирование альбомов', 'CRUD фотоальбомов, публикация, загрузка фото.', '/admin/albums'),
    ('admin_audit', 'Журнал аудита', 'Просмотр журнала аудита.', '/admin/audit'),
    ('notifications', 'Уведомления', 'Лента уведомлений пользователя.', '/profile/notifications')
ON CONFLICT (page_key) DO UPDATE SET
    name_page = EXCLUDED.name_page,
    description = EXCLUDED.description,
    route_path = EXCLUDED.route_path;
");

        Execute.Sql(@"
INSERT INTO public.access_activity (activity_key, name_activity, description, http_method) VALUES
    ('publish', 'Публикация', 'Публикация или снятие с публикации.', 'PATCH'),
    ('upload', 'Загрузка', 'Загрузка медиафайлов.', 'POST'),
    ('mark_attendance', 'Отметка присутствия', 'Отметка присутствия или неявки участника.', 'PATCH')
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
WHERE r.code = 'Copywriter'
  AND p.page_key = 'admin_albums'
  AND a.activity_key IN ('view', 'list', 'create', 'update', 'delete', 'publish', 'upload')
ON CONFLICT (role_id, access_page_id, access_activity_id) DO UPDATE SET is_active = true;
");

        Execute.Sql(@"
INSERT INTO public.role_permission (role_id, access_page_id, access_activity_id, is_active)
SELECT r.id, p.id, a.id, true
FROM public.role r
CROSS JOIN public.access_page p
CROSS JOIN public.access_activity a
WHERE r.code = 'Instructor'
  AND (
       (p.page_key = 'admin_events' AND a.activity_key IN ('view', 'list', 'create', 'update', 'publish'))
    OR (p.page_key IN ('events', 'registration') AND a.activity_key IN ('confirm', 'mark_attendance'))
  )
ON CONFLICT (role_id, access_page_id, access_activity_id) DO UPDATE SET is_active = true;
");

        Execute.Sql(@"
INSERT INTO public.role_permission (role_id, access_page_id, access_activity_id, is_active)
SELECT r.id, p.id, a.id, true
FROM public.role r
CROSS JOIN public.access_page p
CROSS JOIN public.access_activity a
WHERE r.code = 'Coach'
  AND p.page_key = 'admin_articles'
  AND a.activity_key IN ('view', 'list', 'create', 'update', 'delete', 'publish')
ON CONFLICT (role_id, access_page_id, access_activity_id) DO UPDATE SET is_active = true;
");

        Execute.Sql(@"
INSERT INTO public.role_permission (role_id, access_page_id, access_activity_id, is_active)
SELECT r.id, p.id, a.id, true
FROM public.role r
CROSS JOIN public.access_page p
CROSS JOIN public.access_activity a
WHERE r.code IN ('Member', 'Instructor', 'Coach', 'Copywriter')
  AND p.page_key = 'notifications'
  AND a.activity_key IN ('view', 'list')
ON CONFLICT (role_id, access_page_id, access_activity_id) DO UPDATE SET is_active = true;
");

        Execute.Sql(@"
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
        Execute.Sql(@"
DELETE FROM public.role_permission rp
USING public.access_page p, public.access_activity a
WHERE rp.access_page_id = p.id
  AND rp.access_activity_id = a.id
  AND (
       p.page_key IN ('admin_events', 'admin_articles', 'admin_albums', 'admin_audit', 'notifications')
    OR a.activity_key IN ('publish', 'upload', 'mark_attendance')
  );
");

        Execute.Sql(@"
DELETE FROM public.access_page
WHERE page_key IN ('admin_events', 'admin_articles', 'admin_albums', 'admin_audit', 'notifications');

DELETE FROM public.access_activity
WHERE activity_key IN ('publish', 'upload', 'mark_attendance');

DELETE FROM public.registration_status
WHERE code IN ('Attended', 'NoShow');
");

        Execute.Sql(@"
SELECT setval(pg_get_serial_sequence('public.registration_status', 'id'),
              (SELECT MAX(id) FROM public.registration_status));
");
    }
}