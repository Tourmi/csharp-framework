namespace Tourmi.Framework.Extensions;

/// <summary>
/// Extensions for <see cref="MathF"/>
/// </summary>
public static class MathFExtensions
{
    extension(MathF)
    {
        /// <summary>
        /// Converts an angle in radians to degrees (0-360).
        /// </summary>
        public static float RadToDeg(float radianAngle)
            => radianAngle / MathF.Tau * 360;

        /// <summary>
        /// Converts an angle in degrees (0-360) to radians.
        /// </summary>
        public static float DegToRad(float degAngle)
            => degAngle / 360 * MathF.Tau;
    }
}
