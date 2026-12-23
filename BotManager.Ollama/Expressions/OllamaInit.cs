using System.Text.Json.Serialization;
using BotManager.Ai;
using BotManager.Ai.Expressions;
using BotManager.Ai.Models;
using BotManager.Runtime;
using BotManager.Runtime.Attributes;
using OllamaSharp;
using OllamaSharp.Models.Chat;

namespace BotManager.Ollama.Expressions;

/// <summary>
///     <para>
///         The Ollama plugin will connect to an Ollama server by using the <see cref="Uri" /> and allows you to run AI
///         expressions like <see cref="AiChat" />.
///     </para>
///     <para>
///         Return type is <c>null</c>.
///     </para>
///     <example>
///         This JSON example initials Ollama and returns <c>null</c>:
///         <code>
/// { "$OllamaInit": { "Model": "gpt-4o", "Uri": "http://localhost:11434" }
/// </code>
///     </example>
/// </summary>
[Serializable]
public sealed class OllamaInit : IExpression, IAiProvider
{
    internal const string Tag = "Ollama";

    /// <summary>
    ///     The Ollama API service
    /// </summary>
    private OllamaApiClient? _service;

    /// <summary>
    ///     The name of the model.
    /// </summary>
    private string? _model;

    /// <summary>
    ///     Gets the internal Ollama API service.
    /// </summary>
    [JsonIgnore]
    public OllamaApiClient Service =>
        _service ?? throw new InvalidOperationException("Ollama service is not initialized.");

    /// <inheritdoc />
    public async Task<object?> ExecuteAsync(RuntimeContext context, Type? returnType)
    {
        context.Logger.Info(Tag, "Initialize Ollama plugin...");

        // Read the api key
        var uri = await context.ExecuteAsync<string>(Uri);
        if (uri is null)
            throw new ArgumentException("Uri is null.");

        // Read the model name
        _model = await context.ExecuteAsync<string>(Model);
        if (_model is null)
            throw new ArgumentException("Model is null.");

        // Create the service
        _service = new OllamaApiClient(uri, _model);

        // Register the plugin
        context.Set("ollama.plugin", this);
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
        var messages = new List<Message>();

        context.Logger.Info(Tag, "Sending Ollama chat request...");

        foreach (var message in request.Messages)
        {
            var text = await context.ExecuteAsync<string>(message.Text);
            if (string.IsNullOrEmpty(text))
                continue;

            ChatRole role;
            switch (message.Role)
            {
                case AiChatMessageRole.System:
                    role = ChatRole.System;
                    break;
                case AiChatMessageRole.User:
                    role = ChatRole.User;
                    break;
                case AiChatMessageRole.Assistant:
                    role = ChatRole.Assistant;
                    break;
                case AiChatMessageRole.Tool:
                    role = ChatRole.Tool;
                    break;
                default:
                    context.Logger.Error(Tag, $"Unknown chat message role '{message.Role}'!");
                    continue;
            }

            messages.Add(new Message
            {
                Content = text,
                Role = role
            });
        }

        // Skips the response if no message were defined
        if (messages.Count == 0) return null;


        // Fetches the result
        try
        {
            var response = await Service.ChatAsync(new ChatRequest
            {
                Messages = messages
            }).StreamToEndAsync();

            return response?.Message.Content;
        }
        catch (Exception ex)
        {
            context.Logger.Error(Tag, "Ollama chat request failed!");
            context.Logger.Error(Tag, $"{ex.Message}: {ex}");
            return null;
        }
    }

    #endregion IAiProvider

    #region Config

    /// <summary>
    ///     Gets and sets the Ollama service URI.
    /// </summary>
    [ExpressionType(typeof(string))]
    public IExpression? Uri { get; set; }

    /// <summary>
    ///     Gets and sets the AI model name.
    /// </summary>
    [ExpressionType(typeof(string))]
    public IExpression? Model { get; set; }

    #endregion Config
}