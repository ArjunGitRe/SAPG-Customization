using Microsoft.Dynamics.Commerce.Runtime.Messages;
using System;
using System.Collections.Generic;
using System.Text;

namespace Tsc.Sapg.CommerceRuntime.Messages.LoyaltyCustomerDiscount.Data
{
    public class GetCustomerLoyaltyDiscountOtpDataRequest: Request
    {
        public GetCustomerLoyaltyDiscountOtpDataRequest(string customerId)
        {
            this.CustomerId = customerId;
        }

        public string CustomerId { get; set; }

    }
}
