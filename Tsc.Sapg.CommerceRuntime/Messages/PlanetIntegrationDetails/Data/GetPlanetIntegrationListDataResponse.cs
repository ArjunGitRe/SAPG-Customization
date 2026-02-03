using Microsoft.Dynamics.Commerce.Runtime;
using Microsoft.Dynamics.Commerce.Runtime.Messages;
using System;
using System.Collections.Generic;
using System.Text;
using Tsc.Sapg.CommerceRuntime.Model;

namespace Tsc.Sapg.CommerceRuntime.Messages.PlanetIntegrationDetails.Data
{
    public class GetPlanetIntegrationListDataResponse:Response
    {
        public GetPlanetIntegrationListDataResponse(PagedResult<PlanetIntegration> planetDetailsDataList)
        {
            this.PlanetDetailsDataList = planetDetailsDataList;
        }
        public PagedResult<PlanetIntegration> PlanetDetailsDataList { get; set; }
    }
}
