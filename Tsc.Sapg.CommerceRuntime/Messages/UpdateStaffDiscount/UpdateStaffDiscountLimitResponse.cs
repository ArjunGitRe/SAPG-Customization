using Microsoft.Dynamics.Commerce.Runtime.Messages;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Tsc.Sapg.CommerceRuntime.Messages.UpdateStaffDiscount
{
    [DataContract]
    public class UpdateStaffDiscountLimitResponse : Response
    {
        public UpdateStaffDiscountLimitResponse(string status, string message)
        {
            this.Status = status;
            this.Message = message;
        }

        [DataMember]
        public string Status { get; private set; }

        [DataMember]
        public string Message { get; private set; }
    }
}
