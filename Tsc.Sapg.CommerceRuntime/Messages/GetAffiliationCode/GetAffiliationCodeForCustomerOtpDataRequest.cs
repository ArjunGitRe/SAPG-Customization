using Microsoft.Dynamics.Commerce.Runtime.Messages;
using System;
using System.Collections.Generic;
using System.Text;

namespace Tsc.Sapg.CommerceRuntime.Messages.GetAffiliationCode
{
    public class GetAffiliationCodeForCustomerOtpDataRequest : Request
    {
        public GetAffiliationCodeForCustomerOtpDataRequest(string customerId, string otp)
        {
            CustomerId = customerId;
            OTP = otp;
        }
        public string CustomerId { get; set; }
        public string OTP { get; set; }
    }
}
