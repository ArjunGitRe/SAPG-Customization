using Microsoft.Dynamics.Commerce.Runtime.Messages;
using System;
using System.Collections.Generic;
using System.Text;

namespace Tsc.Sapg.CommerceRuntime.Messages.LoyaltyCustomerDiscount.Data
{
    public class UpdateLoyaltyCustomerDiscountAsUsedDataRequest: Request
    {
        public UpdateLoyaltyCustomerDiscountAsUsedDataRequest(string customerId, string otp)
        {
            this.CustomerId = customerId;
            this.OTP = otp;
        }

        public string CustomerId { get; set; }
        public string OTP { get; set; }
    }
}
