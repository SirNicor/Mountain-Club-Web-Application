#nullable enable
using System;
using Application.Abstractions.Ports;
using Domain.Abstractions.Repositories.Content;

namespace Application.Validators;

public sealed class ArticleSortFieldValidator : ISortFieldValidator<ArticleSortField>
{
    public bool IsSupported(ArticleSortField sortField) => Enum.IsDefined(sortField);

    public string ResolveColumn(ArticleSortField sortField) => sortField switch
    {
        ArticleSortField.PublishDate => "a.publish_date",
        ArticleSortField.Title => "a.title",
        ArticleSortField.ViewsCount => "a.views_count",
        _ => "a.publish_date"
    };
}