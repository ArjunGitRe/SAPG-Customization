using Microsoft.Dynamics.Commerce.Runtime.Messages;
using System;
using System.Collections.Generic;
using System.Text;
using Tsc.Sapg.CommerceRuntime.Model;

namespace Tsc.Sapg.CommerceRuntime.Messages.PlanetIntegrationDetails
{
    public class CancelPlanetTaxRefundNumberRequest:Request
    {
        public CancelPlanetTaxRefundNumberRequest(PlanetIntegration planetIntegration, string transacationId, string taxRefundCode)
        {
            this.TransactionId = transacationId;
            this.PlanetIntegration = planetIntegration;
            this.TaxRefundCode = taxRefundCode;
        }
        public string TransactionId { get; set; }
        public PlanetIntegration PlanetIntegration { get; set; }
        public string TaxRefundCode { get; set; }
    }
}
