using Microsoft.Dynamics.Commerce.Runtime.Messages;
using System;
using System.Collections.Generic;
using System.Text;
using Tsc.Sapg.CommerceRuntime.Model;

namespace Tsc.Sapg.CommerceRuntime.Messages.LoyaltyPaymentOtp
{
    public class GenerateLoyaltyPaymentOtpRequest : Request
    {
        public GenerateLoyaltyPaymentOtpRequest(Model.LoyaltyPaymentOtp loyaltyPaymentOtp)
        {
            this.LoyaltyPaymentOtp = loyaltyPaymentOtp;
        }

        public Model.LoyaltyPaymentOtp LoyaltyPaymentOtp { get; set; }
    }
}
