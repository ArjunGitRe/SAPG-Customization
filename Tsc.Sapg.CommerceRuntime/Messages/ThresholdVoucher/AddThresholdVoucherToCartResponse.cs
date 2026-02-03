using Microsoft.Dynamics.Commerce.Runtime.Messages;
using System;
using System.Collections.Generic;
using System.Text;

namespace Tsc.Sapg.CommerceRuntime.Messages.ThresholdVoucher
{
    public class AddThresholdVoucherToCartResponse: Response
    {
        public AddThresholdVoucherToCartResponse(bool redeemed, string message)
        {
            this.Redeemed = redeemed;
            this.Message = message;
        }

        public bool Redeemed { get; set; }
        public string Message { get; set; }

    }
}
