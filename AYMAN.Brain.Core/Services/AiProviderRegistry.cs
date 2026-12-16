
using AYMAN.Brain.Core.Interfaces;
using AYMAN.Brain.Core.Models;

namespace AYMAN.Brain.Core.Services;

public class AiProviderRegistry
{
    private readonly IEnumerable<IAiProvider> _providers;

    public AiProviderRegistry(IEnumerable<IAiProvider> providers)
    {
        _providers = providers;
    }

    public IReadOnlyList<AiProviderInfo> GetProviders()
    {
        return _providers
            .Select(provider => new AiProviderInfo
            {
                ProviderName = provider.ProviderName,
                ModelName = provider.ModelName,

                // Only providers with configured credentials are registered
                // by AddAymanProviders. This is configuration availability,
                // not a live API health check.
                IsAvailable = true
            })
            .ToList();
    }
}
