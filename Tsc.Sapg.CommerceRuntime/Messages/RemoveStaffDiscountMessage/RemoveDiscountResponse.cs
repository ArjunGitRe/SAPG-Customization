using Microsoft.Dynamics.Commerce.Runtime.Messages;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Tsc.Sapg.CommerceRuntime.Messages.RemoveStaffDiscountMessage
{
    [DataContract]
    public class RemoveDiscountResponse : Response
    {
        public RemoveDiscountResponse(string status)
        {
            this.Status = status;
        }

        [DataMember]
        public string Status { get; set; }
    }
}
