using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Dynamics.Commerce.Runtime.Messages;
using System.Runtime.Serialization;
using Tsc.Sapg.CommerceRuntime.Model;

namespace Tsc.Sapg.CommerceRuntime.Messages.GetStaffDiscountMessage
{
    [DataContract]
    public sealed class GetStaffDiscountResponse:Response
    {
        public GetStaffDiscountResponse(Model.StaffDiscount discount)
        {
            this.Discount = discount;
        }

        [DataMember]
        public Model.StaffDiscount Discount { get; private set; }


    }
}
