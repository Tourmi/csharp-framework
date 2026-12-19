namespace Tourmi.Framework.Colors;

[TestFixture(TestOf = typeof(ColorExtensions))]
internal class ColorExtensionsTests
{
    private const float Epsilon = 0.03125f;

    [Test]
    [TestCase(0f, 0f, 0f, 0f, 0f, 0f)]
    [TestCase(1f, 1f, 1f, 1f, 1f, 1f)]
    [TestCase(0.03f, 0.2f, 0.9f, 0.0023219814f, 0.033104762f, 0.78741235f)]
    public void RGBToLinearRGB(float actualRed, float actualGreen, float actualBlue, float expectedRed, float expectedGreen, float expectedBlue)
    {
        var color = ColorExtensions.ToLinearRGB(new ColorRGB(actualRed, actualGreen, actualBlue));

        Assert.Multiple(() =>
        {
            Assert.That(color.Red, Is.EqualTo(expectedRed).Within(1).Ulps);
            Assert.That(color.Green, Is.EqualTo(expectedGreen).Within(1).Ulps);
            Assert.That(color.Blue, Is.EqualTo(expectedBlue).Within(1).Ulps);
        });
    }

    [Test]
    [TestCase(0f, 0f, 0f, 0f, 0f, 0f)]
    [TestCase(1f, 1f, 1f, 1f, 0f, 0f)]
    [TestCase(0.03f, 0.2f, 0.9f, 0.457f, -0.025f, -0.263f)]
    [TestCase(1f, 0f, 0f, 0.628f, 0.225f, 0.126f)]
    [TestCase(0f, 1f, 0f, 0.864f, -0.236f, 0.179f)]
    [TestCase(0f, 0f, 1f, 0.45f, -0.034f, -0.314f)]
    public void RGBToOklab(float actualRed, float actualGreen, float actualBlue, float expectedLuminance, float expectedA, float expectedB)
    {
        var color = ColorExtensions.ToOklab(new ColorRGB(actualRed, actualGreen, actualBlue));

        Assert.Multiple(() =>
        {
            Assert.That(color.L, Is.EqualTo(expectedLuminance).Within(Epsilon));
            Assert.That(color.A, Is.EqualTo(expectedA).Within(Epsilon));
            Assert.That(color.B, Is.EqualTo(expectedB).Within(Epsilon));
        });
    }

    [Test]
    [TestCase(0f, 0f, 0f, 0f, 0f, float.NaN)]
    [TestCase(1f, 1f, 1f, 1f, 0f, float.NaN)]
    [TestCase(0.03f, 0.2f, 0.9f, 0.45624876f, 0.263f, 4.617f)]
    [TestCase(1f, 0f, 0f, 0.628f, 0.258f, 0.51f)]
    [TestCase(0f, 1f, 0f, 0.864f, 0.295f, 2.487f)]
    [TestCase(0f, 0f, 1f, 0.45f, 0.313f, 4.609f)]
    public void RGBToOklch(float actualRed, float actualGreen, float actualBlue, float expectedLuminance, float expectedChroma, float expectedHue)
    {
        var color = ColorExtensions.ToOklch(new ColorRGB(actualRed, actualGreen, actualBlue));

        Assert.Multiple(() =>
        {
            Assert.That(color.L, Is.EqualTo(expectedLuminance).Within(Epsilon));
            Assert.That(color.C, Is.EqualTo(expectedChroma).Within(Epsilon));
            if (!float.IsNaN(expectedHue))
            {
                Assert.That(color.H.Modulo(MathF.Tau), Is.EqualTo(expectedHue).Within(Epsilon));
            }
        });
    }

    [Test]
    [TestCase(0f, 0f, 0f, 0f, 0f, 0f)]
    [TestCase(1f, 1f, 1f, 1f, 1f, 1f)]
    [TestCase(0.0023219814f, 0.033104762f, 0.78741235f, 0.03f, 0.2f, 0.9f)]
    public void LinearRGBToRGB(float actualRed, float actualGreen, float actualBlue, float expectedRed, float expectedGreen, float expectedBlue)
    {
        var color = ColorExtensions.ToRGB(new ColorLinearRGB(actualRed, actualGreen, actualBlue));

        Assert.Multiple(() =>
        {
            Assert.That(color.Red, Is.EqualTo(expectedRed).Within(1).Ulps);
            Assert.That(color.Green, Is.EqualTo(expectedGreen).Within(1).Ulps);
            Assert.That(color.Blue, Is.EqualTo(expectedBlue).Within(1).Ulps);
        });
    }

