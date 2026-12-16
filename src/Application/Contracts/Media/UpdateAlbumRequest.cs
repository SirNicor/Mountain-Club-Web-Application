#nullable enable
namespace Application.Contracts.Media;

public sealed record UpdateAlbumRequest(
    string Title,
    string Description,
    int? EventId,
    bool IsPublic);