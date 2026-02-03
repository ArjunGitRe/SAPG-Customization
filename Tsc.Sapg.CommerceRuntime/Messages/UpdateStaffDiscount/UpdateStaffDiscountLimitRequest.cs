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
    public class UpdateStaffDiscountLimitRequest : Request
    {
        public UpdateStaffDiscountLimitRequest(string staffId, decimal discountAmount, string transactionId, decimal transactionAmount)
        {
            this.StaffId = staffId;
            this.DiscountAmount = discountAmount;
            this.TransactionId = transactionId;
            this.TransactionAmount = transactionAmount;
        }

        [DataMember]
        public string StaffId { get; private set; }

        [DataMember]
        public decimal DiscountAmount { get; private set; }

        [DataMember]
        public string TransactionId { get; private set; }

        [DataMember]
        public decimal TransactionAmount { get; private set; }

    }
}
