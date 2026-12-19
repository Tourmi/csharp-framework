namespace Tourmi.Framework.Colors;

/// <summary>
/// Extension methods for all colors, mostly containing conversion methods.
/// </summary>
public static class ColorExtensions
{
    extension(ColorRGB)
    {
        /// <summary>
        /// The color Black
        /// </summary>
        public static ColorRGB Black => new(0f, 0f, 0f);

        /// <summary>
        /// The color Red
        /// </summary>
        public static ColorRGB Red => new(1f, 0f, 0f);

        /// <summary>
        /// The color Yellow
        /// </summary>
        public static ColorRGB Yellow => new(1f, 1f, 0f);

        /// <summary>
        /// The color Magenta
        /// </summary>
        public static ColorRGB Magenta => new(1f, 0f, 1f);

        /// <summary>
        /// The color Green
        /// </summary>
        public static ColorRGB Green => new(0f, 1f, 0f);

        /// <summary>
        /// The color Cyan
        /// </summary>
        public static ColorRGB Cyan => new(0f, 1f, 1f);

        /// <summary>
        /// The color Blue
        /// </summary>
        public static ColorRGB Blue => new(0f, 0f, 1f);

        /// <summary>
        /// The color White
        /// </summary>
        public static ColorRGB White => new(1f, 1f, 1f);
    }

    extension(ColorRGB color)
    {
        /// <summary>
        /// Converts this <paramref name="color"/> to <see cref="ColorLinearRGB"/>.
        /// </summary>
        public ColorLinearRGB ToLinearRGB()
        {
            return new ColorLinearRGB(
                LinearComponent(color.Red),
                LinearComponent(color.Green),
                LinearComponent(color.Blue));

            static float LinearComponent(float component)
            {
                if (component >= 0.04045)
                {
                    return MathF.Pow((component + 0.055f) / 1.055f, 2.4f);
                }

                return component / 12.92f;
            }
        }

        /// <summary>
        /// Converts this <paramref name="color"/> to <see cref="ColorOklab"/>.
        /// </summary>
        public ColorOklab ToOklab() => color.ToLinearRGB().ToOklab();

        /// <summary>
        /// Converts this <paramref name="color"/> to <see cref="ColorOklch"/>.
        /// </summary>
        public ColorOklch ToOklch() => color.ToOklab().ToOklch();
    }

    extension(ColorLinearRGB color)
    {
        /// <summary>
        /// Converts this <paramref name="color"/> to <see cref="ColorRGB"/>.
        /// </summary>
        public ColorRGB ToRGB()
        {
            return new ColorRGB(
                InverseLinearComponent(color.Red),
                InverseLinearComponent(color.Green),
                InverseLinearComponent(color.Blue));

            static float InverseLinearComponent(float component)
            {
                if (component >= 0.0031308)
                {
                    return 1.055f * MathF.Pow(component, 1.0f / 2.4f) - 0.055f;
                }

                return 12.92f * component;
            }
        }

        /// <summary>
        /// Converts this <paramref name="color"/> to <see cref="ColorOklab"/>.
        /// </summary>
        public ColorOklab ToOklab()
        {
            var l = 0.4122214708f * color.Red + 0.5363325363f * color.Green + 0.0514459929f * color.Blue;
            var m = 0.2119034982f * color.Red + 0.6806995451f * color.Green + 0.1073969566f * color.Blue;
            var s = 0.0883024619f * color.Red + 0.2817188376f * color.Green + 0.6299787005f * color.Blue;

            l = MathF.Cbrt(l);
            m = MathF.Cbrt(m);
            s = MathF.Cbrt(s);

            var l2 = 0.2104542553f * l + 0.7936177850f * m - 0.0040720468f * s;
            var m2 = 1.9779984951f * l - 2.4285922050f * m + 0.4505937099f * s;
            var s2 = 0.0259040371f * l + 0.7827717662f * m - 0.8086757660f * s;

            return new(l2, m2, s2);
        }

        /// <summary>
        /// Converts this <paramref name="color"/> to <see cref="ColorOklch"/>.
        /// </summary>
        public ColorOklch ToOklch() => color.ToOklab().ToOklch();
    }

    extension(ColorOklab color)
    {
        /// <summary>
        /// Converts this <paramref name="color"/> to <see cref="ColorLinearRGB"/>.
        /// </summary>
        public ColorLinearRGB ToLinearRGB()
        {
            var l = color.L + 0.3963377774f * color.A + 0.2158037573f * color.B;
            var m = color.L - 0.1055613458f * color.A - 0.0638541728f * color.B;
            var s = color.L - 0.0894841775f * color.A - 1.2914855480f * color.B;

            l = l * l * l;
            m = m * m * m;
            s = s * s * s;

            var l2 = +4.0767416621f * l - 3.3077115913f * m + 0.2309699292f * s;
            var m2 = -1.2684380046f * l + 2.6097574011f * m - 0.3413193965f * s;
            var s2 = -0.0041960863f * l - 0.7034186147f * m + 1.7076147010f * s;

            return new(l2, m2, s2);
        }

        /// <summary>
        /// Converts this <paramref name="color"/> to <see cref="ColorOklch"/>.
        /// </summary>
        public ColorOklch ToOklch()
            => new(
                color.L,
                MathF.Sqrt((color.A * color.A) + (color.B * color.B)),
                MathF.Atan2(color.B, color.A));

        /// <summary>
        /// Converts this <paramref name="color"/> to <see cref="ColorRGB"/>.
        /// </summary>
        public ColorRGB ToRGB() => color.ToLinearRGB().ToRGB();
    }

    extension(ColorOklch color)
    {
        /// <summary>
        /// Converts this <paramref name="color"/> to <see cref="ColorOklab"/>.
        /// </summary>
        public ColorOklab ToOklab()
        {
            var (hsin, hcos) = MathF.SinCos(color.H);

            return new(color.L, a: color.C * hcos, b: color.C * hsin);
        }

        /// <summary>
        /// Converts this <paramref name="color"/> to <see cref="ColorLinearRGB"/>.
        /// </summary>
        public ColorLinearRGB ToLinearRGB() => color.ToOklab().ToLinearRGB();

        /// <summary>
        /// Converts this <paramref name="color"/> to <see cref="ColorRGB"/>.
        /// </summary>
        public ColorRGB ToRGB() => color.ToLinearRGB().ToRGB();
    }
}
