namespace RagMauiApp.Models;

public class Document
{
    public string Id { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string? WorkspaceSlug { get; set; }
    public string? Location { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.Now;

    public override string ToString() => Name;
}