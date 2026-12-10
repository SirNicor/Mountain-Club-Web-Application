using FluentMigrator;

namespace MountainClub.Infrastructure.Migrations;

[Migration(202612090010)]
public class M010_SeedDictionaries : Migration
{
    public override void Up()
    {
        Execute.Sql(@"
INSERT INTO public.event_status (id, display_order, code, name, description)
VALUES
    (1, 1, 'Draft', 'лан', 'Событие подготовлено, но ещё не опубликовано.'),
    (2, 2, 'RegistrationOpen', 'егистрация открыта', 'риём заявок участников активен.'),
    (3, 3, 'RegistrationClosed', 'егистрация закрыта', 'риём заявок завершён.'),
    (4, 4, 'InProgress', 'роводится', 'Событие выполняется.'),
    (5, 5, 'Completed', 'авершено', 'Событие успешно завершено.'),
    (6, 6, 'Cancelled', 'тменено', 'Событие отменено.')
ON CONFLICT (code) DO NOTHING;
SELECT setval(pg_get_serial_sequence('public.event_status', 'id'), (SELECT MAX(id) FROM public.event_status));
INSERT INTO public.registration_status (id, display_order, code, name, description)
VALUES
    (1, 1, 'Pending', 'жидает', 'аявка ожидает подтверждения.'),
    (2, 2, 'Confirmed', 'одтверждена', 'частник подтверждён.'),
    (3, 3, 'Cancelled', 'тменена', 'аявка отменена.'),
    (4, 4, 'Rejected', 'тклонена', 'аявка отклонена.')
ON CONFLICT (code) DO NOTHING;
SELECT setval(pg_get_serial_sequence('public.registration_status', 'id'), (SELECT MAX(id) FROM public.registration_status));
INSERT INTO public.difficulty_level (id, min_experience_months, code, name, description, color_code)
VALUES
    (1, 0, 'Easy', 'ёгкий', 'ачальный уровень без обязательного опыта.', '#2E7D32'),
    (2, 6, 'Medium', 'Средний', 'Требуется базовая подготовка.', '#F9A825'),
    (3, 12, 'Hard', 'Сложный', 'Требуется устойчивый опыт.', '#C62828'),
    (4, 24, 'Expert', 'кспертный', 'аксимальный уровень сложности.', '#4A148C')
ON CONFLICT (code) DO NOTHING;
SELECT setval(pg_get_serial_sequence('public.difficulty_level', 'id'), (SELECT MAX(id) FROM public.difficulty_level));
INSERT INTO public.event_type (id, code, name, description)
VALUES
    (1, 'Hike', 'оход', 'ногодневный или однодневный маршрут.'),
    (2, 'Climb', 'осхождение', 'одъём на вершину или скальный маршрут.'),
    (3, 'Training', 'Тренировка', 'чебное занятие клуба.'),
    (4, 'Competition', 'Соревнование', 'Спортивное соревнование.'),
    (5, 'Lecture', 'екция', 'Теоретическое занятие.')
ON CONFLICT (code) DO NOTHING;
SELECT setval(pg_get_serial_sequence('public.event_type', 'id'), (SELECT MAX(id) FROM public.event_type));
INSERT INTO public.sport_category (id, display_order, code, name, icon_url, description)
VALUES
    (1, 1, 'Mountaineering', 'льпинизм', NULL, 'ысокогорные восхождения и альпинистские сборы.'),
    (2, 2, 'RockClimbing', 'Скалолазание', NULL, 'азание по естественному и искусственному рельефу.'),
    (3, 3, 'Hiking', 'еший туризм', NULL, 'оходы и пешеходные маршруты.'),
    (4, 4, 'Ski', 'орнолыжный', NULL, 'орнолыжные тренировки и выезды.')
ON CONFLICT (code) DO NOTHING;
SELECT setval(pg_get_serial_sequence('public.sport_category', 'id'), (SELECT MAX(id) FROM public.sport_category));
INSERT INTO public.role (id, access_level, is_active, code, name, description)
VALUES
    (1, 100, true, 'Admin', 'дминистратор', 'олный доступ к системе.'),
    (2, 50, true, 'Instructor', 'нструктор', 'правление событиями и участниками.'),
    (3, 10, true, 'Member', 'частник клуба', 'азовый доступ участника.')
ON CONFLICT (code) DO NOTHING;
SELECT setval(pg_get_serial_sequence('public.role', 'id'), (SELECT MAX(id) FROM public.role));
");
    }

    public override void Down()
    {
        Execute.Sql(@"
DELETE FROM public.role WHERE code IN ('Admin', 'Instructor', 'Member');
DELETE FROM public.sport_category WHERE code IN ('Mountaineering', 'RockClimbing', 'Hiking', 'Ski');
DELETE FROM public.event_type WHERE code IN ('Hike', 'Climb', 'Training', 'Competition', 'Lecture');
DELETE FROM public.difficulty_level WHERE code IN ('Easy', 'Medium', 'Hard', 'Expert');
DELETE FROM public.registration_status WHERE code IN ('Pending', 'Confirmed', 'Cancelled', 'Rejected');
DELETE FROM public.event_status WHERE code IN ('Draft', 'RegistrationOpen', 'RegistrationClosed', 'InProgress', 'Completed', 'Cancelled');
");
    }
}