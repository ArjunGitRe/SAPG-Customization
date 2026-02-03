using Microsoft.Dynamics.Commerce.Runtime.Messages;
using System;
using System.Collections.Generic;
using System.Text;
using ThresholdVouchersModel = Tsc.Sapg.CommerceRuntime.Models.ThresholdVouchers;

namespace Tsc.Sapg.CommerceRuntime.Messages.ThresholdVoucher
{
    public class GetThresholdVoucherResponse: Response
    {
        public GetThresholdVoucherResponse(ThresholdVouchersModel.ThresholdVoucher thresholdVoucher)
        {
            this.ThresholdVoucher = thresholdVoucher;
        }

        public ThresholdVouchersModel.ThresholdVoucher ThresholdVoucher { get; set; }

    }
}
