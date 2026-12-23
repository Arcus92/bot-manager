using System.Text.Json.Serialization;
using BotManager.Ai;
using BotManager.Ai.Expressions;
using BotManager.Ai.Models;
using BotManager.Runtime;
using BotManager.Runtime.Attributes;
using OpenAI.Chat;

namespace BotManager.OpenAi.Expressions;

/// <summary>
///     <para>
///         The OpenAI plugin will connect to the OpenAI api by using the <see cref="ApiKey" /> and allows you to run AI
///         expressions like <see cref="AiChat" />.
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
public sealed class OpenAiInit : IExpression, IAiProvider
{
    internal const string Tag = "OpenAI";

    /// <summary>
    ///     The OpenAI service
    /// </summary>
    private ChatClient? _service;

    /// <summary>
    ///     The name of the model.
    /// </summary>
    private string? _model;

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
        _model = await context.ExecuteAsync<string>(Model) ?? "gpt-4o";

        // Create the service
        _service = new ChatClient(_model, apiKey);

        // Register the plugin
        context.Set("openai.plugin", this);
        AiProvider.Register(this);

        return null;
    }

    #region IAiProvider

    /// <inheritdoc />
    public bool SupportsModel(string model)
    {
        return _model == model;
    }

    /// <inheritdoc />
    public async Task<string?> ChatAsync(RuntimeContext context, AiChatRequest request)
    {
        // Builds the messages
        var messageList = new List<ChatMessage>();

        context.Logger.Info(Tag, "Sending OpenAI chat request...");

        foreach (var message in request.Messages)
        {
            var text = await context.ExecuteAsync<string>(message.Text);
            if (string.IsNullOrEmpty(text))
                continue;

            switch (message.Role)
            {
                case AiChatMessageRole.System:
                    messageList.Add(new SystemChatMessage(text));
                    break;
                case AiChatMessageRole.User:
                    messageList.Add(new UserChatMessage(text));
                    break;
                case AiChatMessageRole.Assistant:
                    messageList.Add(new AssistantChatMessage(text));
                    break;
                case AiChatMessageRole.Tool:
                    messageList.Add(new ToolChatMessage(text));
                    break;
                default:
                    context.Logger.Error(Tag, $"Unknown chat message role '{message.Role}'!");
                    break;
            }
        }

        // Skips the response if no message were defined
        if (messageList.Count == 0) return null;


        // Fetches the result
        try
        {
            var response = await Service.CompleteChatAsync(messageList);

            var answer = response.Value.Content.First();
            return answer.Text;
        }
        catch (Exception ex)
        {
            context.Logger.Error(Tag, "OpenAI chat request failed!");
            context.Logger.Error(Tag, $"{ex.Message}: {ex}");
            return null;
        }
    }

    #endregion IAiProvider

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