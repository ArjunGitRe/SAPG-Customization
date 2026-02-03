using Microsoft.Dynamics.Commerce.Runtime.Messages;
using System;
using System.Collections.Generic;
using System.Text;

namespace Tsc.Sapg.CommerceRuntime.Messages.ThresholdVoucher
{
    public class CalculateThresholdVoucherResponse: Response
    {
        public CalculateThresholdVoucherResponse(bool hasVoucher, decimal voucherAmount)
        {
            this.HasVoucher = hasVoucher;
            this.VoucherAmount = voucherAmount;
        }

        public bool HasVoucher { get; set; }
        public decimal VoucherAmount { get; set; }

    }
}
