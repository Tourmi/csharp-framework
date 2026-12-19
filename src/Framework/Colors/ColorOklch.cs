namespace Tourmi.Framework.Colors;

/// <summary>
/// Represents a color in the Oklab color space, using polar coordinates.
/// </summary>
/// <seealso href="https://bottosson.github.io/posts/oklab/"/>
public readonly record struct ColorOklch()
{
    /// <summary>
    /// The luminance of the color, from 0 to 1.
    /// </summary>
    public float L { get; init; }

    /// <summary>
    /// The chromacity of the color (ie: saturation). 0 is Achromatic, does not usually go above 0.5.
    /// </summary>
    public float C { get; init; }

    /// <summary>
    /// The hue of the color in radians.
    /// </summary>
    public float H { get; init; }

    /// <inheritdoc cref="ColorOklch"/>
    public ColorOklch(float l, float c, float h) : this()
    {
        L = l;
        C = c;
        H = h;
    }
}
