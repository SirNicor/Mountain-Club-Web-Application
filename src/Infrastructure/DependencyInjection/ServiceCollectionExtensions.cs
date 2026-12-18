#nullable enable
using Application.Abstractions.Ports;
using Dapper;
using Domain.Abstractions.Repositories.Audit;
using Domain.Abstractions.Repositories.Content;
using Domain.Abstractions.Repositories.Events;
using Domain.Abstractions.Repositories.Identity;
using Domain.Abstractions.Repositories.Lookups;
using Domain.Abstractions.Repositories.Media;
using Domain.Abstractions.Repositories.Rbac;
using Domain.Abstractions.Repositories.Tagging;
using Infrastructure.Abstractions;
using Infrastructure.Configuration;
using Infrastructure.Data;
using Infrastructure.Repositories;
using Infrastructure.Security;
using Infrastructure.Storage;
using Infrastructure.Text;
using Infrastructure.Time;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Infrastructure.DependencyInjection;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        var connectionString = ConnectionStringResolver.Resolve(configuration);
        DefaultTypeMap.MatchNamesWithUnderscores = true;

        services.AddSingleton<IDbConnectionFactory>(new DbConnectionFactory(
            connectionString, configuration.GetValue<bool>("MiniProfiler:Enabled")));

        services.AddScoped<IDbSession, DbSession>();
        services.AddScoped<IUnitOfWork, UnitOfWork>();

        services.AddScoped<IEventRepository, EventRepository>();
        services.AddScoped<IEventRegistrationRepository, EventRegistrationRepository>();
        services.AddScoped<IDifficultyLevelRepository, DifficultyLevelRepository>();
        services.AddScoped<IRegistrationStatusRepository, RegistrationStatusRepository>();
        services.AddScoped<IPersonalAccountRepository, PersonalAccountRepository>();
        services.AddScoped<IUserRepository, UserRepository>();
        services.AddScoped<IUserRoleRepository, UserRoleRepository>();
        services.AddScoped<IRoleRepository, RoleRepository>();
        services.AddScoped<IRefreshTokenRepository, RefreshTokenRepository>();
        services.AddScoped<IRolePermissionRepository, RolePermissionRepository>();
        services.AddScoped<IAuditLogRepository, AuditLogRepository>();
        services.AddScoped<INotificationRepository, NotificationRepository>();
        services.AddScoped<IEventTagRepository, EventTagRepository>();
        services.AddScoped<IEventStatusRepository, EventStatusRepository>();
        services.AddScoped<IArticleRepository, ArticleRepository>();
        services.AddScoped<IArticleTagRepository, ArticleTagRepository>();
        services.AddScoped<ISportCategoryRepository, SportCategoryRepository>();
        services.AddSingleton<ISlugGenerator, SlugGenerator>();

        services.AddSingleton<IPasswordHasher, BcryptPasswordHasher>();
        services.AddSingleton<IAccessTokenProvider, JwtAccessTokenProvider>();
        services.AddSingleton<IRefreshTokenGenerator, RandomRefreshTokenGenerator>();
        services.AddSingleton<IClock, SystemClock>();
        services.AddSingleton<IFileStorage, LocalFileStorage>();
        services.AddScoped<IPhotoAlbumRepository, PhotoAlbumRepository>();
        services.AddScoped<IPhotoRepository, PhotoRepository>();
        services.AddScoped<Domain.Abstractions.Repositories.Content.IArticleImageRepository, ArticleImageRepository>();
        services.AddScoped<Domain.Abstractions.Repositories.Events.IEventImageRepository, EventImageRepository>();
        services.AddScoped<IEquipmentRepository, EquipmentRepository>();
        services.AddScoped<IEventEquipmentRepository, EventEquipmentRepository>();
        services.AddScoped<ITagRepository, TagRepository>();
        services.AddScoped<ILocationRepository, LocationRepository>();
        services.AddScoped<IEventTypeRepository, EventTypeRepository>();
        services.AddScoped<IPageContentRepository, PageContentRepository>();
        services.AddScoped<IClubContactRepository, ClubContactRepository>();
        services.AddSingleton<IFileValidator, FileValidator>();
        services.AddSingleton<IImageProcessor, ImageSharpProcessor>();
        services.AddSingleton<IUploadLimits, UploadLimitsAdapter>();

        services.AddScoped<IPermissionChecker, RbacPermissionChecker>();

        services.Configure<FileStorageOptions>(configuration.GetSection("FileStorage"));

        return services;
    }
}