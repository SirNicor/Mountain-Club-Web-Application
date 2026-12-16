using FluentMigrator;

namespace Infrastructure.Migrations;

[Migration(202612160024)]
public class M024_SeedAlbumPermissions : Migration
{
    public override void Up()
    {
        Execute.Sql(@"
INSERT INTO public.role_permission (role_id, access_page_id, access_activity_id, is_active)
SELECT r.id, p.id, a.id, true
FROM public.role r
CROSS JOIN public.access_page p
CROSS JOIN public.access_activity a
WHERE r.code IN ('Guest', 'Member', 'Instructor', 'Coach')
  AND p.page_key = 'albums'
  AND a.activity_key = 'list'
ON CONFLICT (role_id, access_page_id, access_activity_id) DO UPDATE SET is_active = true;
");

        Execute.Sql(@"
INSERT INTO public.role_permission (role_id, access_page_id, access_activity_id, is_active)
SELECT r.id, p.id, a.id, true
FROM public.role r
CROSS JOIN public.access_page p
CROSS JOIN public.access_activity a
WHERE r.code IN ('Guest', 'Member', 'Instructor', 'Coach')
  AND p.page_key = 'album_detail'
  AND a.activity_key = 'view'
ON CONFLICT (role_id, access_page_id, access_activity_id) DO UPDATE SET is_active = true;
");

        Execute.Sql(@"
INSERT INTO public.role_permission (role_id, access_page_id, access_activity_id, is_active)
SELECT r.id, p.id, a.id, true
FROM public.role r
CROSS JOIN public.access_page p
CROSS JOIN public.access_activity a
WHERE r.code IN ('Instructor', 'Coach')
  AND p.page_key = 'admin_albums'
  AND a.activity_key IN ('create', 'update', 'upload', 'list', 'view', 'publish')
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
       (r.code IN ('Guest', 'Member', 'Instructor', 'Coach') AND p.page_key = 'albums' AND a.activity_key = 'list')
    OR (r.code IN ('Guest', 'Member', 'Instructor', 'Coach') AND p.page_key = 'album_detail' AND a.activity_key = 'view')
    OR (r.code IN ('Instructor', 'Coach') AND p.page_key = 'admin_albums' AND a.activity_key IN ('create', 'update', 'upload', 'list', 'view', 'publish'))
  );
");
    }
}