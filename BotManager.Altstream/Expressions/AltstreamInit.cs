using System.Text.Json.Serialization;
using AltStreamLib.Api;
using AltStreamLib.Api.Models.v2;
using BotManager.Runtime;
using BotManager.Runtime.Attributes;

namespace BotManager.Altstream.Expressions;

/// <summary>
///     <para>
///         The Altstream plugin will connect to the Altstream api using the given <see cref="Token" />.
///     </para>
///     <para>
///         Return type is <c>null</c>.
///     </para>
///     <example>
///         This JSON example initials Altstream and returns <c>null</c>:
///         <code>
/// { "$AltstreamInit": { "Token": { "$Env": "ALTSTREAM_TOKEN" } } }
/// </code>
///     </example>
/// </summary>
[Serializable]
public sealed class AltstreamInit : IExpression
{
    /// <summary>
    ///     The Altstream api client.
    /// </summary>
    private ApiClient? _client;

    /// <summary>
    ///     The bot bearer and user information for the current <see cref="Token" />.
    /// </summary>
    private Bearer? _bearer;

    #region Config

    /// <summary>
    ///     Gets and sets the Allstream API key.
    /// </summary>
    [ExpressionType(typeof(string))]
    public IExpression? Token { get; set; }

    /// <summary>
    ///     Gets the Allstream API client interface.
    /// </summary>
    [JsonIgnore]
    public ApiClient Client => _client ?? throw new InvalidOperationException("Client is null.");

    /// <summary>
    ///     Gets the current bot name of the client session.
    /// </summary>
    [JsonIgnore]
    public string? BotName => _bearer?.BotName;

    #endregion Config

    /// <inheritdoc />
    public async Task<object?> ExecuteAsync(RuntimeContext context, Type? returnType)
    {
        context.Logger.Info(AltstreamPlugin.Tag, "Initialize Altstream plugin...");

        // Read the token
        var token = await context.ExecuteAsync<string>(Token);
        if (token is null)
            throw new ArgumentException("Token is null.");

        _client = new ApiClient(token);
        _bearer = await _client.GetTokenBearerAsync(token);

        // Register the plugin
        context.Set("altstream.plugin", this);

        return null;
    }
}