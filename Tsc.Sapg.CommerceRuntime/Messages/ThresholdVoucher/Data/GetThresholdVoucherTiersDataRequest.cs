using Microsoft.Dynamics.Commerce.Runtime.Messages;
using System;
using System.Collections.Generic;
using System.Text;

namespace Tsc.Sapg.CommerceRuntime.Messages.ThresholdVoucher.Data
{
    public class GetThresholdVoucherTiersDataRequest : Request
    {
        public GetThresholdVoucherTiersDataRequest(string voucherId)
        {
            this.VoucherId = voucherId;
        }

        public string VoucherId { get; set; }

    }
}