    [Test]
    [TestCase(0f, 0f, 0f, 0f, 0f, 0f)]
    [TestCase(1f, 1f, 1f, 1f, 0f, 0f)]
    [TestCase(0.0023219814f, 0.033104762f, 0.78741235f, 0.457f, -0.025f, -0.263f)]
    [TestCase(1f, 0f, 0f, 0.628f, 0.225f, 0.126f)]
    [TestCase(0f, 1f, 0f, 0.864f, -0.236f, 0.179f)]
    [TestCase(0f, 0f, 1f, 0.45f, -0.034f, -0.314f)]
    public void LinearRGBToOklab(float actualRed, float actualGreen, float actualBlue, float expectedLuminance, float expectedA, float expectedB)
    {
        var color = ColorExtensions.ToOklab(new ColorLinearRGB(actualRed, actualGreen, actualBlue));

        Assert.Multiple(() =>
        {
            Assert.That(color.L, Is.EqualTo(expectedLuminance).Within(Epsilon));
            Assert.That(color.A, Is.EqualTo(expectedA).Within(Epsilon));
            Assert.That(color.B, Is.EqualTo(expectedB).Within(Epsilon));
        });
    }

    [Test]
    [TestCase(0f, 0f, 0f, 0f, 0f, float.NaN)]
    [TestCase(1f, 1f, 1f, 1f, 0f, float.NaN)]
    [TestCase(0.0023219814f, 0.033104762f, 0.78741235f, 0.45624876f, 0.263f, 4.617f)]
    [TestCase(1f, 0f, 0f, 0.628f, 0.258f, 0.51f)]
    [TestCase(0f, 1f, 0f, 0.864f, 0.295f, 2.487f)]
    [TestCase(0f, 0f, 1f, 0.45f, 0.313f, 4.609f)]
    public void LinearRGBToOklch(float actualRed, float actualGreen, float actualBlue, float expectedLuminance, float expectedChroma, float expectedHue)
    {
        var color = ColorExtensions.ToOklch(new ColorLinearRGB(actualRed, actualGreen, actualBlue));

        Assert.Multiple(() =>
        {
            Assert.That(color.L, Is.EqualTo(expectedLuminance).Within(Epsilon));
            Assert.That(color.C, Is.EqualTo(expectedChroma).Within(Epsilon));
            if (!float.IsNaN(expectedHue))
            {
                Assert.That(color.H.Modulo(MathF.Tau), Is.EqualTo(expectedHue).Within(Epsilon));
            }
        });
    }

    [Test]
    [TestCase(0f, 0f, 0f, 0f, 0f, 0f)]
    [TestCase(1f, 0f, 0f, 1f, 1f, 1f)]
    [TestCase(0.45624876f, -0.0251275f, -0.2618281f, 0.03f, 0.2f, 0.9f)]
    [TestCase(0.628f, 0.225f, 0.126f, 1f, 0f, 0f)]
    [TestCase(0.8664396f, -0.2338874f, 0.1794985f, 0f, 1f, 0f)]
    [TestCase(0.45f, -0.034f, -0.314f, 0f, 0f, 1f)]
    public void OklabToRGB(float actualLuminance, float actualA, float actualB, float expectedRed, float expectedGreen, float expectedBlue)
    {
        var color = ColorExtensions.ToRGB(new ColorOklab(actualLuminance, actualA, actualB));

        Assert.Multiple(() =>
        {
            Assert.That(color.Red, Is.EqualTo(expectedRed).Within(Epsilon));
            Assert.That(color.Green, Is.EqualTo(expectedGreen).Within(Epsilon));
            Assert.That(color.Blue, Is.EqualTo(expectedBlue).Within(Epsilon));
        });
    }

    [Test]
    [TestCase(0f, 0f, 0f, 0f, 0f, 0f)]
    [TestCase(1f, 0f, 0f, 1f, 1f, 1f)]
    [TestCase(0.45624876f, -0.0251275f, -0.2618281f, 0.0023219814f, 0.033104762f, 0.78741235f)]
    [TestCase(0.628f, 0.225f, 0.126f, 1f, 0f, 0f)]
    [TestCase(0.864f, -0.236f, 0.179f, 0f, 1f, 0f)]
    [TestCase(0.45f, -0.034f, -0.314f, 0f, 0f, 1f)]
    public void OklabToLinearRGB(float actualLuminance, float actualA, float actualB, float expectedRed, float expectedGreen, float expectedBlue)
    {
        var color = ColorExtensions.ToLinearRGB(new ColorOklab(actualLuminance, actualA, actualB));

        Assert.Multiple(() =>
        {
            Assert.That(color.Red, Is.EqualTo(expectedRed).Within(Epsilon));
            Assert.That(color.Green, Is.EqualTo(expectedGreen).Within(Epsilon));
            Assert.That(color.Blue, Is.EqualTo(expectedBlue).Within(Epsilon));
        });
    }

