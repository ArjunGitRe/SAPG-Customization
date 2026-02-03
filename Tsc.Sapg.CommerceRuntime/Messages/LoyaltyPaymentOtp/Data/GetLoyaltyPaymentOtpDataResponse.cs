using Microsoft.Dynamics.Commerce.Runtime.Messages;
using System;
using System.Collections.Generic;
using System.Text;

namespace Tsc.Sapg.CommerceRuntime.Messages.LoyaltyPaymentOtp.Data
{
    public class GetLoyaltyPaymentOtpDataResponse: Response
    {
        public GetLoyaltyPaymentOtpDataResponse(Model.LoyaltyPaymentOtp loyaltyPaymentOtp)
        {
            this.LoyaltyPaymentOtp = loyaltyPaymentOtp;
        }

        public Model.LoyaltyPaymentOtp LoyaltyPaymentOtp { get; set; }

    }
}
