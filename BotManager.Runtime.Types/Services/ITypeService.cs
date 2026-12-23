namespace BotManager.Runtime.Types.Services;

/// <summary>
///     The type service resolved all expression type information from all loaded assemblies.
/// </summary>
public interface ITypeService
{
    /// <summary>
    ///     Gets all registered types.
    /// </summary>
    IEnumerable<TypeInfo> TypeDefinitions();
}