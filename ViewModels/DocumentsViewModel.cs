using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using RagMauiApp.Models;
using RagMauiApp.Services;

namespace RagMauiApp.ViewModels;

public partial class DocumentsViewModel : ObservableObject
{
    private readonly IAnythingLlmService _rag;

    [ObservableProperty] private ObservableCollection<Document> _documents = new();
    [ObservableProperty] private ObservableCollection<Workspace> _workspaces = new();
    [ObservableProperty] private Workspace? _selectedWorkspace;
    [ObservableProperty] private Document? _selectedDocument;
    [ObservableProperty] private bool _isBusy;
    [ObservableProperty] private string _statusMessage = string.Empty;

    public DocumentsViewModel(IAnythingLlmService rag)
    {
        _rag = rag;
    }

    [RelayCommand]
    public async Task LoadAsync()
    {
        IsBusy = true;
        try
        {
            var workspaces = await _rag.GetWorkspacesAsync();
            Workspaces.Clear();
            foreach (var w in workspaces) Workspaces.Add(w);
            await LoadDocumentsAsync();
        }
        catch (Exception ex)
        {
            StatusMessage = $"Error: {ex.Message}";
        }
        finally
        {
            IsBusy = false;
        }
    }

    [RelayCommand]
    public async Task LoadDocumentsAsync()
    {
        IsBusy = true;
        try
        {
            List<Document> docs;
            if (SelectedWorkspace != null)
                docs = await _rag.GetWorkspaceDocumentsAsync(SelectedWorkspace.Slug);
            else
                docs = await _rag.GetDocumentsAsync();
            Documents.Clear();
            foreach (var d in docs) Documents.Add(d);
        }
        catch (Exception ex)
        {
            StatusMessage = $"Error: {ex.Message}";
        }
        finally
        {
            IsBusy = false;
        }
    }

    [RelayCommand]
    public async Task UploadDocumentAsync(string filePath)
    {
        if (SelectedWorkspace == null)
        {
            StatusMessage = "Selecciona un workspace.";
            return;
        }

        IsBusy = true;
        try
        {
            var ok = await _rag.UploadDocumentAsync(filePath, SelectedWorkspace.Slug);
            StatusMessage = ok ? "Documento subido y embeddings actualizados." : "Error al subir documento.";
            if (ok) await LoadDocumentsAsync();
        }
        catch (Exception ex)
        {
            StatusMessage = $"Error: {ex.Message}";
        }
        finally
        {
            IsBusy = false;
        }
    }

    [RelayCommand]
    public async Task MoveDocumentAsync(Document documentToMove)
    {
        if (documentToMove == null || string.IsNullOrEmpty(documentToMove.Location)) return;

        var targetSlug = await Application.Current.MainPage.DisplayPromptAsync(
            "Mover Documento",
            $"Escribe el nombre corto (slug) del Workspace destino para '{documentToMove.Name}':");

        if (string.IsNullOrWhiteSpace(targetSlug)) return;

        IsBusy = true;
        try
        {
            var ok = await _rag.MoveDocumentToWorkspaceAsync(documentToMove.Location, targetSlug.Trim());
            StatusMessage = "Documento movido correctamente y embeddings actualizados.";
            await LoadDocumentsAsync();
        }
        catch (Exception ex) 
        { 
            StatusMessage = ex.Message; 
        }
        finally { IsBusy = false; }
    }

    [RelayCommand]
    public async Task DeleteDocumentAsync(Document documentToDelete)
    {
        if (documentToDelete == null || string.IsNullOrEmpty(documentToDelete.Location)) return;

        bool confirm = await Application.Current.MainPage.DisplayAlert("Confirmar", 
            $"¿Seguro que quieres borrar '{documentToDelete.Name}'?", "Sí", "No");
    
        if (!confirm) return;

        IsBusy = true;
        try
        {
            await _rag.DeleteDocumentAsync(documentToDelete.Location);
        
            Documents.Remove(documentToDelete);
            SelectedDocument = null;
            StatusMessage = "Documento eliminado correctamente de AnythingLLM.";
        }
        catch (Exception ex) 
        { 
            StatusMessage = ex.Message; 
        }
        finally { IsBusy = false; }
    }



    [RelayCommand]
    public async Task UpdateEmbeddingsAsync()
    {
        if (SelectedWorkspace == null)
        {
            StatusMessage = "Selecciona un workspace.";
            return;
        }

        IsBusy = true;
        try
        {
            var ok = await _rag.UpdateEmbeddingsAsync(SelectedWorkspace.Slug);
            StatusMessage = ok ? "Embeddings actualizados." : "Error al actualizar embeddings.";
        }
        catch (Exception ex)
        {
            StatusMessage = $"Error: {ex.Message}";
        }
        finally
        {
            IsBusy = false;
        }
    }
}