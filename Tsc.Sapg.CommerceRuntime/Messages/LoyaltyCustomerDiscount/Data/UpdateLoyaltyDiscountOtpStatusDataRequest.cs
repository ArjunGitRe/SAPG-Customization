using Microsoft.Dynamics.Commerce.Runtime.DataModel;
using Microsoft.Dynamics.Commerce.Runtime.Messages;
using System;
using System.Collections.Generic;
using System.Text;

namespace Tsc.Sapg.CommerceRuntime.Messages.LoyaltyCustomerDiscount.Data
{
    public class UpdateLoyaltyDiscountOtpStatusDataRequest : Request
    {
        public UpdateLoyaltyDiscountOtpStatusDataRequest(string response, string customerId, string otp, bool rtsresponse, bool sendsms)
        {
            Response = response;

            CustomerId = customerId;
            OTP = otp;
            RTSResponse = rtsresponse;
            SmsSend = sendsms;
        }
        public string OTP { get; set; }
        public string Response { get; set; }

        public string CustomerId { get; set; }
        public bool RTSResponse { get; set; }
        public bool SmsSend { get; set; }

    }
}
