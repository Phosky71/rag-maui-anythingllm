using RagMauiApp.Models;
using RagMauiApp.ViewModels;

namespace RagMauiApp.Views;

public partial class DocumentsPage : ContentPage
{
    private readonly DocumentsViewModel _vm;

    public DocumentsPage() : this(IPlatformApplication.Current!.Services.GetRequiredService<DocumentsViewModel>())
    {
    }

    public DocumentsPage(DocumentsViewModel viewModel)
    {
        InitializeComponent();
        _vm = viewModel;
        BindingContext = viewModel;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await _vm.LoadAsync();
    }

    private async void OnUploadDocumentClicked(object sender, EventArgs e)
    {
        if (_vm.SelectedWorkspace == null)
        {
            _vm.StatusMessage = "Selecciona un workspace arriba antes de subir un documento.";
            return;
        }

        try
        {
            var result = await FilePicker.Default.PickAsync(new PickOptions
            {
                PickerTitle = "Selecciona un documento"
            });

            if (result != null)
            {
                await _vm.UploadDocumentAsync(result.FullPath);
            }
        }
        catch (Exception ex)
        {
            _vm.StatusMessage = $"Error al seleccionar el archivo: {ex.Message}";
        }
    }

    // --- SELECCIÓN GLOBAL INFALIBLE ---
    private void OnDocumentSelected(object sender, SelectionChangedEventArgs e)
    {
        // Esto se ejecuta cada vez que haces un clic (izquierdo o derecho) sobre un archivo de la lista
        if (e.CurrentSelection.FirstOrDefault() is Document doc)
        {
            _vm.SelectedDocument = doc;
        }
    }


    // --- SWIPE (MÓVILES) ---
    private void OnSwipeMoveClicked(object sender, EventArgs e)
    {
        if (sender is SwipeItem swipeItem && swipeItem.CommandParameter is Document doc)
        {
            _ = _vm.MoveDocumentAsync(doc);
        }
    }

    private void OnSwipeDeleteClicked(object sender, EventArgs e)
    {
        if (sender is SwipeItem swipeItem && swipeItem.CommandParameter is Document doc)
        {
            _ = _vm.DeleteDocumentAsync(doc);
        }
    }


    // --- MENÚ CONTEXTUAL (WINDOWS) ---
    private void OnMenuMoveClicked(object sender, EventArgs e)
    {
        // Usamos directamente el SelectedDocument del ViewModel, que ya fue establecido por el OnDocumentSelected
        if (_vm.SelectedDocument != null)
        {
            _ = _vm.MoveDocumentAsync(_vm.SelectedDocument);
        }
        else
        {
            _vm.StatusMessage = "Por favor, haz clic izquierdo normal sobre el documento antes de hacer clic derecho.";
        }
    }

    private void OnMenuDeleteClicked(object sender, EventArgs e)
    {
        if (_vm.SelectedDocument != null)
        {
            _ = _vm.DeleteDocumentAsync(_vm.SelectedDocument);
        }
        else
        {
            _vm.StatusMessage = "Por favor, haz clic izquierdo normal sobre el documento antes de hacer clic derecho.";
        }
    }
}