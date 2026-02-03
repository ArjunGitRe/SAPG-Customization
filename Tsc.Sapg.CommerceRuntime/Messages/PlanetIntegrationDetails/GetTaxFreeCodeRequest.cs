using Microsoft.Dynamics.Commerce.Runtime.Messages;
using System;
using System.Collections.Generic;
using System.Text;

namespace Tsc.Sapg.CommerceRuntime.Messages.PlanetIntegrationDetails
{
    public class GetTaxFreeCodeRequest:Request
    {
        public GetTaxFreeCodeRequest(string transactionId)
        {
            this.TransactionId = transactionId;     
        }
        public string TransactionId { get; set; }
    }
}
