namespace Tman.Core.Surfaces
{
    /// <summary>
    /// Computes the game's ground/air and additional-variant key for a custom block.
    /// </summary>
    internal static class SurfaceBlockKey
    {
        public const int Ground = 0;

        public const int Air = 1_000_000;

        public const int AdditionalVariantStep = 1_000;

        public static int Of(bool ground, int additionalVariant) => (ground ? Ground : Air) + AdditionalVariantStep * additionalVariant;
    }
}
