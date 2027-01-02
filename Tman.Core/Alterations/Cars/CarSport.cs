using System.Collections.Generic;
using Tman.Core.Alterations.Steps;
using Tman.Core.Catalog;

namespace Tman.Core.Alterations.Cars
{
    /// <summary>
    /// Alteration that makes the map drive with the Sport (Stadium) car.
    /// </summary>
    internal sealed class CarSport : StandardAlteration
    {
        protected override string DisplayName => "Sport Car";

        protected override IEnumerable<Alteration> Steps =>
        [
            new CarChanged(Car.Sport)
        ];
    }
}
