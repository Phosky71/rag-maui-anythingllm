namespace RagMauiApp.Models;

public class Workspace
{
    public string Slug { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string? SystemPrompt { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.Now;
    public List<Document> Documents { get; set; } = new();

    public override string ToString() => Name;
}