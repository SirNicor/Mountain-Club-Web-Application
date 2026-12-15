using FluentMigrator;

namespace Infrastructure.Migrations;

[Migration(202612090021)]
public class M021_SeedStageDPermissions : Migration
{
    public override void Up()
    {
        Execute.Sql(@"
INSERT INTO public.role_permission (role_id, access_page_id, access_activity_id, is_active)
SELECT r.id, p.id, a.id, true
FROM public.role r
CROSS JOIN public.access_page p
CROSS JOIN public.access_activity a
WHERE r.code = 'Instructor'
  AND p.page_key = 'registration'
  AND a.activity_key IN ('list', 'mark_attendance')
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
  AND a.activity_key = 'update'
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
USING public.role r, public.access_page p, public.access_activity a
WHERE rp.role_id = r.id AND rp.access_page_id = p.id AND rp.access_activity_id = a.id
  AND (
       (r.code = 'Instructor' AND p.page_key = 'registration' AND a.activity_key IN ('list', 'mark_attendance'))
    OR (r.code IN ('Member', 'Instructor', 'Coach', 'Copywriter') AND p.page_key = 'notifications' AND a.activity_key = 'update')
  );
");
    }
}