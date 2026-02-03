using Microsoft.Dynamics.Commerce.Runtime.Messages;
using System;
using System.Collections.Generic;
using System.Text;

namespace Tsc.Sapg.CommerceRuntime.Messages.CustomerExtension
{
    public class GetCustomerAdditionalInformationRequest:Request
    {
        public GetCustomerAdditionalInformationRequest(string accountNumber)
        {
            this.AccountNumber = accountNumber;   
        }
        public string AccountNumber { get; set; }
    }
}
