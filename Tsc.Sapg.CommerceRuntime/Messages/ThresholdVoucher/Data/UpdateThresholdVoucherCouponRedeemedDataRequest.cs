using Microsoft.Dynamics.Commerce.Runtime.Messages;
using System;
using System.Collections.Generic;
using System.Text;

namespace Tsc.Sapg.CommerceRuntime.Messages.ThresholdVoucher.Data
{
    public class UpdateThresholdVoucherCouponRedeemedDataRequest: Request
    {
        public UpdateThresholdVoucherCouponRedeemedDataRequest(string voucherCode)
        {
            this.VoucherCode = voucherCode;
        }

        public string VoucherCode { get; set; }

    }
}
