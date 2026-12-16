using AYMAN.Brain.Core.Extensions;
using AYMAN.Brain.Core.Interfaces;
using AYMAN.Brain.Providers.Cloudflare;
using AYMAN.Brain.Providers.Gemini;
using AYMAN.Brain.Providers.Groq;
using AYMAN.Brain.Providers.Nvidia;
using AYMAN.Brain.Providers.OpenRouter;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace AYMAN.Brain.Providers.Extensions;

public static class DependencyInjection
{
    private const string NvidiaBaseUrl = "https://integrate.api.nvidia.com/v1/";

    public static IServiceCollection AddAymanProviders(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        services.AddAymanBrain();

        // Register only providers whose required credentials are configured.
        // This prevents one missing key from breaking the whole application.
        if (HasSetting(configuration, "Groq:ApiKey"))
        {
            AddHttpProvider<GroqProvider>(services, "https://api.groq.com/openai/v1/");
            AddAiProvider<GroqProvider>(services);
        }

        if (HasSetting(configuration, "OpenRouter:ApiKey"))
        {
            AddHttpProvider<OpenRouterProvider>(services, "https://openrouter.ai/api/v1/");
            AddAiProvider<OpenRouterProvider>(services);
        }

        if (HasSetting(configuration, "Cloudflare:AccountId") &&
            HasSetting(configuration, "Cloudflare:ApiToken"))
        {
            AddHttpProvider<CloudflareProvider>(services, "https://api.cloudflare.com/client/v4/");
            AddAiProvider<CloudflareProvider>(services);
        }

        if (HasSetting(configuration, "Nvidia:ApiKey"))
        {
            AddHttpProvider<NvidiaKimiProvider>(services, NvidiaBaseUrl);
            AddHttpProvider<NvidiaNemotronSuperVlProvider>(services, NvidiaBaseUrl);
            AddHttpProvider<NvidiaNemotronBoltProvider>(services, NvidiaBaseUrl);

            AddAiProvider<NvidiaKimiProvider>(services);
            AddAiProvider<NvidiaNemotronSuperVlProvider>(services);
            AddAiProvider<NvidiaNemotronBoltProvider>(services);
        }

        if (HasSetting(configuration, "Gemini:ApiKey"))
        {
            services.AddScoped<GeminiProvider>();
            AddAiProvider<GeminiProvider>(services);
        }

        return services;
    }

    private static bool HasSetting(
        IConfiguration configuration,
        string key)
    {
        return !string.IsNullOrWhiteSpace(configuration[key]);
    }

    private static void AddHttpProvider<TProvider>(
        IServiceCollection services,
        string baseUrl)
        where TProvider : class
    {
        services.AddHttpClient<TProvider>(client =>
        {
            client.BaseAddress = new Uri(baseUrl);
        });
    }

    private static void AddAiProvider<TProvider>(
        IServiceCollection services)
        where TProvider : class, IAiProvider
    {
        services.AddScoped<IAiProvider>(
            provider => provider.GetRequiredService<TProvider>());
    }
}
