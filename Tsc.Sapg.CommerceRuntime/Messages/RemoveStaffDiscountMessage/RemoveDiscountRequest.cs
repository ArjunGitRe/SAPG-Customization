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
    public class RemoveDiscountRequest : Request
    {
        public RemoveDiscountRequest(string cartid, string couponCode)
        {
            this.CartId = cartid;
            this.CouponCode = couponCode;
        }

        [DataMember]
        public string CartId { get; set; }

        [DataMember]
        public string CouponCode { get; set; }
    }
}
