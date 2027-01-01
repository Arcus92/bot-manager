using BotManager.Runtime.Attributes;
using BotManager.Runtime.Utils;

namespace BotManager.Runtime.Expressions;

/// <summary>
///     <para>
///         Returns a boolean value if <see cref="A" /> and <see cref="B" /> are equal.
///     </para>
///     <para>
///         Returns type os <see cref="bool" />.
///     </para>
///     <example>
///         This JSON example returns <c>true</c>:
///         <code>
/// { "$Equals": { "A": 10, "B": 10 } }
/// </code>
///         This JSON example returns <c>false</c>:
///         <code>
/// { "$Equals": { "A": 10, "B": 100 } }
/// </code>
///     </example>
/// </summary>
[ExpressionReturnType(typeof(bool))]
[ExpressionDisplayText($"{{{nameof(A)}}} == {{{nameof(B)}}}")]
[Serializable]
public sealed class Equals : IExpression
{
    /// <summary>
    ///     Gets the first value.
    /// </summary>
    public IExpression? A { get; set; }

    /// <summary>
    ///     Gets the second value.
    /// </summary>
    public IExpression? B { get; set; }

    /// <summary>
    ///     Gets if casing should be ignored while comparing strings.
    /// </summary>
    public IExpression? IgnoreCase { get; set; }

    /// <inheritdoc />
    public async Task<object?> ExecuteAsync(RuntimeContext context, Type? returnType)
    {
        var a = await context.ExecuteAsync<object?>(A);
        var b = await context.ExecuteAsync<object?>(B);
        var ignoreCase = await context.ExecuteAsync<bool?>(IgnoreCase) ?? false;

        return ValueComparer.Equals(a, b, ignoreCase);
    }
}