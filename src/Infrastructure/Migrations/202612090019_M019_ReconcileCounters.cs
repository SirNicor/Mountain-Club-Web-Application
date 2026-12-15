using FluentMigrator;

namespace Infrastructure.Migrations;

[Migration(202612090019)]
public class M019_ReconcileCounters : Migration
{
    public override void Up()
    {
        Execute.Sql(@"
UPDATE public.event AS e
SET current_participants = sub.cnt
FROM (
    SELECT er.event_id, COUNT(*) AS cnt
    FROM public.event_registration er
    JOIN public.registration_status rs ON rs.id = er.status_id
    WHERE rs.code IN ('Pending', 'Confirmed', 'Attended', 'NoShow')
    GROUP BY er.event_id
) sub
WHERE e.id = sub.event_id
  AND sub.cnt <= e.max_participants
  AND e.current_participants <> sub.cnt;
");

        Execute.Sql(@"
UPDATE public.event AS e
SET current_participants = 0
WHERE e.current_participants <> 0
  AND NOT EXISTS (
      SELECT 1
      FROM public.event_registration er
      JOIN public.registration_status rs ON rs.id = er.status_id
      WHERE er.event_id = e.id
        AND rs.code IN ('Pending', 'Confirmed', 'Attended', 'NoShow')
  );
");

        Execute.Sql(@"
UPDATE public.photo_album AS pa
SET photos_count = COALESCE(sub.cnt, 0)
FROM (
    SELECT p.album_id, COUNT(*) AS cnt
    FROM public.photo p
    GROUP BY p.album_id
) sub
WHERE pa.id = sub.album_id
  AND pa.photos_count <> sub.cnt;
");

        Execute.Sql(@"
UPDATE public.photo_album AS pa
SET photos_count = 0
WHERE pa.photos_count <> 0
  AND NOT EXISTS (SELECT 1 FROM public.photo p WHERE p.album_id = pa.id);
");
    }

    public override void Down()
    {
        Execute.Sql("SELECT 1;");
    }
}