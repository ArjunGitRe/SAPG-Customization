using Microsoft.Dynamics.Commerce.Runtime.Messages;
using System;
using System.Collections.Generic;
using System.Text;
using Tsc.Sapg.CommerceRuntime.Model;
using TSC.Extensions.Runtime.ItemCustomizations.SAPG.Model;

namespace Tsc.Sapg.CommerceRuntime.Messages.SaveCustomerLoyaltyOtpMesssage
{
    public class SaveCustomerLoyaltyOtpDataRequest : Request
    {
        public SaveCustomerLoyaltyOtpDataRequest(LoyaltyCustomerDiscountOtp loyaltyCustomerCouponOtp)
        {
            LoyaltyCustomerCouponOTP = loyaltyCustomerCouponOtp;
        }
        public LoyaltyCustomerDiscountOtp  LoyaltyCustomerCouponOTP { get; set; }
    }
}
