using FluentMigrator;

namespace Infrastructure.Migrations;

[Migration(202612090012)]
public class M012_FixCyrillicSeeds : Migration
{
    public override void Up()
    {
        Execute.Sql(@"
UPDATE public.event_status AS es
SET name = v.name, description = v.description
FROM (VALUES
    ('Announced',  'Объявлено',  'Событие опубликовано, регистрация открыта.'),
    ('InProgress', 'Проходит',   'Событие в настоящий момент проводится.'),
    ('Completed',  'Прошло',     'Событие успешно завершено.'),
    ('Cancelled',  'Отменено',   'Событие отменено организаторами.'),
    ('Postponed',  'Отложено',   'Событие перенесено на другую дату.')
) AS v(code, name, description)
WHERE es.code = v.code;

UPDATE public.registration_status AS rs
SET name = v.name, description = v.description
FROM (VALUES
    ('Pending',   'Ожидает',       'Заявка ожидает подтверждения инструктором.'),
    ('Confirmed', 'Подтверждена',  'Заявка подтверждена, участник допущен.'),
    ('Cancelled', 'Отменена',      'Заявка отменена участником или инструктором.'),
    ('Rejected',  'Отклонена',     'Заявка отклонена: не соответствует требованиям.')
) AS v(code, name, description)
WHERE rs.code = v.code;

UPDATE public.difficulty_level AS dl
SET name = v.name, description = v.description
FROM (VALUES
    ('Easy',   'Лёгкий',      'Начальный уровень, опыт не требуется.'),
    ('Medium', 'Средний',     'Требуется базовая физическая подготовка.'),
    ('Hard',   'Сложный',     'Требуется устойчивый опыт горных походов.'),
    ('Expert', 'Экспертный',  'Максимальный уровень сложности, от 24 месяцев опыта.')
) AS v(code, name, description)
WHERE dl.code = v.code;

UPDATE public.event_type AS et
SET name = v.name, description = v.description
FROM (VALUES
    ('Hike',        'Поход',        'Многодневный или однодневный пеший маршрут.'),
    ('Climb',       'Восхождение',  'Подъём на вершину или скальный маршрут.'),
    ('Training',    'Тренировка',   'Учебное занятие клуба на полигоне или в зале.'),
    ('Competition', 'Соревнование', 'Спортивное соревнование по профилю клуба.'),
    ('Lecture',     'Лекция',       'Теоретическое занятие: безопасность, техника, теория.')
) AS v(code, name, description)
WHERE et.code = v.code;

UPDATE public.sport_category AS sc
SET name = v.name, description = v.description
FROM (VALUES
    ('Mountaineering', 'Альпинизм',      'Высокогорные восхождения и альпинистские сборы.'),
    ('RockClimbing',   'Скалолазание',   'Лазание по естественному и искусственному рельефу.'),
    ('Hiking',         'Пеший туризм',   'Походы и пешеходные маршруты разной категории.'),
    ('Orienteering',   'Ориентирование', 'Спортивное ориентирование на местности.')
) AS v(code, name, description)
WHERE sc.code = v.code;

UPDATE public.role AS r
SET name = v.name, description = v.description
FROM (VALUES
    ('Admin',      'Администратор',   'Полный доступ к системе, управление пользователями и ролями.'),
    ('Instructor', 'Инструктор',      'Управление событиями: создание, подтверждение заявок, отметка присутствия.'),
    ('Member',     'Участник клуба',  'Базовый доступ: просмотр событий, подача заявок, личный кабинет.'),
    ('Guest',      'Гость',           'Просмотр публичного контента: главная, прошедшие события, публичные статьи и альбомы.'),
    ('Copywriter', 'Копирайтер',      'Создание и редактирование статей и новостей клуба.'),
    ('Coach',      'Тренер',          'Наставник: работа со статьями методического характера, обучение.')
) AS v(code, name, description)
WHERE r.code = v.code;
");

        Execute.Sql(@"
UPDATE public.location
SET name = 'Скалы Красной Поляны',
    address = 'Красная Поляна, ул. Горная, 1',
    description = 'Скалолазный район Красной Поляны: естественный рельеф, оборудованные трассы.'
WHERE id = 1;

UPDATE public.location
SET name = 'Учебный полигон',
    address = 'Новочеркасск, ул. Просвещения, 132',
    description = 'Учебный полигон ЮРГПУ (НПИ): тренировки, зачёты, соревнования.'
WHERE id = 2;

UPDATE public.location
SET name = 'Гора Бештау',
    address = 'Пятигорск, г. Бештау',
    description = 'Гора Бештау (1400 м) — высшая точка Пятигорья, классический учебный маршрут.'
WHERE id = 3;
");

        Execute.Sql(@"
UPDATE public.personal_account
SET first_name = 'Админ',
    emergency_contact_name = 'Контакт Админа'
WHERE user_id = 1;

UPDATE public.personal_account
SET first_name = 'Иван',
    last_name = 'Инструкторов',
    emergency_contact_name = 'Контакт Ивана'
WHERE user_id = 2;

UPDATE public.personal_account
SET first_name = 'Мария',
    last_name = 'Участникова',
    emergency_contact_name = 'Контакт Марии'
WHERE user_id = 3;
");

        Execute.Sql(@"
UPDATE public.event
SET title = 'Восхождение на Бештау',
    description = 'Учебно-тренировочное восхождение на гору Бештау по классическому маршруту.',
    program = 'Сбор в 8:00, подъём в 9:00, спуск до 17:00.',
    preparation = 'Верёвки, каски, страховочные системы, ботинки с хорошим сцеплением.',
    cancellation_policy = 'Отмена при плохой погоде за сутки до старта.'
WHERE id = 1;

UPDATE public.event
SET program = 'Разминка, техника передвижения, практика на рельефе.',
    preparation = 'Удобная одежда, сменная обувь, вода.',
    cancellation_policy = 'Отмена за день до начала при недостаточном числе участников.'
WHERE id = 2;

UPDATE public.event
SET title = 'Поход в горы Красной Поляны',
    description = 'Многодневный поход по маршрутам Красной Поляны с ночёвкой в палатках.',
    program = 'Сбор, переход, ночёвка, радиальные выходы, возвращение.',
    preparation = 'Палатка, спальник, коврик, еда на 3 дня, личные вещи.',
    cancellation_policy = 'Отмена при штормовом предупреждении МЧС.'
WHERE id = 3;

UPDATE public.event
SET program = 'Регистрация, старт, финиш, награждение призёров.',
    preparation = 'Компас, карта, удобная спортивная форма.',
    cancellation_policy = 'Без отмены: соревнование проводится при любой погоде.'
WHERE id = 4;

UPDATE public.event
SET title = 'Лекция по технике безопасности',
    program = 'Лекция 2 часа, вопросы-ответы, разбор случаев.',
    preparation = 'Блокнот, ручка.',
    cancellation_policy = 'Перенос на неопределённый срок при болезни лектора.',
    cancellation_reason = 'Перенос на неопределённый срок по болезни лектора.'
WHERE id = 5;
");
    }

    public override void Down()
    {
        Execute.Sql("SELECT 1;");
    }
}
