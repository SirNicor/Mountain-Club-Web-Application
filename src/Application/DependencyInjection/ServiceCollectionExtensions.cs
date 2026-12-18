#nullable enable
using System.Linq;
using Application.Abstractions.Ports;
using Application.Abstractions.Services;
using Application.Mapping;
using Application.Services;
using Application.Validators;
using Domain.Abstractions.Repositories.Audit;
using Domain.Abstractions.Repositories.Content;
using Domain.Abstractions.Repositories.Events;
using Domain.Abstractions.Repositories.Identity;
using Domain.Abstractions.Repositories.Media;
using FluentValidation;
using Microsoft.Extensions.DependencyInjection;

namespace Application.DependencyInjection;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddScoped<IAuthenticationService, AuthenticationService>();
        services.AddScoped<IEventRegistrationService, EventRegistrationService>();
        services.AddScoped<IArticleService, ArticleService>();
        services.AddScoped<IEventService, EventService>();
        services.AddScoped<INotificationService, NotificationService>();
        services.AddScoped<IUserApprovalService, UserApprovalService>();
        services.AddScoped<IUserService, UserService>();
        services.AddScoped<IAuditService, AuditService>();

        services.AddSingleton<EventMapper>();
        services.AddSingleton<RegistrationMapper>();
        services.AddSingleton<NotificationMapper>();
        services.AddSingleton<AuditMapper>();
        services.AddSingleton<ArticleMapper>();
        services.AddSingleton<AlbumMapper>();
        services.AddSingleton<PhotoMapper>();
        services.AddSingleton<EquipmentMapper>();
        services.AddSingleton<LookupMapper>();
        services.AddScoped<IAlbumService, AlbumService>();
        services.AddScoped<IPhotoService, PhotoService>();
        services.AddScoped<IEntityImageService, EntityImageService>();
        services.AddScoped<IEquipmentService, EquipmentService>();
        services.AddScoped<ILookupService, LookupService>();

        services.AddSingleton<ISortFieldValidator<EventSortField>, EventSortFieldValidator>();
        services.AddSingleton<ISortFieldValidator<RegistrationSortField>, RegistrationSortFieldValidator>();
        services.AddSingleton<ISortFieldValidator<EquipmentSortField>, EquipmentSortFieldValidator>();
        services.AddSingleton<ISortFieldValidator<ArticleSortField>, ArticleSortFieldValidator>();
        services.AddSingleton<ISortFieldValidator<AuditSortField>, AuditSortFieldValidator>();
        services.AddSingleton<ISortFieldValidator<UserSortField>, UserSortFieldValidator>();
        services.AddSingleton<ISortFieldValidator<AlbumSortField>, AlbumSortFieldValidator>();

        var assembly = typeof(ServiceCollectionExtensions).Assembly;
        var openValidator = typeof(IValidator<>);

        foreach (var type in assembly.GetTypes()
                     .Where(t => t is { IsAbstract: false, IsInterface: false, IsGenericTypeDefinition: false }))
        {
            foreach (var validatorInterface in type.GetInterfaces()
                         .Where(i => i.IsGenericType && i.GetGenericTypeDefinition() == openValidator))
            {
                services.AddScoped(validatorInterface, type);
            }
        }

        return services;
    }
}