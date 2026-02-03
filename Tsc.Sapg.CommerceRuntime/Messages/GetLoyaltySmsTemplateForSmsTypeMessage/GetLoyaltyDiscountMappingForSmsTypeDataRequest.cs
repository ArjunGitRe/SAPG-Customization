using Microsoft.Dynamics.Commerce.Runtime.Messages;
using System;
using System.Collections.Generic;
using System.Text;
using Tsc.Sapg.CommerceRuntime.Enums;


namespace Tsc.Sapg.CommerceRuntime.Messages.GetLoyaltySmsTemplateForSmsTypeMessage
{
    public class GetLoyaltyDiscountMappingForSmsTypeDataRequest : Request
    {
        public GetLoyaltyDiscountMappingForSmsTypeDataRequest(LoyaltySMSType type)
        {
            this.Type = type;
        }

        public LoyaltySMSType Type { get; set; }
    }
}
