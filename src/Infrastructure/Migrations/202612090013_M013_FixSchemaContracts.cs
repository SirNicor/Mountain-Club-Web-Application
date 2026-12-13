using FluentMigrator;

namespace Infrastructure.Migrations;

[Migration(202612090013)]
public class M013_FixSchemaContracts : Migration
{
    public override void Up()
    {
        Execute.Sql(@"
ALTER TABLE public.equipment
    ADD COLUMN IF NOT EXISTS created_at timestamptz NOT NULL DEFAULT now();
CREATE INDEX IF NOT EXISTS ix_equipment_created_at
    ON public.equipment (created_at);
");

        Execute.Sql(@"
ALTER TABLE public.event_registration
    ADD COLUMN IF NOT EXISTS attended_at timestamptz NULL,
    ADD COLUMN IF NOT EXISTS marked_by_user_id integer NULL;

ALTER TABLE public.event_registration
    ADD CONSTRAINT fk_event_registration_marked_by_user_id
    FOREIGN KEY (marked_by_user_id) REFERENCES public.users(id) ON DELETE SET NULL;

CREATE INDEX IF NOT EXISTS ix_event_registration_marked_by_user_id
    ON public.event_registration (marked_by_user_id);
");

        Execute.Sql(@"
CREATE UNIQUE INDEX IF NOT EXISTS uq_users_phone
    ON public.users (phone)
    WHERE phone IS NOT NULL AND phone <> '';
");
    }

    public override void Down()
    {
        Execute.Sql("DROP INDEX IF EXISTS public.uq_users_phone;");
        Execute.Sql("DROP INDEX IF EXISTS public.ix_event_registration_marked_by_user_id;");
        Execute.Sql(@"
ALTER TABLE public.event_registration
    DROP CONSTRAINT IF EXISTS fk_event_registration_marked_by_user_id,
    DROP COLUMN IF EXISTS marked_by_user_id,
    DROP COLUMN IF EXISTS attended_at;
");
        Execute.Sql("DROP INDEX IF EXISTS public.ix_equipment_created_at;");
        Execute.Sql("ALTER TABLE public.equipment DROP COLUMN IF EXISTS created_at;");
    }
}
