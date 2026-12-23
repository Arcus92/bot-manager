namespace BotManager.Runtime.Attributes;

/// <summary>
///     Defines a display text for an <see cref="IExpression" /> as format string with access to its properties.
/// </summary>
[AttributeUsage(AttributeTargets.Class)]
public class ExpressionDisplayTextAttribute : Attribute
{
    /// <summary>
    ///     Creates the display text attribute.
    /// </summary>
    /// <param name="displayText">The display text format string.</param>
    public ExpressionDisplayTextAttribute(string displayText)
    {
        DisplayText = displayText;
    }

    /// <summary>
    ///     Gets the display text format string.
    /// </summary>
    public string DisplayText { get; }
}