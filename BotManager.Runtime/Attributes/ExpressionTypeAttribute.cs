namespace BotManager.Runtime.Attributes;

/// <summary>
///     Defines the return type of the <see cref="IExpression" /> property.
/// </summary>
[AttributeUsage(AttributeTargets.Property)]
public class ExpressionTypeAttribute : Attribute
{
    /// <summary>
    ///     Creates the return type attribute.
    /// </summary>
    /// <param name="type">The possible return type.</param>
    public ExpressionTypeAttribute(Type type)
    {
        Type = type;
    }

    /// <summary>
    ///     Gets the possible return type for the expression property.
    /// </summary>
    public Type Type { get; }
}