using Microsoft.Dynamics.Commerce.Runtime.Messages;
using System;
using System.Collections.Generic;
using System.Text;

namespace Tsc.Sapg.CommerceRuntime.Messages.Report
{
    public class TaxNumberResponse:Response
    {
        public TaxNumberResponse(string taxNumber)
        {
            this.TaxNumber = taxNumber;
        }

        public string TaxNumber { get; set; }
    }
}
