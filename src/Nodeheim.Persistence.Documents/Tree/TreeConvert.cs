using System.Globalization;

namespace Nodeheim.Persistence.Documents;

/// <summary>
/// Provides conversions between values of a document tree and .NET types.
/// </summary>
public static class TreeConvert
{
    /// <summary>
    /// Converts a number to its value in a document.
    /// </summary>
    /// <param name="number">The number.</param>
    /// <returns>The number in the shortest form that reads back as the same value.</returns>
    public static string ToValue(double number) =>
        number == 0 ? "0" : number.ToString(CultureInfo.InvariantCulture);

    /// <summary>
    /// Converts a GUID to its value in a document.
    /// </summary>
    /// <param name="guid">The GUID.</param>
    /// <returns>The GUID in format D with lowercase letters.</returns>
    public static string ToValue(Guid guid) => guid.ToString("D").ToLowerInvariant();

    /// <summary>
    /// Tries to convert a value in a document to a number.
    /// </summary>
    /// <param name="value">The value to convert.</param>
    /// <param name="number">The number if <paramref name="value"/> is valid; otherwise, zero.</param>
    /// <returns>
    /// <see langword="true"/> if <paramref name="value"/> is a valid number; otherwise, <see langword="false"/>.
    /// </returns>
    public static bool TryToNumber(string? value, out double number) =>
        double.TryParse(value, NumberStyles.Float, CultureInfo.InvariantCulture, out number);

    /// <summary>
    /// Tries to convert a value in a document to a GUID.
    /// </summary>
    /// <param name="value">The value to convert.</param>
    /// <param name="guid">
    /// The GUID if <paramref name="value"/> is valid; otherwise, <see cref="Guid.Empty"/>.
    /// </param>
    /// <returns>
    /// <see langword="true"/> if <paramref name="value"/> is a valid GUID; otherwise, <see langword="false"/>.
    /// </returns>
    public static bool TryToGuid(string? value, out Guid guid) => Guid.TryParse(value, out guid);
}
