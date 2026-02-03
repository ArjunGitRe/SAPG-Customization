using Microsoft.Dynamics.Commerce.Runtime.Messages;
using System;
using System.Collections.Generic;
using System.Text;

namespace Tsc.Sapg.CommerceRuntime.Messages.LoyaltyAmount
{
    public class CalculateLoyaltyAmountResponse:Response
    {
        public CalculateLoyaltyAmountResponse(decimal roundedValue, string message)
        {
            this.RoundedValue = roundedValue;
           this.Message = message;  
        }
        public decimal RoundedValue { get; set; }
        public string Message { get; set; }
    }
}
