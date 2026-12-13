using FluentMigrator;

namespace Infrastructure.Migrations;

[Migration(202612090015)]
public class M015_SeedStaticContent : Migration
{
    public override void Up()
    {
        Execute.Sql(@"
INSERT INTO public.page_content (page_key, title, content, meta_description, is_published) VALUES
    ('home',
     'Главная',
     '<h1>Студенческий горный клуб</h1><p>Походы, восхождения, тренировки, соревнования и лекции. Присоединяйтесь к нашим мероприятиям и открывайте горы вместе с нами.</p>',
     'Студенческий горный клуб: события, походы, восхождения, тренировки.',
     true),
    ('about',
     'О клубе',
     '<h1>О клубе</h1><p>Наш клуб объединяет студентов и выпускников, увлечённых горами. Мы организуем походы разной сложности, учебно-тренировочные сборы, соревнования по скалолазанию и ориентированию.</p><p>Клуб работает при поддержке ЮРГПУ (НПИ). Инструкторы имеют профильные разряды и удостоверения.</p>',
     'О студенческом горном клубе: история, направления, инструкторы.',
     true),
    ('contacts',
     'Контакты',
     '<h1>Контакты</h1><p>Все контактные данные клуба перечислены ниже. По вопросам мероприятий обращайтесь к инструкторам, по общим вопросам — к администрации.</p>',
     'Контактная информация горного клуба.',
     true),
    ('safety',
     'Техника безопасности',
     '<h1>Техника безопасности</h1><p>Перед участием в любом мероприятии клуба участник обязан пройти инструктаж и расписаться в журнале. Нарушение правил ТБ — основание для отчисления из мероприятия.</p>',
     'Правила техники безопасности на мероприятиях клуба.',
     true)
ON CONFLICT (page_key) DO UPDATE SET
    title = EXCLUDED.title,
    content = EXCLUDED.content,
    meta_description = EXCLUDED.meta_description,
    is_published = EXCLUDED.is_published;
");

        Execute.Sql(@"
INSERT INTO public.club_contact (type, value, description, icon_url, is_public, display_order, is_active) VALUES
    ('phone',    '+7 (861) 000-00-00',     'Телефон клуба (пн-пт 10:00-18:00)',  '/icons/phone.svg',    true,  1, true),
    ('email',    'club@mountain.edu.ru',   'Общая почта клуба',                  '/icons/email.svg',    true,  2, true),
    ('telegram', 'https://t.me/mtn_club',  'Telegram-канал с анонсами',          '/icons/telegram.svg', true,  3, true),
    ('vk',       'https://vk.com/mtn_club','Группа ВКонтакте',                   '/icons/vk.svg',       true,  4, true),
    ('address',  'Новочеркасск, ул. Просвещения, 132, ауд. 204', 'Адрес клуба', '/icons/pin.svg',      true,  5, true)
ON CONFLICT DO NOTHING;
");
    }

    public override void Down()
    {
        Execute.Sql("DELETE FROM public.club_contact;");
        Execute.Sql("DELETE FROM public.page_content;");
    }
}
