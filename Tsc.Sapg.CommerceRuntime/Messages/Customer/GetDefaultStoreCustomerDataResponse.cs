using Microsoft.Dynamics.Commerce.Runtime.Messages;
using System;
using System.Collections.Generic;
using System.Text;

namespace Tsc.Sapg.CommerceRuntime.Messages.Customer
{
    public class GetDefaultStoreCustomerDataResponse:Response
    {
        public GetDefaultStoreCustomerDataResponse(string customerId)
        {
            this.CustomerId = customerId;
        }
        public string CustomerId { get; set; }
    }
}
