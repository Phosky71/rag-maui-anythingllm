using RagMauiApp.ViewModels;
using System.Collections.Specialized;

namespace RagMauiApp.Views;

public partial class ChatPage : ContentPage
{
    private readonly ChatViewModel _vm;
    
    public ChatPage() : this(IPlatformApplication.Current!.Services.GetRequiredService<ChatViewModel>()) { }

    public ChatPage(ChatViewModel vm)
    {
        InitializeComponent();
        _vm = vm;
        BindingContext = _vm;

        _vm.Messages.CollectionChanged += OnMessagesChanged;
    }

    private void OnMessagesChanged(object? sender, NotifyCollectionChangedEventArgs e)
    {
        if (_vm.Messages.Count > 0)
        {
            MainThread.BeginInvokeOnMainThread(async () =>
            {
                await Task.Delay(50);
                MessagesView.ScrollTo(_vm.Messages.Count - 1, position: ScrollToPosition.End, animate: true);
            });
        }
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        
        await _vm.LoadWorkspacesAsync();
    }
}