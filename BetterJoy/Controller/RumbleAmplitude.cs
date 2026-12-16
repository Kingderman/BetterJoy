using System;

namespace BetterJoy.Controller;

/// <summary>
/// Scales the logarithmic HD-rumble amplitude code by a user intensity.
/// Frequency encoding is untouched. The result stays inside the codes
/// <see cref="Joycon"/> already emits, so the packet layout cannot overflow.
/// </summary>
public static class RumbleAmplitude
{
    /// <summary>
    /// Scales an encoded amplitude (the byte produced from a linear 0..1 amplitude)
    /// by <paramref name="intensity"/> in the range 0..1.
    /// 0 silences the motor. 1 returns <paramref name="encodedAmplitude"/> unchanged.
    /// Values in between multiply the code, which is already logarithmic, so equal
    /// intensity steps match equal steps of perceived strength.
    /// </summary>
    public static byte ScaleEncoded(byte encodedAmplitude, float intensity)
    {
        if (encodedAmplitude == 0 || float.IsNaN(intensity) || intensity <= 0f)
        {
            return 0;
        }

        if (intensity >= 1f)
        {
            return encodedAmplitude;
        }

        float rounded = MathF.Round(encodedAmplitude * intensity);
        if (float.IsNaN(rounded) || rounded <= 0f)
        {
            return 0;
        }

        // Never raise the code above the unscaled value. That keeps 100% identical
        // and stops a float rounding error from exceeding the byte the encoder emits.
        if (rounded >= encodedAmplitude)
        {
            return encodedAmplitude;
        }

        return (byte)rounded;
    }
}
