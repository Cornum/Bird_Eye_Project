namespace VisionCore
{
    public enum EnumCalculationMethod
    {
        /// <summary>
        /// Represents a rectangular method of calculating the color distance in a tetrachromatic system.
        /// Every step has systematic error, but the method is simple and fast.
        /// </summary>
        Rectangle,
        /// <summary>
        /// Represents a trapezoidal method of calculating the color distance in a tetrachromatic system.
        /// inner dots are weighted by 1, while the first and last dots are weighted by 0.5.
        /// Better for smooth curves, but slower than the rectangular method.
        /// </summary>
        Trapezoid
    }
}
