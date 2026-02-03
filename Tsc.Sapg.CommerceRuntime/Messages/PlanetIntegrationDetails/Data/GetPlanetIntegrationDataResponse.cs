using Microsoft.Dynamics.Commerce.Runtime.Messages;
using System;
using System.Collections.Generic;
using System.Runtime.Serialization;
using System.Text;
using Tsc.Sapg.CommerceRuntime.Model;

namespace Tsc.Sapg.CommerceRuntime.Messages.PlanetIntegrationDetails.Data
{
    public class GetPlanetIntegrationDataResponse:Response
    {
        
        public GetPlanetIntegrationDataResponse(PlanetIntegration planetDetails)
        {
            this.PlanetDetails = planetDetails;
        }
        [DataMember]
        public PlanetIntegration PlanetDetails { get; set; }
    }
}
