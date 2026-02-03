using Microsoft.Dynamics.Commerce.Runtime.Messages;
using System;
using System.Collections.Generic;
using System.Text;
using Tsc.Sapg.CommerceRuntime.Model;

namespace Tsc.Sapg.CommerceRuntime.Messages.PlanetIntegrationDetails
{
    public class GetAuthenticationDetailsPlanetIntegrationResponse:Response
    {
        public GetAuthenticationDetailsPlanetIntegrationResponse(AuthenticatePlanetDetails authenticatePlanetDetails)
        {
            this.AuthenticatePlanetDetails = authenticatePlanetDetails; 
        }
        public AuthenticatePlanetDetails AuthenticatePlanetDetails { get; set; }
    }
}
