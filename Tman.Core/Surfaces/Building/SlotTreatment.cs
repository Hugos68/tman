using GBX.NET.Engines.Plug;

namespace Tman.Core.Surfaces.Building
{
    /// <summary>
    /// Describes how one material slot's physics, gameplay and visuals are treated.
    /// </summary>
    internal readonly record struct SlotTreatment(bool Deck, CPlugSurface.MaterialId Physics, CPlugSurface.GameplayId? Gameplay);
}
