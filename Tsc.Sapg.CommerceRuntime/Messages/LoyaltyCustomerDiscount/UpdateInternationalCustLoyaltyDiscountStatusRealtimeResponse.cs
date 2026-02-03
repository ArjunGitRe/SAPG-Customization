using Microsoft.Dynamics.Commerce.Runtime.Messages;
using System;
using System.Collections.Generic;
using System.Text;

namespace Tsc.Sapg.CommerceRuntime.Messages.LoyaltyCustomerDiscount
{
    public class UpdateInternationalCustLoyaltyDiscountStatusRealtimeResponse: Response
    {
        public UpdateInternationalCustLoyaltyDiscountStatusRealtimeResponse(bool status)
        {

           this.Status = status;
        }
        public bool Status { get; set; }

    }
}
