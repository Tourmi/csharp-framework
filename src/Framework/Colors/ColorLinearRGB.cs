namespace Tourmi.Framework.Colors;

/// <summary>
/// Represents a color in RGB space, now linear. Used for conversion between color spaces.
/// </summary>
public readonly record struct ColorLinearRGB()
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

    /// <inheritdoc cref="ColorLinearRGB"/>
    public ColorLinearRGB(float red, float green, float blue) : this()
    {
        Red = red;
        Green = green;
        Blue = blue;
    }
}
