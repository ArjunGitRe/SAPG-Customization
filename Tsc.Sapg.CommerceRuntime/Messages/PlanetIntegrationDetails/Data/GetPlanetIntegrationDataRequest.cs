using Microsoft.Dynamics.Commerce.Runtime.Messages;
using System;
using System.Collections.Generic;
using System.Text;

namespace Tsc.Sapg.CommerceRuntime.Messages.PlanetIntegrationDetails.Data
{
    public class GetPlanetIntegrationDataRequest:Request
    {
        public GetPlanetIntegrationDataRequest(string transactionId)
        {
            this.TransactionId = transactionId;
        }
        public string TransactionId { get; set; }
    }
}
