using Microsoft.Dynamics.Commerce.Runtime.Messages;
using System;
using System.Collections.Generic;
using System.Text;

namespace Tsc.Sapg.CommerceRuntime.Messages.PlanetIntegrationDetails.PlanetData
{
    public class CancelDataPlanetIntegrationRequest:Request
    {
        public CancelDataPlanetIntegrationRequest(string transactionId)
        {
            TransactionId = transactionId;
        }
        public string TransactionId { get; set; }
    }
}
