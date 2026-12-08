using System.Text.Json.Serialization;
using BotManager.Runtime.Expressions;

namespace BotManager.Runtime.Converters;

/// <summary>
///     The <see cref="JsonConverter" /> for <see cref="Call" />.
/// </summary>
public sealed class CallConverter : StringConverterBase<Call>
{
    /// <inheritdoc />
    protected override Call From(string value)
    {
        return new Call(value);
    }

    /// <inheritdoc />
    protected override string To(Call value)
    {
        return value.Name;
    }
}