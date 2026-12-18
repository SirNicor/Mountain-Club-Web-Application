using FluentMigrator;

namespace Infrastructure.Migrations;

[Migration(202612180030)]
public class M030_SeedCoverUploadPermissions : Migration
{
    public override void Up()
    {
        Execute.Sql(@"
INSERT INTO public.role_permission (role_id, access_page_id, access_activity_id, is_active)
SELECT r.id, p.id, a.id, true
FROM public.role r
CROSS JOIN public.access_page p
CROSS JOIN public.access_activity a
WHERE a.activity_key = 'upload'
  AND (
       (r.code IN ('Coach', 'Copywriter') AND p.page_key IN ('article_edit', 'article_create'))
    OR (r.code = 'Instructor' AND p.page_key IN ('event_edit', 'event_create'))
  )
ON CONFLICT (role_id, access_page_id, access_activity_id) DO UPDATE SET is_active = true;
");
    }

    public override void Down()
    {
        Execute.Sql(@"
DELETE FROM public.role_permission rp
USING public.role r, public.access_page p, public.access_activity a
WHERE rp.role_id = r.id AND rp.access_page_id = p.id AND rp.access_activity_id = a.id
  AND a.activity_key = 'upload'
  AND (
       (r.code IN ('Coach', 'Copywriter') AND p.page_key IN ('article_edit', 'article_create'))
    OR (r.code = 'Instructor' AND p.page_key IN ('event_edit', 'event_create'))
  );
");
    }
}