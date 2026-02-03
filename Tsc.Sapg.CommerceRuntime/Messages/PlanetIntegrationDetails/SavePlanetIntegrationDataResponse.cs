using Microsoft.Dynamics.Commerce.Runtime.Messages;
using System;
using System.Collections.Generic;
using System.Runtime.Serialization;
using System.Text;

namespace Tsc.Sapg.CommerceRuntime.Messages.PlanetIntegrationDetails
{
    public class SavePlanetIntegrationDataResponse:Response
    {
        public SavePlanetIntegrationDataResponse(string status, string message)
        {
            this.Status = status;
            this.Message = message;
        }
        [DataMember]
        public string Status { get; set; }

        [DataMember]
        public string Message { get; set; }
    }
}
