using FluentMigrator;

namespace Infrastructure.Migrations;

[Migration(202612090022)]
public class M022_CreateTags : Migration
{
    public override void Up()
    {
        Execute.Sql(@"
INSERT INTO public.tag (name, slug, description)
VALUES
    ('Скалолазание', 'rock-climbing', 'Скалолазание на естественном и искусственном рельефе'),
    ('Альпинизм',    'alpinism',      'Восхождения на горные вершины'),
    ('Ледолазание',  'ice-climbing',  'Лазание по льду и миксту'),
    ('Треккинг',     'trekking',      'Пешеходные маршруты по пересечённой местности'),
    ('Скитур',       'skitour',       'Ски-тур и скитуринг'),
    ('Фрирайд',      'freeride',      'Фрирайд вне подготовленных трасс')
ON CONFLICT DO NOTHING;
");
    }

    public override void Down()
    {
        Execute.Sql(@"
DELETE FROM public.tag
WHERE slug IN ('rock-climbing', 'alpinism', 'ice-climbing', 'trekking', 'skitour', 'freeride');
");
    }
}