using FluentMigrator;

namespace MountainClub.Infrastructure.Migrations;

[Migration(202612090008)]
public class M008_Tagging : Migration
{
    public override void Up()
    {
        Execute.Sql(@"
CREATE TABLE public.article_tag (
    article_id integer NOT NULL,
    tag_id integer NOT NULL,
    CONSTRAINT pk_article_tag PRIMARY KEY (article_id, tag_id),
    CONSTRAINT fk_article_tag_article_id FOREIGN KEY (article_id) REFERENCES public.article(id) ON DELETE CASCADE,
    CONSTRAINT fk_article_tag_tag_id FOREIGN KEY (tag_id) REFERENCES public.tag(id) ON DELETE CASCADE
);
CREATE INDEX ix_article_tag_tag_id ON public.article_tag (tag_id);
CREATE TABLE public.event_tag (
    event_id integer NOT NULL,
    tag_id integer NOT NULL,
    CONSTRAINT pk_event_tag PRIMARY KEY (event_id, tag_id),
    CONSTRAINT fk_event_tag_event_id FOREIGN KEY (event_id) REFERENCES public.event(id) ON DELETE CASCADE,
    CONSTRAINT fk_event_tag_tag_id FOREIGN KEY (tag_id) REFERENCES public.tag(id) ON DELETE CASCADE
);
CREATE INDEX ix_event_tag_tag_id ON public.event_tag (tag_id);
");
    }

    public override void Down()
    {
        Execute.Sql(@"
DROP TABLE IF EXISTS public.event_tag CASCADE;
DROP TABLE IF EXISTS public.article_tag CASCADE;
");
    }
}