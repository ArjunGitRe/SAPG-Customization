using Microsoft.Dynamics.Commerce.Runtime.Messages;
using Microsoft.Dynamics.Commerce.Runtime.Services.Messages;
using System;
using System.Collections.Generic;
using System.Text;

namespace Tsc.Sapg.CommerceRuntime.Messages.LoyaltyCustomerDiscount.Data
{
    /// <summary>
    /// hai
    /// </summary>
    public class SetLoyaltyDiscountRedeemedUpdatedInBackOfficeDataRequest: Request
    {
        public SetLoyaltyDiscountRedeemedUpdatedInBackOfficeDataRequest(string customerId,string otp)
        {
            this.CustomerId = customerId;
            this.Otp = otp;
        }
        public string CustomerId { get; set; }
        public string Otp { get; set; }
    }
}
