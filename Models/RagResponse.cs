namespace RagMauiApp.Models;

public class RagResponse
{
    public string TextResponse { get; set; } = string.Empty;
    public List<SourceChunk> Sources { get; set; } = new();
    public string? Error { get; set; }
    public bool HasError => !string.IsNullOrEmpty(Error);
}