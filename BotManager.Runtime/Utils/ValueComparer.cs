namespace BotManager.Runtime.Utils;

/// <summary>
///     An internal helper class to compare values.
/// </summary>
internal static class ValueComparer
{
    /// <summary>
    ///     Compares two values and returns <c>true</c> if they are equal.
    /// </summary>
    /// <param name="a">The first value.</param>
    /// <param name="b">The second value.</param>
    /// <param name="ignoreCase">If set, the string casing doesn't need to match exactly.</param>
    /// <returns>Returns <c>true</c>, if both values are equal.</returns>
    public static bool Equals(object? a, object? b, bool ignoreCase = false)
    {
        // Special string handling
        if (a is string strA && b is string strB) return strA.Equals(strB, GetStringComparison(ignoreCase));

        return object.Equals(a, b);
    }

    /// <summary>
    ///     Returns the <see cref="StringComparison" /> based on the parameters.
    /// </summary>
    /// <param name="ignoreCase">If set, the string casing doesn't need to match exactly.</param>
    /// <returns>Returns the string comparison mode.</returns>
    public static StringComparison GetStringComparison(bool ignoreCase = false)
    {
        return ignoreCase ? StringComparison.InvariantCultureIgnoreCase : StringComparison.InvariantCulture;
    }
}