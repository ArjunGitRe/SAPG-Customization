using Microsoft.Dynamics.Commerce.Runtime.Messages;
using System;
using System.Collections.Generic;
using System.Text;

namespace Tsc.Sapg.CommerceRuntime.Messages.LoyaltyPaymentOtp
{
    public class ValidateLoyaltyPaymentOtpResponse : Response
    {
        public ValidateLoyaltyPaymentOtpResponse(bool validated, string message)
        {
            this.Validated = validated;
            this.Message = message;
        }

        public bool Validated { get; set; }
        public string Message { get; set; }
    }
}
