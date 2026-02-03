using Microsoft.Dynamics.Commerce.Runtime.DataModel;
using Microsoft.Dynamics.Commerce.Runtime.Messages;
using System;
using System.Collections.Generic;
using System.Text;

namespace Tsc.Sapg.CommerceRuntime.Messages.PlanetIntegrationDetails.PlanetData
{
    public class SendDataPlanetIntegrationRequest:Request
    {
        public SendDataPlanetIntegrationRequest(string transactionId, SalesTransaction salesTransaction)
        {
            TransactionId = transactionId;
            SalesTransactionDetails = salesTransaction;
        }
        public string TransactionId { get; set; }
        public SalesTransaction SalesTransactionDetails { get; set; }
    }
}
