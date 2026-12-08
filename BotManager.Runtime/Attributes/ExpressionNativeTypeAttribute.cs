namespace BotManager.Runtime.Attributes;

/// <summary>
///     Links an <see cref="IExpression" /> with a native .NET type.
/// </summary>
[AttributeUsage(AttributeTargets.Class)]
public class ExpressionNativeTypeAttribute : Attribute
{
    /// <summary>
    ///     Creates the native type attribute.
    /// </summary>
    /// <param name="type">The .NET type that is represented by this expression.</param>
    public ExpressionNativeTypeAttribute(Type type)
    {
        Type = type;
    }

    /// <summary>
    ///     Gets the native type of this expression.
    /// </summary>
    public Type Type { get; }
}