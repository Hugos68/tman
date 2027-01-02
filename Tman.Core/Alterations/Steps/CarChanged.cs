using Tman.Core.Catalog;
using Tman.Core.Maps;

namespace Tman.Core.Alterations.Steps
{
    /// <summary>
    /// Step that changes the map's player car model.
    /// </summary>
    internal sealed class CarChanged(Car car) : Alteration
    {
        protected override void Run(Map map, AlterationContext context)
        {
            map.Car = car;
        }
    }
}
