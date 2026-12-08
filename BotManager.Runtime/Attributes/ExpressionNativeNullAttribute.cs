namespace BotManager.Runtime.Attributes;

/// <summary>
///     Marks the <see cref="IExpression" /> as native <c>null</c> value.
/// </summary>
[AttributeUsage(AttributeTargets.Class)]
public class ExpressionNativeNullAttribute : Attribute
{
}