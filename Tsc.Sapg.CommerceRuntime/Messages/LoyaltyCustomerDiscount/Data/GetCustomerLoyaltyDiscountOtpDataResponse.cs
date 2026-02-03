using Microsoft.Dynamics.Commerce.Runtime.Messages;
using System;
using System.Collections.Generic;
using System.Text;
using TSC.Extensions.Runtime.ItemCustomizations.SAPG.Model;

namespace Tsc.Sapg.CommerceRuntime.Messages.LoyaltyCustomerDiscount.Data
{
    public class GetCustomerLoyaltyDiscountOtpDataResponse: Response
    {

        public GetCustomerLoyaltyDiscountOtpDataResponse(LoyaltyCustomerDiscountOtp loyaltyCustomerDiscountOtp)
        {
            this.LoyaltyCustomerDiscountOtp = loyaltyCustomerDiscountOtp;
        }

        public LoyaltyCustomerDiscountOtp LoyaltyCustomerDiscountOtp { get; set; }

    }
}
