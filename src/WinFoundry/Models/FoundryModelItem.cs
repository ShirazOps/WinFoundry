using System.ComponentModel;
using System.Runtime.CompilerServices;
using Microsoft.AI.Foundry.Local;
using Microsoft.UI.Xaml;

namespace WinFoundry.Models;

public sealed class FoundryModelItem : INotifyPropertyChanged
{
    private bool _isCached;
    private bool _isLoaded;
    private bool _isBusy;
    private bool _isDownloading;
    private double _downloadProgress;
    private string _statusText = "Available";

    public FoundryModelItem(IModel model)
    {
        Model = model;
    }

    public event PropertyChangedEventHandler? PropertyChanged;

    public IModel Model { get; }

    public string Alias => Model.Alias;

    public string Id => Model.Id;

    public bool IsCached
    {
        get => _isCached;
        private set
        {
            if (SetField(ref _isCached, value))
            {
                NotifyAvailabilityChanged();
            }
        }
    }

    public bool IsLoaded
    {
        get => _isLoaded;
        private set
        {
            if (SetField(ref _isLoaded, value))
            {
                NotifyAvailabilityChanged();
            }
        }
    }

    public bool IsBusy
    {
        get => _isBusy;
        private set
        {
            if (SetField(ref _isBusy, value))
            {
                NotifyAvailabilityChanged();
            }
        }
    }

    public bool IsDownloading
    {
        get => _isDownloading;
        private set
        {
            if (SetField(ref _isDownloading, value))
            {
                OnPropertyChanged(nameof(ProgressVisibility));
            }
        }
    }

    public double DownloadProgress
    {
        get => _downloadProgress;
        private set => SetField(ref _downloadProgress, value);
    }

    public string StatusText
    {
        get => _statusText;
        private set => SetField(ref _statusText, value);
    }

    public Visibility ProgressVisibility => IsDownloading ? Visibility.Visible : Visibility.Collapsed;

    public bool CanDownload => !IsBusy && !IsCached;

    public bool CanLoad => !IsBusy && IsCached && !IsLoaded;

    public bool CanUnload => !IsBusy && IsLoaded;

    public bool CanRemove => !IsBusy && IsCached && !IsLoaded;

    public async Task RefreshStateAsync()
    {
        IsCached = await Model.IsCachedAsync();
        IsLoaded = await Model.IsLoadedAsync();
        StatusText = IsLoaded ? "Loaded in memory" : IsCached ? "Downloaded to this device" : "Available to download";
    }

    public void BeginOperation(string status, bool isDownloading = false)
    {
        IsBusy = true;
        IsDownloading = isDownloading;
        DownloadProgress = 0;
        StatusText = status;
    }

    public void ReportDownloadProgress(float progress)
    {
        DownloadProgress = Math.Clamp(progress, 0, 100);
        StatusText = $"Downloading model: {DownloadProgress:0}%";
    }

    public void SetError(string message)
    {
        StatusText = message;
    }

    public void EndOperation()
    {
        IsBusy = false;
        IsDownloading = false;
    }

    private void NotifyAvailabilityChanged()
    {
        OnPropertyChanged(nameof(CanDownload));
        OnPropertyChanged(nameof(CanLoad));
        OnPropertyChanged(nameof(CanUnload));
        OnPropertyChanged(nameof(CanRemove));
    }

    private bool SetField<T>(ref T field, T value, [CallerMemberName] string? propertyName = null)
    {
        if (EqualityComparer<T>.Default.Equals(field, value))
        {
            return false;
        }

        field = value;
        OnPropertyChanged(propertyName);
        return true;
    }

    private void OnPropertyChanged([CallerMemberName] string? propertyName = null) =>
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
}
