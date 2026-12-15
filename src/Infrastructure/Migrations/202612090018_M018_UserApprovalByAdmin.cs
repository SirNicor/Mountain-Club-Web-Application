using FluentMigrator;

namespace Infrastructure.Migrations;

[Migration(202612090018)]
public class M018_UserApprovalByAdmin : Migration
{
    public override void Up()
    {
        Execute.Sql(@"
DO $$
BEGIN
    IF EXISTS (
        SELECT 1
        FROM public.users
        WHERE phone IS NOT NULL AND phone <> ''
        GROUP BY phone
        HAVING COUNT(*) > 1
    ) THEN
        RAISE EXCEPTION 'M018 aborted: duplicate non-empty phone values detected in public.users.';
    END IF;
END $$;
");

        Execute.Sql(@"
ALTER TABLE public.users
    ADD COLUMN IF NOT EXISTS is_approved boolean NOT NULL DEFAULT false,
    ADD COLUMN IF NOT EXISTS approved_at timestamptz NULL,
    ADD COLUMN IF NOT EXISTS approved_by_user_id integer NULL;

ALTER TABLE public.users
    DROP CONSTRAINT IF EXISTS fk_users_approved_by_user_id;

ALTER TABLE public.users
    ADD CONSTRAINT fk_users_approved_by_user_id
    FOREIGN KEY (approved_by_user_id) REFERENCES public.users(id) ON DELETE SET NULL;

CREATE INDEX IF NOT EXISTS ix_users_approved_by_user_id
    ON public.users (approved_by_user_id);
");

        Execute.Sql(@"
UPDATE public.users
SET is_approved = true,
    approved_at = COALESCE(approved_at, now()),
    approved_by_user_id = COALESCE(approved_by_user_id, (SELECT id FROM public.users WHERE login = 'admin_test'))
WHERE is_approved = false;
");
    }

    public override void Down()
    {
        Execute.Sql(@"
DROP INDEX IF EXISTS public.ix_users_approved_by_user_id;

ALTER TABLE public.users
    DROP CONSTRAINT IF EXISTS fk_users_approved_by_user_id;

ALTER TABLE public.users
    DROP COLUMN IF EXISTS approved_by_user_id,
    DROP COLUMN IF EXISTS approved_at,
    DROP COLUMN IF EXISTS is_approved;
");
    }
}