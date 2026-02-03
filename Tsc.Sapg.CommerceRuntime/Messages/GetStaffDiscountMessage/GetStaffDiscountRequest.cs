using Microsoft.Dynamics.Commerce.Runtime.Messages;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Tsc.Sapg.CommerceRuntime.Messages.GetStaffDiscountMessage
{
    [DataContract]
    public class GetStaffDiscountRequest : Request
    {
        public GetStaffDiscountRequest(string staffId)
        {
            this.StaffId = staffId;
        }

        [DataMember]
        public string StaffId { get; private set; }


    }
}
