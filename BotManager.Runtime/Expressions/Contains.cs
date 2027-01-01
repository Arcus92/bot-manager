using BotManager.Runtime.Utils;

namespace BotManager.Runtime.Expressions;

/// <summary>
///     <para>
///         Returns a boolean value if <see cref="In" /> contains <see cref="Value" />.
///     </para>
///     <para>
///         Returns type os <see cref="bool" />.
///     </para>
///     <example>
///         This JSON example returns <c>true</c>:
///         <code>
/// { "$Contains": { "Value": "test", "In": "This is a test" } }
/// </code>
///         <code>
/// { "$Contains": { "Value": 10, "In": [1, 10, 100] } }
/// </code>
///         This JSON example returns <c>false</c>:
///         <code>
/// { "$Equals": { "Value": "Test", "In": "This is a test" } }
/// </code>
///         <code>
/// { "$Contains": { "Value": 20, "In": [1, 10, 100] } }
/// </code>
///     </example>
/// </summary>
[Serializable]
public sealed class Contains : IExpression
{
    /// <summary>
    ///     Gets the value to search for.
    /// </summary>
    public IExpression? Value { get; set; }

    /// <summary>
    ///     Gets the text or list to search in.
    /// </summary>
    public IExpression? In { get; set; }

    /// <summary>
    ///     Gets if casing should be ignored while comparing strings.
    /// </summary>
    public IExpression? IgnoreCase { get; set; }

    /// <inheritdoc />
    public async Task<object?> ExecuteAsync(RuntimeContext context, Type? returnType)
    {
        var value = await context.ExecuteAsync<object?>(Value);
        var listOrText = await context.ExecuteAsync<object?>(In);
        var ignoreCase = await context.ExecuteAsync<bool?>(IgnoreCase) ?? false;

        // Null will always return false
        if (value is null || listOrText is null) return false;

        switch (listOrText)
        {
            // Checks if at least one item of the list matches the value.
            case object[] list:
            {
                foreach (var item in list)
                    if (ValueComparer.Equals(value, item, ignoreCase))
                        return true;

                return false;
            }

            // Checks if the value is contained in the text. 
            case string text:
            {
                var stringComparison = ValueComparer.GetStringComparison(ignoreCase);

                var valueText = value.ToString();
                if (valueText is null) return false;
                return text.Contains(valueText, stringComparison);
            }

            // Unknown type: return false
            default:
                return false;
        }
    }
}