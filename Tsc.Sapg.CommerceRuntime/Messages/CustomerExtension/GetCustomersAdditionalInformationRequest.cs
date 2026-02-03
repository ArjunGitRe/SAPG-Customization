using Microsoft.Dynamics.Commerce.Runtime.Messages;
using System;
using System.Collections.Generic;
using System.Text;

namespace Tsc.Sapg.CommerceRuntime.Messages.CustomerExtension
{
    public class GetCustomersAdditionalInformationRequest:Request
    {
        public GetCustomersAdditionalInformationRequest(List<string> accountNumbers)
        {
            this.AccountNumbers = accountNumbers;
        }
        public List<string> AccountNumbers { get; set; }
    }
}
