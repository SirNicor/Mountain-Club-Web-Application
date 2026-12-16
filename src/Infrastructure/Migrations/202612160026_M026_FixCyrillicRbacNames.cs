using FluentMigrator;

namespace Infrastructure.Migrations;

[Migration(202612160026)]
public class M026_FixCyrillicRbacNames : Migration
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
    }

    public override void Down()
    {
        // Косметический фикс отображаемых подписей: откат не предусмотрен.
    }
}