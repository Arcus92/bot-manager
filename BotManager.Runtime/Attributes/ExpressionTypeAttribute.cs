namespace BotManager.Runtime.Attributes;

/// <summary>
/// Defines the return types of an <see cref="IExpression"/> property.
/// </summary>
[AttributeUsage(AttributeTargets.Property)]
public class ExpressionTypeAttribute : Attribute
{
    /// <summary>
    /// Gets the list of possible returns type for the expression property.
    /// </summary>
    public Type[] Types { get; }

    /// <summary>
    /// Creates the return type attribute.
    /// </summary>
    /// <param name="types">The list of possible return types.</param>
    public ExpressionTypeAttribute(params Type[] types)
    {
        Types = types;
    }
}