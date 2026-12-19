using System.Globalization;

namespace Tourmi.Framework.Colors;

/// <summary>
/// Represents a color in RGB space, with values usually between 0 and 1 for each of its components.
/// </summary>
public readonly record struct ColorRGB()
{
    /// <summary>
    /// The red component of the color
    /// </summary>
    public float Red { get; init; }

    /// <summary>
    /// The green component of the color
    /// </summary>
    public float Green { get; init; }

    /// <summary>
    /// The blue component of the color
    /// </summary>
    public float Blue { get; init; }

    /// <inheritdoc cref="ColorRGB"/>
    public ColorRGB(float red, float green, float blue) : this()
    {
        Red = red;
        Green = green;
        Blue = blue;
    }

    /// <summary>
    /// Returns the hex representation of the color, prefixed with a <c>#</c>
    /// </summary>
    public string ToHex()
    {
        return $"#{ComponentToHex(Red)}{ComponentToHex(Green)}{ComponentToHex(Blue)}";

        static string ComponentToHex(float component)
            => ((int)MathF.Round(component * 255).Clamp(0, 255)).ToString("X2", CultureInfo.InvariantCulture);
    }
}
