namespace BotManager.Runtime.Attributes;

/// <summary>
/// Defines the return types of an expression.
/// </summary>
[AttributeUsage(AttributeTargets.Class)]
public class ExpressionReturnTypeAttribute : Attribute
{
    /// <summary>
    /// Gets the list of possible returns type for the expression.
    /// </summary>
    public Type[] Types { get; }

    /// <summary>
    /// Creates the return type attribute.
    /// </summary>
    /// <param name="types">The list of possible return types.</param>
    public ExpressionReturnTypeAttribute(params Type[] types)
    {
        Types = types;
    }
}