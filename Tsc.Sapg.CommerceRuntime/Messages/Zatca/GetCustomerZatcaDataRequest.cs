using Microsoft.Dynamics.Commerce.Runtime.Messages;
using System;
using System.Collections.Generic;
using System.Text;

namespace Tsc.Sapg.CommerceRuntime.Messages.Zatca
{
    public class GetCustomerZatcaDataRequest:Request
    {
        public GetCustomerZatcaDataRequest(string accountNumber)
        {
            AccountNumber = accountNumber;
        }
        public string AccountNumber { get; set; }
    }
}
