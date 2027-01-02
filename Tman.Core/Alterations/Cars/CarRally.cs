using System.Collections.Generic;
using Tman.Core.Catalog;
using Tman.Core.Alterations.Steps;

namespace Tman.Core.Alterations.Cars
{
    /// <summary>
    /// Alteration that makes the map drive with the Rally car.
    /// </summary>
    internal sealed class CarRally : StandardAlteration
    {
        protected override string DisplayName => "Rally Car";

        protected override IEnumerable<Alteration> Steps =>
        [
            new CarChanged(Car.Rally)
        ];
    }
}
