using Microsoft.Dynamics.Commerce.Runtime.Messages;
using System;
using System.Collections.Generic;
using System.Text;

namespace Tsc.Sapg.CommerceRuntime.Messages.ThresholdVoucher.Data
{
    public class GetThresholdVoucherCouponByVoucherCodeDataRequest: Request
    {
        public GetThresholdVoucherCouponByVoucherCodeDataRequest(string voucherCode)
        {
            this.VoucherCode = voucherCode;
        }

        public string VoucherCode { get; set; }

    }
}
