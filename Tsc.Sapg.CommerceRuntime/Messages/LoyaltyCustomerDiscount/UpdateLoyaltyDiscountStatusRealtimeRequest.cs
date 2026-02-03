using Microsoft.Dynamics.Commerce.Runtime.DataModel;
using Microsoft.Dynamics.Commerce.Runtime.Messages;
using System;
using System.Collections.Generic;
using System.Text;
using Tsc.Sapg.CommerceRuntime.Enums;

namespace Tsc.Sapg.CommerceRuntime.Messages.LoyaltyCustomerDiscount
{
    public class UpdateLoyaltyDiscountStatusRealtimeRequest : Request
    {
        public UpdateLoyaltyDiscountStatusRealtimeRequest(string customerId, LoyaltyDiscountStatus status)
        {
            CustomerId = customerId;
            Status = status;
        }

        public string CustomerId { get; set; }
        public LoyaltyDiscountStatus Status { get; set; }
    }
}

