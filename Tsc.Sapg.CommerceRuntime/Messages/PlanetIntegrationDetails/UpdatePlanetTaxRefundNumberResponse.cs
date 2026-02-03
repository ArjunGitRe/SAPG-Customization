using Microsoft.Dynamics.Commerce.Runtime.Messages;
using System;
using System.Collections.Generic;
using System.Runtime.Serialization;
using System.Text;

namespace Tsc.Sapg.CommerceRuntime.Messages.PlanetIntegrationDetails
{
    public class UpdatePlanetTaxRefundNumberResponse:Response
    {
        public UpdatePlanetTaxRefundNumberResponse(string message)
        {
            
            this.Message = message;
        }
        [DataMember]
        public string Message { get; set; }
    }
}
