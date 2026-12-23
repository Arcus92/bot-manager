using BotManager.Ai.Models;
using BotManager.Runtime;

namespace BotManager.Ai;

/// <summary>
///     The interface for a generic AI provider.
/// </summary>
public interface IAiProvider
{
    /// <summary>
    ///     Returns if the provider supports the given model.
    /// </summary>
    /// <param name="model">The name of the model.</param>
    /// <returns>Returns true, if the provider supports the given model.</returns>
    public bool SupportsModel(string model);

    /// <summary>
    ///     Handles an AI chat request.
    /// </summary>
    /// <param name="context">The current runtime context.</param>
    /// <param name="request">The chat request.</param>
    /// <returns>Returns the answer from the AI provider.</returns>
    public Task<string?> ChatAsync(RuntimeContext context, AiChatRequest request);
}

/// <summary>
///     Static handler for <see cref="IAiProvider" />. Use <see cref="Register" /> to add a global provider.
/// </summary>
public static class AiProvider
{
    /// <summary>
    ///     The name-to-provider map.
    /// </summary>
    private static readonly List<IAiProvider> Providers = new();

    /// <summary>
    ///     Registers a new AI provider.
    /// </summary>
    /// <param name="provider">The provider to register.</param>
    public static void Register(IAiProvider provider)
    {
        Providers.Add(provider);
    }

    /// <summary>
    ///     Returns an AI provider by the optional model name.
    /// </summary>
    /// <param name="model">The name of the model to resolve. If empty, the default provider is returned.</param>
    /// <returns></returns>
    public static IAiProvider? GetProvider(string? model)
    {
        if (!string.IsNullOrEmpty(model))
            foreach (var provider in Providers)
                if (provider.SupportsModel(model))
                    return provider;

        return GetDefaultProvider();
    }

    /// <summary>
    ///     Returns the default AI provider. The default provider is the first registered provider.
    /// </summary>
    /// <returns>Returns the default AI provider.</returns>
    public static IAiProvider? GetDefaultProvider()
    {
        return Providers.FirstOrDefault();
    }

    /// <inheritdoc cref="IAiProvider.ChatAsync" />
    public static async Task<string?> ChatAsync(RuntimeContext context, AiChatRequest request)
    {
        // Gets the provider
        var provider = GetProvider(request.Model);
        if (provider is null)
            return null;

        return await provider.ChatAsync(context, request);
    }
}