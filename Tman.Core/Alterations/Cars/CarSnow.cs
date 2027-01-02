using System.Collections.Generic;
using Tman.Core.Alterations.Steps;
using Tman.Core.Catalog;

namespace Tman.Core.Alterations.Cars
{
    /// <summary>
    /// Alteration that makes the map drive with the Snow car.
    /// </summary>
    internal sealed class CarSnow : StandardAlteration
    {
        protected override string DisplayName => "Snow Car";

        protected override IEnumerable<Alteration> Steps =>
        [
            new CarChanged(Car.Snow)
        ];
    }
}
