using Microsoft.Dynamics.Commerce.Runtime.Messages;
using System;
using System.Collections.Generic;
using System.Text;

namespace Tsc.Sapg.CommerceRuntime.Messages.SmsForOldCustomers
{
    public class SendSMSForOldCustomersRequest:Request
    {
        public SendSMSForOldCustomersRequest(string accountNumber)
        {
           this.AccountNumber = accountNumber;
        }
        public string AccountNumber { get; set; }
    }
}
