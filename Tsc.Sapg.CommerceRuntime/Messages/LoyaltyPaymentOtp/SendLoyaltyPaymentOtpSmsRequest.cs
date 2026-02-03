using Microsoft.Dynamics.Commerce.Runtime.Messages;
using System;
using System.Collections.Generic;
using System.Text;
using Tsc.Sapg.CommerceRuntime.Model;

namespace Tsc.Sapg.CommerceRuntime.Messages.LoyaltyPaymentOtp
{
    public class SendLoyaltyPaymentOtpSmsRequest : Request
    {
        public SendLoyaltyPaymentOtpSmsRequest(Model.LoyaltyPaymentOtp loyaltyPaymentOtp,string phone)
        {
            this.LoyaltyPaymentOtp = loyaltyPaymentOtp;
            this.Phone = phone;
        }

        public Model.LoyaltyPaymentOtp LoyaltyPaymentOtp { get; set; }
        public string Phone { get; set; }

    }
}