    [Test]
    [TestCase(0f, 0f, 0f, 0f, 0f, float.NaN)]
    [TestCase(1f, 0f, 0f, 1f, 0f, float.NaN)]
    [TestCase(0.45624876f, -0.0251275f, -0.2618281f, 0.45624876f, 0.263f, 4.617f)]
    [TestCase(0.628f, 0.225f, 0.126f, 0.628f, 0.258f, 0.51f)]
    [TestCase(0.864f, -0.236f, 0.179f, 0.864f, 0.295f, 2.487f)]
    [TestCase(0.45f, -0.034f, -0.314f, 0.45f, 0.313f, 4.609f)]
    public void OklabToOklch(float actualLuminance, float actualA, float actualB, float expectedLuminance, float expectedChroma, float expectedHue)
    {
        var color = ColorExtensions.ToOklch(new ColorOklab(actualLuminance, actualA, actualB));

        Assert.Multiple(() =>
        {
            Assert.That(color.L, Is.EqualTo(expectedLuminance).Within(Epsilon));
            Assert.That(color.C, Is.EqualTo(expectedChroma).Within(Epsilon));
            if (!float.IsNaN(expectedHue))
            {
                Assert.That(color.H.Modulo(MathF.Tau), Is.EqualTo(expectedHue).Within(Epsilon));
            }
        });
    }

    [Test]
    [TestCase(0f, 0f, 0f, 0f, 0f, 0f)]
    [TestCase(1f, 0f, 0f, 1f, 1f, 1f)]
    [TestCase(0.45624876f, 0.26303107f, -1.6664728f, 0.03f, 0.2f, 0.9f)]
    [TestCase(0.628f, 0.258f, 0.51f, 1f, 0f, 0f)]
    [TestCase(0.864f, 0.295f, 2.487f, 0f, 1f, 0f)]
    [TestCase(0.45f, 0.313f, 4.609f, 0f, 0f, 1f)]
    public void OklchToRGB(float actualLuminance, float actualChroma, float actualHue, float expectedRed, float expectedGreen, float expectedBlue)
    {
        var color = ColorExtensions.ToRGB(new ColorOklch(actualLuminance, actualChroma, actualHue));

        Assert.Multiple(() =>
        {
            Assert.That(color.Red, Is.EqualTo(expectedRed).Within(Epsilon));
            Assert.That(color.Green, Is.EqualTo(expectedGreen).Within(Epsilon));
            Assert.That(color.Blue, Is.EqualTo(expectedBlue).Within(Epsilon));
        });
    }

    [Test]
    [TestCase(0f, 0f, 0f, 0f, 0f, 0f)]
    [TestCase(1f, 0f, 0f, 1f, 1f, 1f)]
    [TestCase(0.45624876f, 0.263f, 4.617f, 0.0023219814f, 0.033104762f, 0.78741235f)]
    [TestCase(0.628f, 0.258f, 0.51f, 1f, 0f, 0f)]
    [TestCase(0.864f, 0.295f, 2.487f, 0f, 1f, 0f)]
    [TestCase(0.45f, 0.313f, 4.609f, 0f, 0f, 1f)]
    public void OklchToLinearRGB(float actualLuminance, float actualChroma, float actualHue, float expectedRed, float expectedGreen, float expectedBlue)
    {
        var color = ColorExtensions.ToLinearRGB(new ColorOklch(actualLuminance, actualChroma, actualHue));

        Assert.Multiple(() =>
        {
            Assert.That(color.Red, Is.EqualTo(expectedRed).Within(Epsilon));
            Assert.That(color.Green, Is.EqualTo(expectedGreen).Within(Epsilon));
            Assert.That(color.Blue, Is.EqualTo(expectedBlue).Within(Epsilon));
        });
    }

    [Test]
    [TestCase(0f, 0f, 0f, 0f, 0f, 0f)]
    [TestCase(1f, 0f, 0f, 1f, 0f, 0f)]
    [TestCase(0.45624876f, 0.263f, 4.617f, 0.45624876f, -0.0251275f, -0.2618281f)]
    [TestCase(0.628f, 0.258f, 0.51f, 0.628f, 0.225f, 0.126f)]
    [TestCase(0.864f, 0.295f, 2.487f, 0.864f, -0.236f, 0.179f)]
    [TestCase(0.45f, 0.313f, 4.609f, 0.45f, -0.034f, -0.314f)]
    public void OklchToOklab(float actualLuminance, float actualChroma, float actualHue, float expectedLuminance, float expectedA, float expectedB)
    {
        var color = ColorExtensions.ToOklab(new ColorOklch(actualLuminance, actualChroma, actualHue));

        Assert.Multiple(() =>
        {
            Assert.That(color.L, Is.EqualTo(expectedLuminance).Within(Epsilon));
            Assert.That(color.A, Is.EqualTo(expectedA).Within(Epsilon));
            Assert.That(color.B, Is.EqualTo(expectedB).Within(Epsilon));
        });
    }
}
