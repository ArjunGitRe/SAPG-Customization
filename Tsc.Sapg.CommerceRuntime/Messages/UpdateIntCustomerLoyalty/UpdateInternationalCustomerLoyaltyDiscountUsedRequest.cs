using Microsoft.Dynamics.Commerce.Runtime.Messages;
using System;
using System.Collections.Generic;
using System.Text;
using Tsc.Sapg.CommerceRuntime.Enums;

namespace Tsc.Sapg.CommerceRuntime.Messages.UpdateIntCustomerLoyalty
{
    public class UpdateInternationalCustomerLoyaltyDiscountUsedRequest:Request
    {
        public UpdateInternationalCustomerLoyaltyDiscountUsedRequest(string customerId, LoyaltyDiscountStatus status)
        {
            this.CustomerId = customerId;   
            this.Status = status;   
        }
        public string CustomerId { get; set; }
        public LoyaltyDiscountStatus Status { get; set; }
    }
}
