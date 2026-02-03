using Microsoft.Dynamics.Commerce.Runtime.Messages;
using System;
using System.Collections.Generic;
using System.Text;

namespace Tsc.Sapg.CommerceRuntime.Messages.SmsOptionMessage
{
    /// <summary>
    /// SAPG requires different sms content for different type of customers.
    /// This request identify which sms option has to be selected for a given customer
    /// </summary>
    public class GetLoyaltyCustomerSmsOptionRequest : Request
    {
        public GetLoyaltyCustomerSmsOptionRequest(string customerId)
        {
            CustomerId = customerId;
        }
        public string CustomerId { get; set; }
    }
}
