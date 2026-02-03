using Microsoft.Dynamics.Commerce.Runtime.Messages;
using System;
using System.Collections.Generic;
using System.Diagnostics.SymbolStore;
using System.Text;

namespace Tsc.Sapg.CommerceRuntime.Messages.LoyaltyCustomerDiscount
{
    public class UpdateLoyaltyDiscountSmsStatusRealtimeResponse : Response
    {
        public UpdateLoyaltyDiscountSmsStatusRealtimeResponse(bool status)
        {
            Status = status;
        }
        public bool Status { get; set; }
    }
}
