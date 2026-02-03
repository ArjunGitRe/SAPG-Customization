using Microsoft.Dynamics.Commerce.Runtime;
using Microsoft.Dynamics.Commerce.Runtime.Messages;
using System;
using System.Collections.Generic;
using System.Text;
using Tsc.Sapg.CommerceRuntime.Models.ThresholdVouchers;

namespace Tsc.Sapg.CommerceRuntime.Messages.ThresholdVoucher.Data
{
    public class GetThresholdVoucherTiersDataResponse: Response
    {
        public GetThresholdVoucherTiersDataResponse(PagedResult<ThresholdVoucherTier> thresholdVoucherTiers)
        {
            this.ThresholdVoucherTiers = thresholdVoucherTiers;
        }

        public PagedResult<ThresholdVoucherTier> ThresholdVoucherTiers { get; set; }

    }
}
