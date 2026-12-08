using System.Text.Json.Serialization;
using BotManager.Runtime;
using BotManager.Runtime.Attributes;
using OpenAI.Chat;

namespace BotManager.OpenAi.Expressions;

/// <summary>
///     <para>
///         The OpenAI plugin will connect to the OpenAI api by using the <see cref="ApiKey" /> and allows you to run AI
///         expressions like <see cref="OpenAiChat" />.
///     </para>
///     <para>
///         Return type is <c>null</c>.
///     </para>
///     <example>
///         This JSON example initials OpenAI and returns <c>null</c>:
///         <code>
/// { "$OpenAiInit": { "Model": "gpt-4o", "ApiKey": { "$Env": "OPENAI_API_KEY" } } }
/// </code>
///     </example>
/// </summary>
[Serializable]
public sealed class OpenAiInit : IExpression
{
    internal const string Tag = "OpenAI";

    /// <summary>
    ///     The OpenAI service
    /// </summary>
    private ChatClient? _service;

    /// <summary>
    ///     Gets the internal OpenAI service.
    /// </summary>
    [JsonIgnore]
    public ChatClient Service => _service ?? throw new InvalidOperationException("OpenAI service is not initialized.");

    /// <inheritdoc />
    public async Task<object?> ExecuteAsync(RuntimeContext context, Type? returnType)
    {
        context.Logger.Info(Tag, "Initialize OpenAI plugin...");

        // Read the api key
        var apiKey = await context.ExecuteAsync<string>(ApiKey);
        if (apiKey is null)
            throw new ArgumentException("ApiKey is null.");

        // Read the model name
        var model = await context.ExecuteAsync<string>(Model);
        if (model is null)
            model = "gpt-4o";

        // Create the service
        _service = new ChatClient(model, apiKey);

        // Register the plugin
        context.Set("openai.plugin", this);

        return null;
    }

    #region Config

    /// <summary>
    ///     Gets and sets the OpenAI api key.
    /// </summary>
    [ExpressionType(typeof(string))]
    public IExpression? ApiKey { get; set; }

    /// <summary>
    ///     Gets and sets the AI model name. If not defined, "gpt-4o" is used.
    /// </summary>
    [ExpressionType(typeof(string))]
    public IExpression? Model { get; set; }

    #endregion Config
}