using Microsoft.Dynamics.Commerce.Runtime.Messages;
using System;
using System.Collections.Generic;
using System.Text;

namespace Tsc.Sapg.CommerceRuntime.Messages.Report
{
    public class GetCustomerTRNRequest : Request
    {
       
        public GetCustomerTRNRequest(string custId)
        {
            this.CustId = custId;
        }
        public string CustId { get;set; }
    }
}
