using Microsoft.AI.Foundry.Local;
using Microsoft.Extensions.Logging.Abstractions;

namespace WinFoundry.Services;

public sealed class FoundryLocalService : IDisposable
{
    private readonly SemaphoreSlim _initialisationLock = new(1, 1);
    private FoundryLocalManager? _manager;

    public async Task<List<IModel>> ListModelsAsync()
    {
        var manager = await GetManagerAsync();
        var catalogue = await manager.GetCatalogAsync();
        return await catalogue.ListModelsAsync();
    }

    public void Dispose()
    {
        _manager?.Dispose();
        _manager = null;
        _initialisationLock.Dispose();
    }

    private async Task<FoundryLocalManager> GetManagerAsync()
    {
        if (_manager is not null)
        {
            return _manager;
        }

        await _initialisationLock.WaitAsync();
        try
        {
            if (_manager is not null)
            {
                return _manager;
            }

            await FoundryLocalManager.CreateAsync(
                new Configuration { AppName = "WinFoundry" },
                NullLogger<FoundryLocalService>.Instance);
            _manager = FoundryLocalManager.Instance;
            return _manager;
        }
        finally
        {
            _initialisationLock.Release();
        }
    }
}
