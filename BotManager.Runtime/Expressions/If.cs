using BotManager.Runtime.Attributes;

namespace BotManager.Runtime.Expressions;

/// <summary>
///     <para>
///         Executes the <see cref="Then" /> expression if <see cref="Condition" /> returns <c>true</c>.
///         Otherwise <see cref="Else" /> is executed.
///     </para>
///     <para>
///         Returns the value of the executed branch.
///     </para>
///     <example>
///         This JSON example returns <c>10</c>:
///         <code>
/// { "$If": { "Condition": true, "Then": 10, "Else": 20 } }
/// </code>
///         This JSON example returns <c>20</c>:
///         <code>
/// { "$If": { "Condition": false, "Then": 10, "Else": 20 } }
/// </code>
///     </example>
/// </summary>
[ExpressionDisplayText($"If {{{nameof(Condition)}}}")]
[Serializable]
public sealed class If : IExpression
{
    /// <summary>
    ///     Gets and sets the condition to check.
    /// </summary>
    [ExpressionType(typeof(bool))]
    public IExpression? Condition { get; set; }

    /// <summary>
    ///     Gets and sets the operation if the condition is true.
    /// </summary>
    public IExpression? Then { get; set; }

    /// <summary>
    ///     Gets and sets the operation if the condition is false.
    /// </summary>
    public IExpression? Else { get; set; }

    /// <inheritdoc />
    public async Task<object?> ExecuteAsync(RuntimeContext context, Type? returnType)
    {
        var condition = await context.ExecuteAsync<bool>(Condition);
        if (condition)
            return await context.ExecuteAsync(Then, returnType);
        return await context.ExecuteAsync(Else, returnType);
    }
}