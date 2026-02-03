using Microsoft.Dynamics.Commerce.Runtime.DataModel;
using Microsoft.Dynamics.Commerce.Runtime.Messages;
using System;
using System.Collections.Generic;
using System.Text;
using Tsc.Sapg.CommerceRuntime.Enums;

namespace Tsc.Sapg.CommerceRuntime.Messages.UpdateCustLoyaltySmsSend
{
    public class UpdateCustomerLoyaltySmsSendRequest:Request
    {
        public UpdateCustomerLoyaltySmsSendRequest(string customerId, LoyaltySmsStatus status)
        {
            this.CustomerId = customerId;
            this.Status = status;
        }
        public string CustomerId { get; set; }
        public LoyaltySmsStatus Status { get; set; }
    }
}
