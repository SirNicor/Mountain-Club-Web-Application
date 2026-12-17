using Api.Endpoints;
using Api.Extensions;
using Api.Http;
using Api.Middleware;
using Application.Abstractions.Ports;
using Application.DependencyInjection;
using Infrastructure.DependencyInjection;
using StackExchange.Profiling;

var builder = WebApplication.CreateBuilder(args);
Directory.CreateDirectory(Path.Combine(builder.Environment.ContentRootPath, "wwwroot"));

builder.Services.AddInfrastructure(builder.Configuration);
builder.Services.Configure<Microsoft.AspNetCore.Http.Json.JsonOptions>(options =>
{
    options.SerializerOptions.PropertyNameCaseInsensitive = true;
});
builder.Services.AddApplication();
builder.Services.AddJwtAuthentication(builder.Configuration);

builder.Services.AddHttpContextAccessor();
builder.Services.AddScoped<ICurrentUserAccessor, HttpContextCurrentUserAccessor>();

var corsOrigin = builder.Configuration["Cors:AllowedOrigin"]
    ?? throw new System.InvalidOperationException("Cors:AllowedOrigin is not configured.");

builder.Services.AddCors(options => options.AddDefaultPolicy(policy => policy
    .WithOrigins(corsOrigin)
    .AllowCredentials()
    .WithMethods("GET", "POST", "PUT", "PATCH", "DELETE", "OPTIONS")
    .WithHeaders("Authorization", "Content-Type", "Accept")));

builder.Services.AddOpenApi();

if (builder.Configuration.GetValue<bool>("MiniProfiler:Enabled"))
{
    builder.Services.AddMiniProfiler(options => options.RouteBasePath = "/profiler");
}

var app = builder.Build();

app.UseMiddleware<ExceptionHandlingMiddleware>();
app.UseHttpsRedirection();
app.UseStaticFiles();

// SPA fallback: всё, что не /api/* и не статический файл, возвращает index.html
app.Use(async (ctx, next) =>
{
    await next();
    if (ctx.Response.StatusCode == 404
        && !ctx.Request.Path.StartsWithSegments("/api")
        && !ctx.Request.Path.StartsWithSegments("/health")
        && !ctx.Request.Path.StartsWithSegments("/profiler"))
    {
        ctx.Request.Path = "/index.html";
        await next();
    }
});
app.UseCors();
app.UseAuthentication();
app.UseAuthorization();

if (app.Configuration.GetValue<bool>("MiniProfiler:Enabled"))
{
    app.UseMiniProfiler();
}

app.MapGet("/health", () => Results.Ok(new { status = "healthy", timestamp = System.DateTime.UtcNow }));
app.MapAuthEndpoints();
app.MapRegistrationEndpoints();
app.MapAdminEndpoints();
app.MapAdminEventEndpoints();
app.MapEventEndpoints();
app.MapNotificationEndpoints();
app.MapPublicArticleEndpoints();
app.MapAdminArticleEndpoints();
app.MapPublicAlbumEndpoints();
app.MapAdminAlbumEndpoints();
app.MapEquipmentEndpoints();
app.MapAdminEquipmentEndpoints();
app.MapLookupEndpoints();
app.MapAdminLookupEndpoints();
app.MapAdminUserEndpoints();
app.MapAdminAuditEndpoints();
app.MapProfileEndpoints();
app.MapOpenApi();

app.Run();