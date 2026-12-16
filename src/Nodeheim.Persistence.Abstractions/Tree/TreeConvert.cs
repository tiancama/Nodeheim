using System.Globalization;

namespace Nodeheim.Persistence;

/// <summary>
/// Provides conversions between values and .NET values, one pair per value kind.
/// </summary>
public static class TreeConvert
{
    /// <summary>
    /// Converts a number to a value.
    /// </summary>
    /// <param name="number">The number.</param>
    /// <returns>The number in the shortest form that reads back as the same number.</returns>
    public static string ToValue(double number) =>
        number == 0 ? "0" : number.ToString(CultureInfo.InvariantCulture);

    /// <summary>
    /// Converts a GUID to a value.
    /// </summary>
    /// <param name="guid">The GUID.</param>
    /// <returns>The GUID as 32 lowercase hexadecimal digits in groups separated by hyphens.</returns>
    public static string ToValue(Guid guid) => guid.ToString("D").ToLowerInvariant();

    /// <summary>
    /// Tries to convert a value to a number.
    /// </summary>
    /// <param name="value">The value to convert; can be <see langword="null"/>.</param>
    /// <param name="number">
    /// When this method returns, contains the number if the conversion succeeded, or zero if it failed.
    /// </param>
    /// <returns>
    /// <see langword="true"/> if
    /// <see cref="double.TryParse(string, NumberStyles, IFormatProvider, out double)"/> with
    /// <see cref="NumberStyles.Float"/> and <see cref="CultureInfo.InvariantCulture"/> accepts
    /// <paramref name="value"/>; otherwise, <see langword="false"/>.
    /// </returns>
    public static bool TryToNumber(string? value, out double number) =>
        double.TryParse(value, NumberStyles.Float, CultureInfo.InvariantCulture, out number);

    /// <summary>
    /// Tries to convert a value to a GUID.
    /// </summary>
    /// <param name="value">The value to convert; can be <see langword="null"/>.</param>
    /// <param name="guid">
    /// When this method returns, contains the GUID if the conversion succeeded, or <see cref="Guid.Empty"/> if it
    /// failed.
    /// </param>
    /// <returns>
    /// <see langword="true"/> if <see cref="Guid.TryParse(string, out Guid)"/> accepts <paramref name="value"/>;
    /// otherwise, <see langword="false"/>.
    /// </returns>
    public static bool TryToGuid(string? value, out Guid guid) => Guid.TryParse(value, out guid);
}
