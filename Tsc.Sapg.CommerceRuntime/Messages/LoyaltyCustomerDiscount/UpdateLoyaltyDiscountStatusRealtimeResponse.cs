using Microsoft.Dynamics.Commerce.Runtime.Messages;
using System;
using System.Collections.Generic;
using System.Text;

namespace Tsc.Sapg.CommerceRuntime.Messages.LoyaltyCustomerDiscount
{
    public class UpdateLoyaltyDiscountStatusRealtimeResponse : Response
    {
        public UpdateLoyaltyDiscountStatusRealtimeResponse(bool promotionRtsResponse)
        {
            PromotionRtsResponse = promotionRtsResponse;
        }

        public bool PromotionRtsResponse { get; set; }
    }
}
