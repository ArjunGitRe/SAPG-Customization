using Microsoft.Dynamics.Commerce.Runtime.Messages;
using System;
using System.Collections.Generic;
using System.Text;
using Tsc.Sapg.CommerceRuntime.Enums;

namespace Tsc.Sapg.CommerceRuntime.Messages.LoyaltyCustomerDiscount
{
    public class UpdateLoyaltyDiscountSmsStatusRealtimeRequest : Request
    {
        public UpdateLoyaltyDiscountSmsStatusRealtimeRequest(string customerId, LoyaltySmsStatus status)
        {
            CustomerId = customerId;
            Status = status;
        }

        public string CustomerId { get; set; }
        public LoyaltySmsStatus Status { get; set; }
    }
}
