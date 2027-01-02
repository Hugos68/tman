using System.Collections.Generic;
using Tman.Core.Catalog;
using Tman.Core.Alterations.Steps;

namespace Tman.Core.Alterations.Cars
{
    /// <summary>
    /// Alteration that makes the map drive with the Desert car.
    /// </summary>
    internal sealed class CarDesert : StandardAlteration
    {
        protected override string DisplayName => "Desert Car";

        protected override IEnumerable<Alteration> Steps =>
        [
            new CarChanged(Car.Desert)
        ];
    }
}
