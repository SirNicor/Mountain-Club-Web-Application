using FluentMigrator;

namespace MountainClub.Infrastructure.Migrations;

[Migration(202612090011)]
public class M011_SeedTestData : Migration
{
    public override void Up()
    {
        Execute.Sql(@"
INSERT INTO public.role (code, name, description, access_level, is_active)
VALUES
    ('Guest', 'ость', 'Тестовая роль гостя.', 0, true),
    ('Copywriter', 'опирайтер', 'Тестовая роль копирайтера.', 20, true),
    ('Coach', 'Тренер', 'Тестовая роль тренера.', 60, true)
ON CONFLICT (code) DO UPDATE SET
    name = EXCLUDED.name,
    description = EXCLUDED.description,
    access_level = EXCLUDED.access_level,
    is_active = EXCLUDED.is_active;
");
        Execute.Sql(@"
DELETE FROM public.sport_category WHERE code = 'Ski';
INSERT INTO public.sport_category (code, name, description, display_order)
VALUES
    ('RockClimbing', 'Скалолазание', 'Тестовая категория скалолазания.', 1),
    ('Mountaineering', 'льпинизм', 'Тестовая категория альпинизма.', 2),
    ('Hiking', 'Туризм', 'Тестовая категория туризма.', 3),
    ('Orienteering', 'риентирование', 'Тестовая категория ориентирования.', 4)
ON CONFLICT (code) DO UPDATE SET
    name = EXCLUDED.name,
    description = EXCLUDED.description,
    display_order = EXCLUDED.display_order;
");
        Execute.Sql(@"
DELETE FROM public.event_status WHERE code IN ('Draft', 'RegistrationOpen', 'RegistrationClosed');
INSERT INTO public.event_status (code, name, description, display_order)
VALUES
    ('Announced', 'бъявлено', 'Тестовый статус объявленного события.', 1),
    ('InProgress', 'роходит', 'Тестовый статус текущего события.', 2),
    ('Completed', 'рошло', 'Тестовый статус завершённого события.', 3),
    ('Cancelled', 'тменено', 'Тестовый статус отменённого события.', 4),
    ('Postponed', 'тложено', 'Тестовый статус отложенного события.', 5)
ON CONFLICT (code) DO UPDATE SET
    name = EXCLUDED.name,
    description = EXCLUDED.description,
    display_order = EXCLUDED.display_order;
");
        Execute.Sql(@"
INSERT INTO public.location (id, name, address, latitude, longitude, description)
VALUES
    (1, 'Скалы расной оляны', 'расная оляна, ул. орная 1', 43.68500000, 40.26000000, 'Тестовая локация скал.'),
    (2, 'чебный полигон ', 'овочеркасск, ул. росвещения 132', 47.42000000, 40.10000000, 'Тестовая локация полигона.'),
    (3, 'ора ештау', 'ятигорск, г. ештау', 44.05000000, 43.05000000, 'Тестовая локация горы.')
ON CONFLICT (id) DO UPDATE SET
    name = EXCLUDED.name,
    address = EXCLUDED.address,
    latitude = EXCLUDED.latitude,
    longitude = EXCLUDED.longitude,
    description = EXCLUDED.description;
");
        Execute.Sql(@"
INSERT INTO public.users (id, login, email, phone, password_hash, is_email_confirmed, is_blocked, created_at)
VALUES
    (1, 'admin_test', 'admin@club.test', '+79001112233', '$2a$11$TUCQgIFCtZDJa3KngVcLJuMIwqVbdc2CBk52F2cc89BlbRpzab8Xm', true, false, now() - INTERVAL '30 days'),
    (2, 'instructor_test', 'instructor@club.test', '+79004445566', '$2a$11$rhN/YeCW9S0hdIBvZOXThejqFKtF4VqI5l0W667BlJ3aALT7uQk2q', true, false, now() - INTERVAL '30 days'),
    (3, 'member_test', 'member@club.test', '+79007778899', '$2a$11$P5n6ZfOttmMZxEolaMCT5eAqqepKDPP35takoK6MyNQyPSa6qea3y', true, false, now() - INTERVAL '30 days')
ON CONFLICT (id) DO UPDATE SET
    login = EXCLUDED.login,
    email = EXCLUDED.email,
    phone = EXCLUDED.phone,
    password_hash = EXCLUDED.password_hash,
    is_email_confirmed = EXCLUDED.is_email_confirmed,
    is_blocked = EXCLUDED.is_blocked;
");
        Execute.Sql(@"
INSERT INTO public.personal_account (user_id, first_name, last_name, gender, experience_months, emergency_contact_name, emergency_contact_phone)
VALUES
    (1, 'дмин', 'Тестовый', 'Male', 120, 'онтакт дмина', '+79000000001'),
    (2, 'ван', 'нструкторов', 'Male', 60, 'онтакт вана', '+79000000002'),
    (3, 'ария', 'частникова', 'Female', 12, 'онтакт арии', '+79000000003')
ON CONFLICT (user_id) DO UPDATE SET
    first_name = EXCLUDED.first_name,
    last_name = EXCLUDED.last_name,
    gender = EXCLUDED.gender,
    experience_months = EXCLUDED.experience_months,
    emergency_contact_name = EXCLUDED.emergency_contact_name,
    emergency_contact_phone = EXCLUDED.emergency_contact_phone;
");
        Execute.Sql(@"
INSERT INTO public.user_role (user_id, role_id, assigned_at, is_active)
SELECT u.id, r.id, now() - INTERVAL '30 days', true
FROM public.users u
CROSS JOIN public.role r
WHERE (u.login = 'admin_test' AND r.code = 'Admin')
   OR (u.login = 'instructor_test' AND r.code = 'Instructor')
   OR (u.login = 'member_test' AND r.code = 'Member')
ON CONFLICT (user_id, role_id) DO NOTHING;
");
        Execute.Sql(@"
INSERT INTO public.event (
    id, title, description, program, preparation, cancellation_policy,
    event_type_id, difficulty_level_id, location_id, event_date, end_date, registration_deadline,
    max_participants, current_participants, instructor_id, status_id,
    is_published, is_cancelled, created_at, created_by_user_id, price, cancellation_reason
)
VALUES
(
    1, 'осхождение на ештау', 'Тестовое восхождение на гору ештау.', 'Сбор в 8:00, подъём в 9:00.', 'ерёвки, каски, страховка.', 'тмена при плохой погоде.',
    (SELECT id FROM public.event_type WHERE code = 'Climb'),
    (SELECT id FROM public.difficulty_level WHERE code = 'Medium'),
    3,
    CURRENT_DATE - 60, CURRENT_DATE - 58, CURRENT_DATE - 70,
    10, 8,
    (SELECT id FROM public.users WHERE login = 'instructor_test'),
    (SELECT id FROM public.event_status WHERE code = 'Completed'),
    true, false, now() - INTERVAL '30 days', 1, 1500.00, NULL
),
(
    2, 'Тренировка по скалолазанию', 'Тестовая тренировка на учебном полигоне.', 'азминка, техника, практика.', 'добная одежда, обувь.', 'тмена за день до начала.',
    (SELECT id FROM public.event_type WHERE code = 'Training'),
    (SELECT id FROM public.difficulty_level WHERE code = 'Easy'),
    2,
    CURRENT_DATE - 30, CURRENT_DATE - 30, CURRENT_DATE - 35,
    15, 12,
    (SELECT id FROM public.users WHERE login = 'instructor_test'),
    (SELECT id FROM public.event_status WHERE code = 'Completed'),
    true, false, now() - INTERVAL '30 days', 1, 500.00, NULL
),
(
    3, 'оход в горы расной оляны', 'Тестовый поход в горы.', 'Сбор, переход, ночёвка, возвращение.', 'алатка, спальник, еда.', 'тмена при штормовом предупреждении.',
    (SELECT id FROM public.event_type WHERE code = 'Hike'),
    (SELECT id FROM public.difficulty_level WHERE code = 'Hard'),
    1,
    CURRENT_DATE + 45, CURRENT_DATE + 50, CURRENT_DATE + 30,
    20, 5,
    (SELECT id FROM public.users WHERE login = 'instructor_test'),
    (SELECT id FROM public.event_status WHERE code = 'Announced'),
    true, false, now() - INTERVAL '30 days', 1, 3500.00, NULL
),
(
    4, 'Соревнования по ориентированию', 'Тестовые соревнования по ориентированию.', 'егистрация, старт, финиш, награждение.', 'омпас, карта.', 'ез отмены.',
    (SELECT id FROM public.event_type WHERE code = 'Competition'),
    (SELECT id FROM public.difficulty_level WHERE code = 'Medium'),
    2,
    CURRENT_DATE + 90, CURRENT_DATE + 90, CURRENT_DATE + 75,
    30, 0,
    (SELECT id FROM public.users WHERE login = 'instructor_test'),
    (SELECT id FROM public.event_status WHERE code = 'Announced'),
    true, false, now() - INTERVAL '30 days', 1, 0.00, NULL
),
(
    5, 'екция по технике безопасности', 'Тестовая лекция по технике безопасности.', 'екция 2 часа, вопросы.', 'локнот.', 'еренос на неопределённый срок.',
    (SELECT id FROM public.event_type WHERE code = 'Lecture'),
    (SELECT id FROM public.difficulty_level WHERE code = 'Easy'),
    2,
    CURRENT_DATE + 15, CURRENT_DATE + 15, CURRENT_DATE + 10,
    50, 0,
    (SELECT id FROM public.users WHERE login = 'instructor_test'),
    (SELECT id FROM public.event_status WHERE code = 'Cancelled'),
    true, true, now() - INTERVAL '30 days', 1, 0.00, 'еренос на неопределённый срок'
)
ON CONFLICT (id) DO UPDATE SET
    title = EXCLUDED.title,
    description = EXCLUDED.description,
    program = EXCLUDED.program,
    preparation = EXCLUDED.preparation,
    cancellation_policy = EXCLUDED.cancellation_policy,
    event_type_id = EXCLUDED.event_type_id,
    difficulty_level_id = EXCLUDED.difficulty_level_id,
    location_id = EXCLUDED.location_id,
    event_date = EXCLUDED.event_date,
    end_date = EXCLUDED.end_date,
    registration_deadline = EXCLUDED.registration_deadline,
    max_participants = EXCLUDED.max_participants,
    current_participants = EXCLUDED.current_participants,
    instructor_id = EXCLUDED.instructor_id,
    status_id = EXCLUDED.status_id,
    is_published = EXCLUDED.is_published,
    is_cancelled = EXCLUDED.is_cancelled,
    price = EXCLUDED.price,
    cancellation_reason = EXCLUDED.cancellation_reason;
");
        Execute.Sql(@"
SELECT setval(pg_get_serial_sequence('public.location', 'id'), COALESCE((SELECT MAX(id) FROM public.location), 1), (SELECT COUNT(*) FROM public.location) > 0);
SELECT setval(pg_get_serial_sequence('public.users', 'id'), COALESCE((SELECT MAX(id) FROM public.users), 1), (SELECT COUNT(*) FROM public.users) > 0);
SELECT setval(pg_get_serial_sequence('public.event', 'id'), COALESCE((SELECT MAX(id) FROM public.event), 1), (SELECT COUNT(*) FROM public.event) > 0);
");
    }

    public override void Down()
    {
        Execute.Sql("DELETE FROM public.event WHERE id IN (1, 2, 3, 4, 5);");
        Execute.Sql("DELETE FROM public.user_role WHERE user_id IN (1, 2, 3);");
        Execute.Sql("DELETE FROM public.personal_account WHERE user_id IN (1, 2, 3);");
        Execute.Sql("DELETE FROM public.users WHERE id IN (1, 2, 3);");
        Execute.Sql("DELETE FROM public.location WHERE id IN (1, 2, 3);");
        Execute.Sql(@"
DELETE FROM public.event_status WHERE code IN ('Announced', 'Postponed');
INSERT INTO public.event_status (code, name, description, display_order)
VALUES
    ('Draft', 'лан', 'Событие подготовлено, но ещё не опубликовано.', 1),
    ('RegistrationOpen', 'егистрация открыта', 'риём заявок участников активен.', 2),
    ('RegistrationClosed', 'егистрация закрыта', 'риём заявок завершён.', 3),
    ('InProgress', 'роводится', 'Событие выполняется.', 4),
    ('Completed', 'авершено', 'Событие успешно завершено.', 5),
    ('Cancelled', 'тменено', 'Событие отменено.', 6)
ON CONFLICT (code) DO UPDATE SET
    name = EXCLUDED.name,
    description = EXCLUDED.description,
    display_order = EXCLUDED.display_order;
");
        Execute.Sql(@"
DELETE FROM public.sport_category WHERE code = 'Orienteering';
INSERT INTO public.sport_category (code, name, description, display_order)
VALUES
    ('Mountaineering', 'льпинизм', 'ысокогорные восхождения и альпинистские сборы.', 1),
    ('RockClimbing', 'Скалолазание', 'азание по естественному и искусственному рельефу.', 2),
    ('Hiking', 'еший туризм', 'оходы и пешеходные маршруты.', 3),
    ('Ski', 'орнолыжный', 'орнолыжные тренировки и выезды.', 4)
ON CONFLICT (code) DO UPDATE SET
    name = EXCLUDED.name,
    description = EXCLUDED.description,
    display_order = EXCLUDED.display_order;
");
        Execute.Sql("DELETE FROM public.role WHERE code IN ('Guest', 'Copywriter', 'Coach');");
        Execute.Sql(@"
SELECT setval(pg_get_serial_sequence('public.location', 'id'), COALESCE((SELECT MAX(id) FROM public.location), 1), (SELECT COUNT(*) FROM public.location) > 0);
SELECT setval(pg_get_serial_sequence('public.users', 'id'), COALESCE((SELECT MAX(id) FROM public.users), 1), (SELECT COUNT(*) FROM public.users) > 0);
SELECT setval(pg_get_serial_sequence('public.event', 'id'), COALESCE((SELECT MAX(id) FROM public.event), 1), (SELECT COUNT(*) FROM public.event) > 0);
");
    }
}