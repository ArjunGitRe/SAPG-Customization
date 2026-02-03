using Microsoft.Dynamics.Commerce.Runtime.Messages;
using System;
using System.Collections.Generic;
using System.Text;

namespace Tsc.Sapg.CommerceRuntime.Messages.GetPhoneNumber
{
    public class CheckPhoneNumberExistsRequest:Request
    {
        public CheckPhoneNumberExistsRequest(string phone)
        {
         this.Phone = phone;
        }
        public string Phone { get; set; }
    }
}
