namespace BotManager.Runtime.Attributes;

/// <summary>
///     Defines the return type of the expression.
/// </summary>
[AttributeUsage(AttributeTargets.Class)]
public class ExpressionReturnTypeAttribute : Attribute
{
    /// <summary>
    ///     Creates the return type attribute.
    /// </summary>
    /// <param name="type">The possible return type.</param>
    public ExpressionReturnTypeAttribute(Type type)
    {
        Type = type;
    }

    /// <summary>
    ///     Gets the possible return type for the expression.
    /// </summary>
    public Type Type { get; }
}