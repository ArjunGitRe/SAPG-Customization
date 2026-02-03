using Microsoft.Dynamics.Commerce.Runtime.Messages;
using System;
using System.Collections.Generic;
using System.Text;

namespace Tsc.Sapg.CommerceRuntime.Messages.PlanetIntegrationDetails
{
    public class GetTaxFreeCodeResponse:Response
    {
        public GetTaxFreeCodeResponse(string taxRefundCode ,bool hasTaxfreeCode)
        {
            this.TaxRefundCode = taxRefundCode;
            this.HasTaxfreeCode = hasTaxfreeCode;
                 
        }
        public string TaxRefundCode { get; set; }
        public bool HasTaxfreeCode { get; set; }
    }
}
