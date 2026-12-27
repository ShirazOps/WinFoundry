using System.Collections.ObjectModel;
using Microsoft.AI.Foundry.Local;
using Microsoft.UI.Dispatching;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using WinFoundry.Models;

// To learn more about WinUI, the WinUI project structure,
// and more about our project templates, see: http://aka.ms/winui-project-info.

namespace WinFoundry.Pages;

public sealed partial class HomePage : Page
{
    private readonly DispatcherQueue _dispatcherQueue =
        DispatcherQueue.GetForCurrentThread()
        ?? throw new InvalidOperationException("The page must be created on the UI thread.");

    public ObservableCollection<FoundryModelItem> ModelItems { get; } = [];

    public HomePage()
    {
        InitializeComponent();
        UpdateEmptyState();
    }

    private async void Refresh_Click(object sender, RoutedEventArgs e)
    {
        RefreshButton.IsEnabled = false;
        StatusInfoBar.IsOpen = false;

        try
        {
            var models = await ((App)Application.Current).FoundryLocal.ListModelsAsync();
            var items = models
                .OrderBy(model => model.Alias, StringComparer.OrdinalIgnoreCase)
                .Select(model => new FoundryModelItem(model))
                .ToList();

            await Task.WhenAll(items.Select(item => item.RefreshStateAsync()));

            ModelItems.Clear();
            foreach (var item in items)
            {
                ModelItems.Add(item);
            }

            UpdateEmptyState();
        }
        catch (Exception ex)
        {
            ShowError($"Could not load the model catalogue: {ex.Message}");
        }
        finally
        {
            RefreshButton.IsEnabled = true;
        }
    }

    private async void Download_Click(object sender, RoutedEventArgs e)
    {
        if (GetModelItem(sender) is not { } item)
        {
            return;
        }

        await RunModelOperationAsync(
            item,
            async () =>
            {
                await item.Model.DownloadAsync(progress =>
                    _dispatcherQueue.TryEnqueue(() => item.ReportDownloadProgress(progress)));
            },
            "Downloading model",
            isDownloading: true);
    }

    private async void Load_Click(object sender, RoutedEventArgs e)
    {
        if (GetModelItem(sender) is { } item)
        {
            await RunModelOperationAsync(item, () => item.Model.LoadAsync(), "Loading model");
        }
    }

    private async void Unload_Click(object sender, RoutedEventArgs e)
    {
        if (GetModelItem(sender) is { } item)
        {
            await RunModelOperationAsync(item, () => item.Model.UnloadAsync(), "Unloading model");
        }
    }

    private async void Remove_Click(object sender, RoutedEventArgs e)
    {
        if (GetModelItem(sender) is { } item)
        {
            await RunModelOperationAsync(
                item,
                () => item.Model.RemoveFromCacheAsync(),
                "Removing model from this device");
        }
    }

    private async Task RunModelOperationAsync(
        FoundryModelItem item,
        Func<Task> operation,
        string status,
        bool isDownloading = false)
    {
        StatusInfoBar.IsOpen = false;
        item.BeginOperation(status, isDownloading);

        try
        {
            await operation();
            await item.RefreshStateAsync();
        }
        catch (Exception ex)
        {
            item.SetError($"{status} failed: {ex.Message}");
            ShowError($"{status} failed: {ex.Message}");
        }
        finally
        {
            item.EndOperation();
        }
    }

    private FoundryModelItem? GetModelItem(object sender) =>
        (sender as FrameworkElement)?.DataContext as FoundryModelItem;

    private void ShowError(string message)
    {
        StatusInfoBar.Message = message;
        StatusInfoBar.IsOpen = true;
    }

    private void UpdateEmptyState()
    {
        EmptyState.Visibility = ModelItems.Count == 0 ? Visibility.Visible : Visibility.Collapsed;
    }
}
