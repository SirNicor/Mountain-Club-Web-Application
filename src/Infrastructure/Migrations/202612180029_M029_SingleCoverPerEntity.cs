using FluentMigrator;

namespace Infrastructure.Migrations;

[Migration(202612180029)]
public class M029_SingleCoverPerEntity : Migration
{
    public override void Up()
    {
        Execute.Sql(@"
DELETE FROM public.article_image a USING public.article_image b
WHERE a.article_id = b.article_id AND a.id > b.id;
DELETE FROM public.event_image a USING public.event_image b
WHERE a.event_id = b.event_id AND a.id > b.id;
UPDATE public.article_image SET is_cover = true;
UPDATE public.event_image SET is_cover = true;
DROP INDEX IF EXISTS public.uq_article_image_one_cover_per_article;
DROP INDEX IF EXISTS public.uq_event_image_one_cover_per_event;
CREATE UNIQUE INDEX uq_article_image_one_per_article ON public.article_image (article_id);
CREATE UNIQUE INDEX uq_event_image_one_per_event ON public.event_image (event_id);
");
    }

    public override void Down()
    {
        Execute.Sql(@"
DROP INDEX IF EXISTS public.uq_article_image_one_per_article;
DROP INDEX IF EXISTS public.uq_event_image_one_per_event;
CREATE UNIQUE INDEX uq_article_image_one_cover_per_article ON public.article_image (article_id) WHERE is_cover;
CREATE UNIQUE INDEX uq_event_image_one_cover_per_event ON public.event_image (event_id) WHERE is_cover;
");
    }
}