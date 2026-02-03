using Microsoft.Dynamics.Commerce.Runtime.Messages;
using System;
using System.Collections.Generic;
using System.Runtime.Serialization;
using System.Text;

namespace Tsc.Sapg.CommerceRuntime.Messages.InternationalCustomerMessage
{
    [DataContract]
    public class InternationalCustomerCheckResponse:Response
    {
        public InternationalCustomerCheckResponse(bool isInternationalCustomer)
        {
            this.IsInternationalCustomer = isInternationalCustomer; 
        }

        [DataMember]
        public bool IsInternationalCustomer { get; set; } 
    }
}
