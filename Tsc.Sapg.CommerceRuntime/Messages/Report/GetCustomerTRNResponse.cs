using Microsoft.Dynamics.Commerce.Runtime.Messages;
using System;
using System.Collections.Generic;
using System.Text;

namespace Tsc.Sapg.CommerceRuntime.Messages.Report
{
    public class GetCustomerTRNResponse:Response
    {
        public GetCustomerTRNResponse(string custTrn)
        {
            this.CustTrnNumber = custTrn; 
        }
        public string CustTrnNumber { get; set; }
    }
}
