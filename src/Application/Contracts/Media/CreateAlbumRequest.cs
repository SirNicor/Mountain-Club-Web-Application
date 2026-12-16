#nullable enable
namespace Application.Contracts.Media;

public sealed record CreateAlbumRequest(
    string Title,
    string Description,
    int? EventId,
    bool IsPublic);