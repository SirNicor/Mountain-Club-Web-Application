using FluentMigrator;

namespace Infrastructure.Migrations;

[Migration(202612090017)]
public class M017_CloseConfirmedGaps : Migration
{
    public override void Up()
    {
        Execute.Sql(@"
ALTER TABLE public.users
    ADD COLUMN IF NOT EXISTS consent_to_pd_processing boolean NOT NULL DEFAULT false,
    ADD COLUMN IF NOT EXISTS consent_given_at timestamptz NULL;
");

        Execute.Sql(@"
UPDATE public.users
SET consent_to_pd_processing = true,
    consent_given_at = COALESCE(consent_given_at, created_at)
WHERE consent_to_pd_processing = false;
");
    }

    public override void Down()
    {
        Execute.Sql(@"
ALTER TABLE public.users
    DROP COLUMN IF EXISTS consent_given_at,
    DROP COLUMN IF EXISTS consent_to_pd_processing;
");
    }
}