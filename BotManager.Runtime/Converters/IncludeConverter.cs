using System.Text.Json.Serialization;
using BotManager.Runtime.Expressions;

namespace BotManager.Runtime.Converters;

/// <summary>
///     The <see cref="JsonConverter" /> for <see cref="Include" />.
/// </summary>
public sealed class IncludeConverter : StringConverterBase<Include>
{
    /// <inheritdoc />
    protected override Include From(string value)
    {
        return new Include(value);
    }

    /// <inheritdoc />
    protected override string To(Include value)
    {
        return value.FileName;
    }
}