using Microsoft.Dynamics.Commerce.Runtime.Messages;
using System;
using System.Collections.Generic;
using System.Text;

namespace Tsc.Sapg.CommerceRuntime.Messages.LoyaltyPaymentOtp
{
    public class GenerateLoyaltyPaymentOtpAndSendSmsRequest : Request
    {
        public GenerateLoyaltyPaymentOtpAndSendSmsRequest(Model.LoyaltyPaymentOtp loyaltyPaymentOtp,string customerId)
        {
            this.LoyaltyPaymentOtp = loyaltyPaymentOtp;
            this.CustomerId = customerId;
        }

        public Model.LoyaltyPaymentOtp LoyaltyPaymentOtp { get; set; }
        public string CustomerId { get; set; }
    }
}
