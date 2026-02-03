using Microsoft.Dynamics.Commerce.Runtime.Messages;
using System;
using System.Collections.Generic;
using System.Text;

namespace Tsc.Sapg.CommerceRuntime.Messages.InternationalCustomerMessage
{
    public class InternationalCustomerCheckRequest:Request
    {
        public InternationalCustomerCheckRequest(string customerId)
        {
            this.CustomerId = customerId;
        }
        public string  CustomerId { get; set; } 
    }
}
