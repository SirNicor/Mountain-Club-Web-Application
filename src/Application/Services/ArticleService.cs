#nullable enable
using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Application.Abstractions.Ports;
using Application.Abstractions.Services;
using Application.Contracts.Content;
using Application.Mapping;
using Domain.Abstractions.Repositories.Content;
using Domain.Abstractions.Repositories.Identity;
using Domain.Abstractions.Repositories.Lookups;
using Domain.Abstractions.Repositories.Tagging;
using Domain.Common;
using Domain.Entities.Content;
using Domain.Entities.Identity;
using Domain.Exceptions;

namespace Application.Services;

public sealed class ArticleService : IArticleService
{
    private const int MaxSlugAttempts = 100;

    private readonly IArticleRepository _repository;
    private readonly IArticleTagRepository _tagRepository;
    private readonly ISportCategoryRepository _sportCategoryRepository;
    private readonly IUserRepository _userRepository;
    private readonly ISlugGenerator _slugGenerator;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IClock _clock;
    private readonly ArticleMapper _mapper;

    public ArticleService(
        IArticleRepository repository,
        IArticleTagRepository tagRepository,
        ISportCategoryRepository sportCategoryRepository,
        IUserRepository userRepository,
        ISlugGenerator slugGenerator,
        IUnitOfWork unitOfWork,
        IClock clock,
        ArticleMapper mapper)
    {
        _repository = repository;
        _tagRepository = tagRepository;
        _sportCategoryRepository = sportCategoryRepository;
        _userRepository = userRepository;
        _slugGenerator = slugGenerator;
        _unitOfWork = unitOfWork;
        _clock = clock;
        _mapper = mapper;
    }

    public async Task<ArticleDto?> GetByIdAsync(int id, CancellationToken ct = default)
    {
        var entity = await _repository.GetByIdAsync(id, ct);
        if (entity is null) return null;
        var mapped = await MapPageAsync(new PagedResult<Article>(new List<Article> { entity }, 1, 1, 1), ct);
        return mapped.Items[0];
    }

    public async Task<ArticleDto?> GetBySlugAsync(string slug, CancellationToken ct = default)
    {
        var entity = await _repository.GetBySlugAsync(slug, ct);
        if (entity is null) return null;

        if (entity.IsPublished)
        {
            await _repository.IncrementViewsAsync(entity.Id, ct);
            var published = await MapPageAsync(new PagedResult<Article>(new List<Article> { entity }, 1, 1, 1), ct);
            return published.Items[0] with { ViewsCount = published.Items[0].ViewsCount + 1 };
        }

        var mapped = await MapPageAsync(new PagedResult<Article>(new List<Article> { entity }, 1, 1, 1), ct);
        return mapped.Items[0];
    }

    public async Task<PagedResult<ArticleDto>> GetPagedAsync(ArticleFilter filter, CancellationToken ct = default)
    {
        var page = await _repository.GetPagedAsync(filter, ct);
        return await MapPageAsync(page, ct);
    }

    public async Task<ArticleDto> CreateAsync(CreateArticleRequest request, int authorId, CancellationToken ct = default)
    {
        return await _unitOfWork.ExecuteAsync(async ct =>
        {
            var now = _clock.UtcNow;
            var entity = new Article
            {
                Title = request.Title,
                Content = request.Content,
                SportCategoryId = request.SportCategoryId,
                AuthorId = authorId,
                PublishDate = now,
                IsPublished = false,
                IsGuestVisible = request.IsGuestVisible,
                ViewsCount = 0,
                CreatedAt = now,
                MetaDescription = request.MetaDescription,
                Slug = await ResolveSlugAsync(request.Title, ct)
            };

            entity.Id = await _repository.CreateAsync(entity, ct);

            if (request.TagIds is { Count: > 0 })
            {
                await _tagRepository.SetTagsAsync(entity.Id, request.TagIds, ct);
            }

            var mapped = await MapPageAsync(new PagedResult<Article>(new List<Article> { entity }, 1, 1, 1), ct);
            return mapped.Items[0];
        }, ct);
    }

    public async Task<bool> PublishAsync(int articleId, bool isPublished, CancellationToken ct = default)
    {
        return await _unitOfWork.ExecuteAsync(async ct =>
        {
            var entity = await _repository.GetByIdAsync(articleId, ct)
                         ?? throw new NotFoundException("Article", articleId);

            if (entity.IsPublished == isPublished) return true;

            return await _repository.SetPublishedAsync(articleId, isPublished, ct);
        }, ct);
    }

    public async Task<bool> DeleteAsync(int articleId, CancellationToken ct = default)
    {
        return await _unitOfWork.ExecuteAsync(async ct =>
        {
            return await _repository.DeleteAsync(articleId, ct);
        }, ct);
    }

    private async Task<string> ResolveSlugAsync(string title, CancellationToken ct)
    {
        var baseSlug = _slugGenerator.Generate(title);
        var slug = baseSlug;

        for (var attempt = 0; attempt < MaxSlugAttempts; attempt++)
        {
            if (await _repository.GetBySlugAsync(slug, ct) is null) return slug;
            slug = baseSlug + "-" + (attempt + 2);
        }

        throw new BusinessException("Не удалось подобрать уникальный slug.");
    }

    private async Task<PagedResult<ArticleDto>> MapPageAsync(PagedResult<Article> page, CancellationToken ct)
    {
        var categories = await _sportCategoryRepository.GetAllAsync(ct);
        var categoryNames = new Dictionary<int, string>();
        foreach (var category in categories) categoryNames[category.Id] = category.Name;

        var authorIds = new HashSet<int>();
        foreach (var entity in page.Items) authorIds.Add(entity.AuthorId);
        var authors = await _userRepository.GetByIdsAsync(authorIds, ct);
        var authorNames = new Dictionary<int, string>();
        foreach (var user in authors) authorNames[user.Id] = FormatAuthorName(user);

        var items = new List<ArticleDto>(page.Items.Count);
        foreach (var entity in page.Items)
        {
            var categoryName = categoryNames.TryGetValue(entity.SportCategoryId, out var cn) ? cn : string.Empty;
            var authorName = authorNames.TryGetValue(entity.AuthorId, out var an) ? an : string.Empty;
            items.Add(_mapper.ToDto(entity, categoryName, authorName));
        }

        return new PagedResult<ArticleDto>(items, page.TotalCount, page.Page, page.PageSize);
    }

    private static string FormatAuthorName(User user)
    {
        return user.Login;
    }
}