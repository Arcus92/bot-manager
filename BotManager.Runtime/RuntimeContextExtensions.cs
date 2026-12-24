namespace BotManager.Runtime;

/// <summary>
///     Extension methods for <see cref="RuntimeContext" /> to provide storage shortcuts.
/// </summary>
public static class RuntimeContextExtensions
{
    private const string FunctionStorageName = "functions.storage";

    /// <summary>
    ///     Returns the function storage from the current runtime.
    /// </summary>
    /// <param name="context">The current runtime context.</param>
    /// <returns>Returns the function storage.</returns>
    public static Storage<IExpression> Functions(this RuntimeContext context)
    {
        if (context.TryGet<Storage<IExpression>>(FunctionStorageName, out var functionStorage))
            return functionStorage;

        functionStorage = new Storage<IExpression>();
        context.Set(FunctionStorageName, functionStorage);
        return functionStorage;
    }
}