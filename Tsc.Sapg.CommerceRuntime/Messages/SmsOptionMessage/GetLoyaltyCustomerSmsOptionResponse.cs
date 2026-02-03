using Microsoft.Dynamics.Commerce.Runtime.Messages;
using System;
using System.Collections.Generic;
using System.Text;
using Tsc.Sapg.CommerceRuntime.Enums;

namespace Tsc.Sapg.CommerceRuntime.Messages.SmsOptionMessage
{
    public class GetLoyaltyCustomerSmsOptionResponse : Response
    {
        public GetLoyaltyCustomerSmsOptionResponse(LoyaltySMSType loyaltySMSType)
        {
            LoyalitySMSType = loyaltySMSType;
        }
        public LoyaltySMSType LoyalitySMSType { get; set; }
    }
}
