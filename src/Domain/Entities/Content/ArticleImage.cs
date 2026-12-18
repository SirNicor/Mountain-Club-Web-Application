namespace Domain.Entities.Content;

public class ArticleImage
{
    public int Id { get; set; }
    public int ArticleId { get; set; }
    public long FileSize { get; set; }
    public int Width { get; set; }
    public int Height { get; set; }
    public DateTime UploadDate { get; set; }
    public int SortOrder { get; set; }
    public bool IsCover { get; set; }
    public int UploadedByUserId { get; set; }
    public string FilePath { get; set; } = string.Empty;
    public string? ThumbnailPath { get; set; }
    public string Description { get; set; } = string.Empty;
    public string FileName { get; set; } = string.Empty;
    public string FileType { get; set; } = string.Empty;
}