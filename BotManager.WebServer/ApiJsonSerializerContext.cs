using System.Reflection;
using System.Text.Json.Serialization;
using BotManager.Runtime;

namespace BotManager.WebServer;

[JsonSourceGenerationOptions(
    PropertyNameCaseInsensitive = true,
    UseStringEnumConverter = true,
    NumberHandling = JsonNumberHandling.AllowReadingFromString
)]
[JsonSerializable(typeof(TypeInfo))]
[JsonSerializable(typeof(IEnumerable<TypeInfo>))]
[JsonSerializable(typeof(IExpression))]
internal partial class ApiJsonSerializerContext : JsonSerializerContext
{
}