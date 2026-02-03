using Microsoft.Dynamics.Commerce.Runtime.Messages;
using System;
using System.Collections.Generic;
using System.Text;

namespace Tsc.Sapg.CommerceRuntime.Messages.ThresholdVoucher.Data
{
    public class GetThresholdVoucherByPriceGroupIdDataRequest: Request
    {
        public GetThresholdVoucherByPriceGroupIdDataRequest(string priceGroupId)
        {
            this.PriceGroupId = priceGroupId;
        }

        public string PriceGroupId { get; set; }

    }
}
