using Microsoft.Dynamics.Commerce.Runtime.Messages;
using System;
using System.Collections.Generic;
using System.Text;

namespace Tsc.Sapg.CommerceRuntime.Messages.GetCustomerLoyaltyCard
{
    public class GetCustomerLoyaltyCardRequest:Request
    {
        public GetCustomerLoyaltyCardRequest(string accountNumber)
        {
            this.AccountNumber = accountNumber;  
        }
        public string AccountNumber { get; set; }
    }
}
