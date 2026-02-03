using Microsoft.Dynamics.Commerce.Runtime.Messages;
using System;
using System.Collections.Generic;
using System.Text;
using Tsc.Sapg.CommerceRuntime.Model;
using TSC.Extensions.Runtime.ItemCustomizations.SAPG.Model;

namespace Tsc.Sapg.CommerceRuntime.Messages.GetAffiliationCode
{
    public class GetAffiliationCodeForCustomerOtpDataResponse : Response
    {
        public GetAffiliationCodeForCustomerOtpDataResponse(List<LoyaltyCustomerDiscountOtp> loyaltyCustomerCouponOtps)
        {
            CouponDetails = loyaltyCustomerCouponOtps;
        }
        public List<LoyaltyCustomerDiscountOtp> CouponDetails { get; set; }
    }
}
