using System.Text.Json.Serialization;
using BotManager.Runtime.Expressions;

namespace BotManager.Runtime.Converters;

/// <summary>
///     The <see cref="JsonConverter" /> for <see cref="Async" />.
/// </summary>
public sealed class AsyncConverter : ExpressionConverterBase<Async>
{
    /// <inheritdoc />
    protected override Async From(IExpression? value)
    {
        return new Async(value);
    }

    /// <inheritdoc />
    protected override IExpression? To(Async value)
    {
        return value.Expression;
    }
}