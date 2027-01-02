using System;

namespace Tman.Core.Catalog
{
    [Flags]
    /// <summary>
    /// Flag enum of the game's environments (Stadium and the four vista environments).
    /// </summary>
    internal enum Collections
    {
        Stadium = 1,
        RedIsland = 2,
        WhiteShore = 4,
        GreenCoast = 8,
        BlueBay = 16,
        All = Stadium | RedIsland | WhiteShore | GreenCoast | BlueBay
    }
}
