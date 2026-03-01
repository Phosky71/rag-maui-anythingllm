using RagMauiApp.Models;

namespace RagMauiApp.Services;

public interface IAnythingLlmService
{
    Task<List<Workspace>> GetWorkspacesAsync();
    Task<Workspace?> CreateWorkspaceAsync(string name);
    Task<bool> DeleteWorkspaceAsync(string slug);
    Task<bool> UpdateWorkspaceAsync(string slug, string name, string? systemPrompt);
    Task<List<Document>> GetDocumentsAsync();
    Task<bool> UploadDocumentAsync(string filePath, string workspaceSlug);
    Task<bool> UpdateEmbeddingsAsync(string workspaceSlug);
    Task<RagResponse> ChatAsync(string workspaceSlug, string message, string mode, string? sessionId = null);
    Task<List<Document>> GetWorkspaceDocumentsAsync(string workspaceSlug);
    Task<bool> MoveDocumentToWorkspaceAsync(string documentLocation, string targetWorkspaceSlug);
    Task<bool> DeleteDocumentAsync(string documentLocation);
}