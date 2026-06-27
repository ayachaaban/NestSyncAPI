namespace NestSyncAPI.Models;

public class MediaUpload
{
    public int Id { get; set; }
    public int ChildId { get; set; }
    public string ChildName { get; set; } = string.Empty;
    public string Type { get; set; } = "photo";
    public string Url { get; set; } = string.Empty;
    public string Caption { get; set; } = string.Empty;
    public string UploadedBy { get; set; } = string.Empty;
    public string Date { get; set; } = string.Empty;
}










