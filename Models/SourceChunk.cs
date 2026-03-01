namespace RagMauiApp.Models;

public class SourceChunk
{
    public string DocumentName { get; set; } = string.Empty;
    public string Text { get; set; } = string.Empty;
    public double Score { get; set; }
    public string? Position { get; set; } // pagina o minuto
}