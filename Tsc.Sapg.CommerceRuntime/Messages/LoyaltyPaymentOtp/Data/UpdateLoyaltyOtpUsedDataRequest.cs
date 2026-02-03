using Microsoft.Dynamics.Commerce.Runtime.Messages;
using System;
using System.Collections.Generic;
using System.Text;

namespace Tsc.Sapg.CommerceRuntime.Messages.LoyaltyPaymentOtp.Data
{
    public class UpdateLoyaltyOtpUsedDataRequest : Request
    {
        public UpdateLoyaltyOtpUsedDataRequest(string customerId, string otp)
        {
            CustomerId = customerId;
            Otp = otp;
        }
        public string CustomerId { get; set; }
        public string Otp { get; set; }
    }
}
