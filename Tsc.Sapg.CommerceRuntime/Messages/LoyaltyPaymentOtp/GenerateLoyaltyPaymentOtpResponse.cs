using Microsoft.Dynamics.Commerce.Runtime.Messages;
using System;
using System.Collections.Generic;
using System.Runtime.Serialization;
using System.Text;

namespace Tsc.Sapg.CommerceRuntime.Messages.LoyaltyPaymentOtp
{
    [DataContract]
    public class GenerateLoyaltyPaymentOtpResponse : Response
    {
        public GenerateLoyaltyPaymentOtpResponse(bool success, string otp)
        {
            this.Success = success;  
            this.Otp = otp;
        }

        [DataMember]
        public bool Success { get; set; }

        [DataMember]
        public string Otp { get; set; }
    }
}
