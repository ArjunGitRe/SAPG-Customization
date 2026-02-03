using Microsoft.Dynamics.Commerce.Runtime.Messages;
using System;
using System.Collections.Generic;
using System.Text;

namespace Tsc.Sapg.CommerceRuntime.Messages.SmsForOldCustomers
{
    public class SendSMSForOldCustomersResponse:Response
    {
        public SendSMSForOldCustomersResponse(bool status)
        {
               this.Status = status;
        }
        public bool Status { get; set; }
    }
}
