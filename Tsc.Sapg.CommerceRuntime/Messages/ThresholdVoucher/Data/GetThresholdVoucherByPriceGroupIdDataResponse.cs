using Microsoft.Dynamics.Commerce.Runtime;
using Microsoft.Dynamics.Commerce.Runtime.Messages;
using System;
using System.Collections.Generic;
using System.Text;
using ThresholdVouchersModel = Tsc.Sapg.CommerceRuntime.Models.ThresholdVouchers;

namespace Tsc.Sapg.CommerceRuntime.Messages.ThresholdVoucher.Data
{
    public class GetThresholdVoucherByPriceGroupIdDataResponse : Response
    {
        public GetThresholdVoucherByPriceGroupIdDataResponse(ThresholdVouchersModel.ThresholdVoucher thresholdVoucher)
        {
            this.ThresholdVoucher = thresholdVoucher;
        }

        public ThresholdVouchersModel.ThresholdVoucher ThresholdVoucher { get; set; }

    }
}
