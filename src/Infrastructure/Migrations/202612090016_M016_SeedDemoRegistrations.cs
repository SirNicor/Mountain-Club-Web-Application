using FluentMigrator;

namespace Infrastructure.Migrations;

[Migration(202612090016)]
public class M016_SeedDemoRegistrations : Migration
{
    public override void Up()
    {
        Execute.Sql(@"
INSERT INTO public.users (id, login, email, phone, password_hash, is_email_confirmed, is_blocked, created_at)
VALUES
    (4,  'demo_user_04', 'demo04@club.test', '+79001000004', '$2a$11$TUCQgIFCtZDJa3KngVcLJuMIwqVbdc2CBk52F2cc89BlbRpzab8Xm', true, false, now() - INTERVAL '25 days'),
    (5,  'demo_user_05', 'demo05@club.test', '+79001000005', '$2a$11$TUCQgIFCtZDJa3KngVcLJuMIwqVbdc2CBk52F2cc89BlbRpzab8Xm', true, false, now() - INTERVAL '24 days'),
    (6,  'demo_user_06', 'demo06@club.test', '+79001000006', '$2a$11$TUCQgIFCtZDJa3KngVcLJuMIwqVbdc2CBk52F2cc89BlbRpzab8Xm', true, false, now() - INTERVAL '23 days'),
    (7,  'demo_user_07', 'demo07@club.test', '+79001000007', '$2a$11$TUCQgIFCtZDJa3KngVcLJuMIwqVbdc2CBk52F2cc89BlbRpzab8Xm', true, false, now() - INTERVAL '22 days'),
    (8,  'demo_user_08', 'demo08@club.test', '+79001000008', '$2a$11$TUCQgIFCtZDJa3KngVcLJuMIwqVbdc2CBk52F2cc89BlbRpzab8Xm', true, false, now() - INTERVAL '21 days'),
    (9,  'demo_user_09', 'demo09@club.test', '+79001000009', '$2a$11$TUCQgIFCtZDJa3KngVcLJuMIwqVbdc2CBk52F2cc89BlbRpzab8Xm', true, false, now() - INTERVAL '20 days'),
    (10, 'demo_user_10', 'demo10@club.test', '+79001000010', '$2a$11$TUCQgIFCtZDJa3KngVcLJuMIwqVbdc2CBk52F2cc89BlbRpzab8Xm', true, false, now() - INTERVAL '19 days'),
    (11, 'demo_user_11', 'demo11@club.test', '+79001000011', '$2a$11$TUCQgIFCtZDJa3KngVcLJuMIwqVbdc2CBk52F2cc89BlbRpzab8Xm', true, false, now() - INTERVAL '18 days'),
    (12, 'demo_user_12', 'demo12@club.test', '+79001000012', '$2a$11$TUCQgIFCtZDJa3KngVcLJuMIwqVbdc2CBk52F2cc89BlbRpzab8Xm', true, false, now() - INTERVAL '17 days'),
    (13, 'demo_user_13', 'demo13@club.test', '+79001000013', '$2a$11$TUCQgIFCtZDJa3KngVcLJuMIwqVbdc2CBk52F2cc89BlbRpzab8Xm', true, false, now() - INTERVAL '16 days')
ON CONFLICT (id) DO UPDATE SET
    login = EXCLUDED.login, email = EXCLUDED.email, phone = EXCLUDED.phone,
    password_hash = EXCLUDED.password_hash, is_email_confirmed = EXCLUDED.is_email_confirmed,
    is_blocked = EXCLUDED.is_blocked;
");

        Execute.Sql(@"
INSERT INTO public.personal_account (user_id, first_name, last_name, gender, date_of_birth, experience_months, emergency_contact_name, emergency_contact_phone)
VALUES
    (4,  'Пётр',    'Петров',     'Male',   '2004-03-15', 6,  'Контакт Петра',    '+79002000004'),
    (5,  'Сергей',  'Сергеев',    'Male',   '2003-07-22', 12, 'Контакт Сергея',   '+79002000005'),
    (6,  'Анна',    'Аннанова',   'Female', '2005-01-10', 3,  'Контакт Анны',     '+79002000006'),
    (7,  'Дарья',   'Дарьина',    'Female', '2004-11-05', 8,  'Контакт Дарьи',    '+79002000007'),
    (8,  'Никита',  'Никитин',    'Male',   '2003-05-18', 18, 'Контакт Никиты',   '+79002000008'),
    (9,  'Ольга',   'Ольгина',    'Female', '2004-09-30', 10, 'Контакт Ольги',    '+79002000009'),
    (10, 'Михаил',  'Михайлов',   'Male',   '2003-12-01', 24, 'Контакт Михаила',  '+79002000010'),
    (11, 'Екатерина','Екатеринова','Female','2005-04-20', 2,  'Контакт Екатерины','+79002000011'),
    (12, 'Алексей', 'Алексеев',   'Male',   '2004-08-14', 5,  'Контакт Алексея',  '+79002000012'),
    (13, 'Виктория','Викторова',  'Female', '2005-02-28', 4,  'Контакт Виктории', '+79002000013')
ON CONFLICT (user_id) DO UPDATE SET
    first_name = EXCLUDED.first_name, last_name = EXCLUDED.last_name, gender = EXCLUDED.gender,
    date_of_birth = EXCLUDED.date_of_birth, experience_months = EXCLUDED.experience_months,
    emergency_contact_name = EXCLUDED.emergency_contact_name,
    emergency_contact_phone = EXCLUDED.emergency_contact_phone;
");

        Execute.Sql(@"
INSERT INTO public.user_role (user_id, role_id, assigned_at, assigned_by_user_id, is_active)
SELECT u.id, r.id, now() - INTERVAL '15 days', 1, true
FROM public.users u
CROSS JOIN public.role r
WHERE u.id BETWEEN 4 AND 13 AND r.code = 'Member'
ON CONFLICT (user_id, role_id) DO NOTHING;
");

        Execute.Sql(@"
INSERT INTO public.event_registration (user_id, event_id, status_id, payment_amount, payment_status, emergency_contact_name, emergency_contact_phone, confirmed_at, confirmed_by_user_id)
VALUES
    (4, 1, 2, 1500.00, 'Paid', 'Контакт Петра',   '+79002000004', now() - INTERVAL '20 days', 2),
    (5, 1, 2, 1500.00, 'Paid', 'Контакт Сергея',  '+79002000005', now() - INTERVAL '20 days', 2),
    (6, 1, 2, 1500.00, 'Paid', 'Контакт Анны',    '+79002000006', now() - INTERVAL '20 days', 2),
    (7, 1, 2, 1500.00, 'Paid', 'Контакт Дарьи',   '+79002000007', now() - INTERVAL '20 days', 2)
ON CONFLICT (user_id, event_id) DO NOTHING;

INSERT INTO public.event_registration (user_id, event_id, status_id, payment_amount, payment_status, emergency_contact_name, emergency_contact_phone, confirmed_at, confirmed_by_user_id)
VALUES
    (8,  2, 2, 500.00, 'Paid', 'Контакт Никиты',  '+79002000008', now() - INTERVAL '25 days', 2),
    (9,  2, 2, 500.00, 'Paid', 'Контакт Ольги',   '+79002000009', now() - INTERVAL '25 days', 2),
    (10, 2, 2, 500.00, 'Paid', 'Контакт Михаила', '+79002000010', now() - INTERVAL '25 days', 2)
ON CONFLICT (user_id, event_id) DO NOTHING;

INSERT INTO public.event_registration (user_id, event_id, status_id, payment_amount, payment_status, emergency_contact_name, emergency_contact_phone)
VALUES
    (11, 3, 1, 3500.00, 'Pending', 'Контакт Екатерины', '+79002000011'),
    (12, 3, 1, 3500.00, 'Pending', 'Контакт Алексея',   '+79002000012')
ON CONFLICT (user_id, event_id) DO NOTHING;
");

        Execute.Sql(@"
UPDATE public.event
SET current_participants = COALESCE(sub.cnt, 0)
FROM (
    SELECT event_id, COUNT(*) AS cnt
    FROM public.event_registration
    WHERE status_id = (SELECT id FROM public.registration_status WHERE code = 'Confirmed')
    GROUP BY event_id
) sub
WHERE event.id = sub.event_id
  AND event.id IN (1, 2, 3);

UPDATE public.event
SET current_participants = 0
WHERE id IN (3, 4, 5)
  AND NOT EXISTS (
      SELECT 1 FROM public.event_registration er
      WHERE er.event_id = event.id
        AND er.status_id = (SELECT id FROM public.registration_status WHERE code = 'Confirmed')
  );
");

        Execute.Sql(@"
SELECT setval(pg_get_serial_sequence('public.users', 'id'),
              COALESCE((SELECT MAX(id) FROM public.users), 1),
              (SELECT COUNT(*) FROM public.users) > 0);
");
    }

    public override void Down()
    {
        Execute.Sql("DELETE FROM public.event_registration WHERE user_id BETWEEN 4 AND 13;");
        Execute.Sql("DELETE FROM public.user_role         WHERE user_id BETWEEN 4 AND 13;");
        Execute.Sql("DELETE FROM public.personal_account  WHERE user_id BETWEEN 4 AND 13;");
        Execute.Sql("DELETE FROM public.users             WHERE id     BETWEEN 4 AND 13;");

        Execute.Sql(@"
UPDATE public.event SET current_participants = 8 WHERE id = 1;
UPDATE public.event SET current_participants = 12 WHERE id = 2;
UPDATE public.event SET current_participants = 5 WHERE id = 3;
UPDATE public.event SET current_participants = 0 WHERE id = 4;
UPDATE public.event SET current_participants = 0 WHERE id = 5;
");

        Execute.Sql(@"
SELECT setval(pg_get_serial_sequence('public.users', 'id'),
              COALESCE((SELECT MAX(id) FROM public.users), 1),
              (SELECT COUNT(*) FROM public.users) > 0);
");
    }
}
