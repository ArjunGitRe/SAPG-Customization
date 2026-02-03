using Microsoft.Dynamics.Commerce.Runtime.Messages;
using System;
using System.Collections.Generic;
using System.Text;

namespace Tsc.Sapg.CommerceRuntime.Messages.GetPhoneNumber
{
    public class CheckPhoneNumberExistsResponse:Response
    {
        public CheckPhoneNumberExistsResponse(int count)
        {
            this.Count = count;
        }
        public int Count { get; set; }
    }
}
