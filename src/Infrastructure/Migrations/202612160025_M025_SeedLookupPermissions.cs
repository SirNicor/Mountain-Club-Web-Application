using FluentMigrator;

namespace Infrastructure.Migrations;

[Migration(202612160025)]
public class M025_SeedLookupPermissions : Migration
{
    public override void Up()
    {
        Execute.Sql(@"
INSERT INTO public.access_page (page_key, name_page, description, route_path) VALUES
    ('admin_lookups', 'Управление справочниками', 'CRUD справочников, статических страниц и контактов клуба.', '/admin/lookups')
ON CONFLICT (page_key) DO UPDATE SET
    name_page = EXCLUDED.name_page,
    description = EXCLUDED.description,
    route_path = EXCLUDED.route_path;
");

        Execute.Sql(@"
INSERT INTO public.role_permission (role_id, access_page_id, access_activity_id, is_active)
SELECT r.id, p.id, a.id, true
FROM public.role r
CROSS JOIN public.access_page p
CROSS JOIN public.access_activity a
WHERE r.code = 'Admin'
  AND p.page_key = 'admin_lookups'
ON CONFLICT (role_id, access_page_id, access_activity_id) DO UPDATE SET is_active = true;
");
    }

    public override void Down()
    {
        Execute.Sql(@"
DELETE FROM public.role_permission rp
USING public.access_page p
WHERE rp.access_page_id = p.id
  AND p.page_key = 'admin_lookups';

DELETE FROM public.access_page WHERE page_key = 'admin_lookups';
");
    }
}