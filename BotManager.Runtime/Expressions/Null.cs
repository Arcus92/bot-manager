using System.Text.Json.Serialization;
using BotManager.Runtime.Attributes;
using BotManager.Runtime.Converters;

namespace BotManager.Runtime.Expressions;

/// <summary>
///     <para>
///         A static <c>null</c> value.
///     </para>
///     <para>
///         Return type is <see cref="object" />.
///     </para>
///     <example>
///         This json example returns <c>null</c>:
///         <code>
/// null
/// </code>
///     </example>
/// </summary>
[ExpressionNativeNull]
[JsonConverter(typeof(NullConverter))]
[Serializable]
public sealed class Null : IExpression
{
    /// <summary>
    ///     Empty constructor.
    /// </summary>
    public Null()
    {
    }

    /// <inheritdoc />
    public Task<object?> ExecuteAsync(RuntimeContext context, Type? returnType)
    {
        return Task.FromResult<object?>(null);
    }
}