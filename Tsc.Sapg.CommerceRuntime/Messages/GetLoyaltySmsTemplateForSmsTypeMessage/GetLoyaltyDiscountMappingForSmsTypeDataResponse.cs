using Microsoft.Dynamics.Commerce.Runtime.Messages;
using System;
using System.Collections.Generic;
using System.Text;
using Tsc.Sapg.CommerceRuntime.Model;

namespace Tsc.Sapg.CommerceRuntime.Messages.GetLoyaltySmsTemplateForSmsTypeMessage
{
    public class GetLoyaltyDiscountMappingForSmsTypeDataResponse : Response
    {
        public GetLoyaltyDiscountMappingForSmsTypeDataResponse(LoyaltyDiscountMapping loyaltyDiscountMapping)
        {
            LoyaltyDiscountMapping = loyaltyDiscountMapping;
        }

        public LoyaltyDiscountMapping LoyaltyDiscountMapping { get; set; }
    }
}
