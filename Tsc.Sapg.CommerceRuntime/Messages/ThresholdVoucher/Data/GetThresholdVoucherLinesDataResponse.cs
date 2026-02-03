using Microsoft.Dynamics.Commerce.Runtime;
using Microsoft.Dynamics.Commerce.Runtime.Messages;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Text;
using Tsc.Sapg.CommerceRuntime.Models.ThresholdVouchers;

namespace Tsc.Sapg.CommerceRuntime.Messages.ThresholdVoucher.Data
{
    public class GetThresholdVoucherLinesDataResponse: Response
    {
        public GetThresholdVoucherLinesDataResponse(PagedResult<ThresholdVoucherLine> thresholdVoucherLines)
        {
            this.ThresholdVoucherLines = thresholdVoucherLines;
        }

        public PagedResult<ThresholdVoucherLine> ThresholdVoucherLines { get; set; }

    }
}
