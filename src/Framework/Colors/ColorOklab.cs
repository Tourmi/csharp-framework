namespace Tourmi.Framework.Colors;

/// <summary>
/// Represents a color in the Oklab color space.
/// </summary>
/// <seealso href="https://bottosson.github.io/posts/oklab/"/>
public readonly record struct ColorOklab()
{
    /// <summary>
    /// The luminance of the color.
    /// </summary>
    public float L { get; init; }

    /// <summary>
    /// The red/green level of the color. Negative is green, positive is red. Usually between -0.5 and +0.5.
    /// </summary>
    public float A { get; init; }

    /// <summary>
    /// The blue/yellow level of the color. Negative is blue, positive is yellow. Usually between -0.5 and +0.5.
    /// </summary>
    public float B { get; init; }

    /// <inheritdoc cref="ColorOklab"/>
    public ColorOklab(float l, float a, float b) : this()
    {
        L = l;
        A = a;
        B = b;
    }
}
