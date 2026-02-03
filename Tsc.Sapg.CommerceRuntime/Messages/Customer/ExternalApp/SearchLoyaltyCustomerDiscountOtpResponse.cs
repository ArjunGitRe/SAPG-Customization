using Microsoft.Dynamics.Commerce.Runtime.Messages;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Runtime.Serialization;
using System.Text;
using Tsc.Sapg.CommerceRuntime.Model;
using TSC.Extensions.Runtime.ItemCustomizations.SAPG.Model;

namespace Tsc.Sapg.CommerceRuntime.Messages.Customer.ExternalApp
{
    [DataContract]
    public class SearchLoyaltyCustomerDiscountOtpResponse:Response
    {
        public SearchLoyaltyCustomerDiscountOtpResponse(Collection<LoyaltyCustomerDiscountOtp> loyaltyCustomerDiscountOtps, long totalCount)
        {
            this.LoyaltyCustomerDiscountOtps = loyaltyCustomerDiscountOtps;
            this.TotalCount = totalCount;
        }

        [DataMember]
        public Collection<LoyaltyCustomerDiscountOtp> LoyaltyCustomerDiscountOtps { get; set; }

        [DataMember]
        public long TotalCount { get; set; }
    }
}

