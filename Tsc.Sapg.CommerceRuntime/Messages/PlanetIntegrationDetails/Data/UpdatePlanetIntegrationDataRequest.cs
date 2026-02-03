using Microsoft.Dynamics.Commerce.Runtime.Messages;
using System;
using System.Collections.Generic;
using System.Runtime.Serialization;
using System.Text;
using Tsc.Sapg.CommerceRuntime.Model;

namespace Tsc.Sapg.CommerceRuntime.Messages.PlanetIntegrationDetails.Data
{
    public class UpdatePlanetIntegrationDataRequest:Request
    {
        public UpdatePlanetIntegrationDataRequest(PlanetIntegration planetIntegration,string transactionId)
        {
            this.PlanetIntegration = planetIntegration;
            this.TransactionId = transactionId;
        }
        [DataMember]
        public PlanetIntegration PlanetIntegration { get; set; }
        [DataMember]
        public string TransactionId { get; set; }
    }
}
