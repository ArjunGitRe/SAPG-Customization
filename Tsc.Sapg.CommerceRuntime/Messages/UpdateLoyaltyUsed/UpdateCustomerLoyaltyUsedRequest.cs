using Microsoft.Dynamics.Commerce.Runtime.DataModel;
using Microsoft.Dynamics.Commerce.Runtime.Messages;
using System;
using System.Collections.Generic;
using System.Text;
using Tsc.Sapg.CommerceRuntime.Enums;

namespace Tsc.Sapg.CommerceRuntime.Messages.UpdateLoyaltyUsed
{
    public class UpdateCustomerLoyaltyUsedRequest:Request
    {
        public UpdateCustomerLoyaltyUsedRequest(string customerId, LoyaltyDiscountStatus status)
        {

            this.CustomerId = customerId;
            this.Status = status;
        }
        public string CustomerId { get; set; }
        public LoyaltyDiscountStatus Status { get; set; }
    }
}
