using Microsoft.Dynamics.Commerce.Runtime.DataModel;
using Microsoft.Dynamics.Commerce.Runtime.Messages;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Runtime.Serialization;
using System.Text;

namespace Tsc.Sapg.CommerceRuntime.Messages.ThresholdVoucher
{
    [DataContract]
    public class CalculateCartThresholdVoucherResponse: Response
    {
        public CalculateCartThresholdVoucherResponse(bool hasVoucher, decimal voucherAmount, ReadOnlyCollection<Receipt> receipts = null)
        {
            this.HasVoucher = hasVoucher;
            this.VoucherAmount = voucherAmount;
            if(receipts == null)
            {
                List<Receipt> receipt = new List<Receipt>();
                receipts = new ReadOnlyCollection<Receipt>(receipt);
            }
            this.Receipts = receipts;
        }

        [DataMember]
        public bool HasVoucher { get; set; }

        [DataMember]
        public decimal VoucherAmount { get; set; }

        [DataMember]
        public ReadOnlyCollection<Receipt> Receipts { get; set; }
    }
}
