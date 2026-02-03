using Microsoft.Dynamics.Commerce.Runtime.Messages;
using System;
using System.Collections.Generic;
using System.Runtime.Serialization;
using System.Text;
using Tsc.Sapg.CommerceRuntime.Models.ThresholdVouchers;

namespace Tsc.Sapg.CommerceRuntime.Messages.ThresholdVoucher.Data
{
    [DataContract]
    public class GetThresholdVoucherCouponByVoucherCodeDataResponse: Response
    {
        public GetThresholdVoucherCouponByVoucherCodeDataResponse(ThresholdVoucherCoupon coupon)
        {
            this.Coupon = coupon;
        }

        [DataMember]
        public ThresholdVoucherCoupon Coupon { get; set; }

    }
}
