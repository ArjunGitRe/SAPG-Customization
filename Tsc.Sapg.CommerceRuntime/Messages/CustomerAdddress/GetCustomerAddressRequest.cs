using Microsoft.Dynamics.Commerce.Runtime.Messages;
using System;
using System.Collections.Generic;
using System.Text;

namespace Tsc.Sapg.CommerceRuntime.Messages.CustomerAdddress
{
    public class GetCustomerAddressRequest:Request
    {
        public GetCustomerAddressRequest(string accountNum)
        {
            this.AccountNum = accountNum;
        }
        public string AccountNum { get; set; }
    }
}
