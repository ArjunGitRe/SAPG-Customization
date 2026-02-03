using Microsoft.Dynamics.Commerce.Runtime.Messages;
using System;
using System.Collections.Generic;
using System.Text;

namespace Tsc.Sapg.CommerceRuntime.Messages.CreateOTPMessage
{
    public class CreateOtpResponse : Response
    {
        public CreateOtpResponse(string otp)
        {
            OTP = otp;
        }
        public string OTP { get; set; }
    }
}
