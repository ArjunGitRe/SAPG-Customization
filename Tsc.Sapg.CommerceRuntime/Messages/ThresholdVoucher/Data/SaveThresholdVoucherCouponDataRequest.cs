using Microsoft.Dynamics.Commerce.Runtime.Messages;
using System;
using System.Collections.Generic;
using System.Text;
using Tsc.Sapg.CommerceRuntime.Models.ThresholdVouchers;

namespace Tsc.Sapg.CommerceRuntime.Messages.ThresholdVoucher.Data
{
    public class SaveThresholdVoucherCouponDataRequest: Request
    {
        public SaveThresholdVoucherCouponDataRequest(ThresholdVoucherCoupon voucherCoupon)
        {
            this.VoucherCoupon = voucherCoupon;
        }

        public ThresholdVoucherCoupon VoucherCoupon { get; set; }

    }
}
