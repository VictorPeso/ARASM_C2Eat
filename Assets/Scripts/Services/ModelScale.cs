using System;

namespace C2Eat.Services
{
    /// <summary>
    /// Owner scale adjustment for uploaded models: 10 % steps between 10 % and 300 %.
    /// </summary>
    public static class ModelScale
    {
        public const float Step = 0.1f;
        public const float Min = 0.1f;
        public const float Max = 3f;
        public const float Default = 1f;

        /// <param name="direction">+1 to enlarge, -1 to shrink.</param>
        public static float StepFrom(float current, int direction)
        {
            // Rounded to whole steps so repeated additions do not drift (0.1 is not exact in binary).
            double steps = Math.Round(current / Step) + Math.Sign(direction);
            return (float)Math.Max(Min, Math.Min(Max, steps * Step));
        }

        public static int ToPercent(float scale) => (int)Math.Round(scale * 100);
    }
}
