using System.Text.Json.Serialization;
using BotManager.Runtime.Attributes;
using BotManager.Runtime.Converters;

namespace BotManager.Runtime.Expressions;

/// <summary>
///     <para>
///         Writes a log message to the standard output.
///     </para>
///     <para>
///         Return type is <c>null</c>.
///     </para>
///     <example>
///         This JSON example writes an info message to the output and returns <c>null</c>:
///         <code>
/// { "$Info": "This is an info!" }
/// </code>
///     </example>
/// </summary>
[JsonConverter(typeof(InfoConverter))]
[Serializable]
public sealed class Info : IExpression
{
    /// <summary>
    ///     Empty constructor for serialization.
    /// </summary>
    public Info()
    {
    }

    /// <summary>
    ///     Creates an expression that logs the given <paramref name="message" /> in the standard output.
    /// </summary>
    /// <param name="message">The expression to resolve the log message.</param>
    public Info(IExpression? message)
    {
        Message = message;
    }

    /// <summary>
    ///     Gets and sets the expression to resolve the message to log as information.
    /// </summary>
    [JsonRootProperty]
    [ExpressionType(typeof(string))]
    public IExpression? Message { get; set; }

    /// <inheritdoc />
    public async Task<object?> ExecuteAsync(RuntimeContext context, Type? returnType)
    {
        var message = await context.ExecuteAsync<string>(Message);
        if (message is null)
            return null;

        context.Logger.Info("Runtime", message);

        return null;
    }
}