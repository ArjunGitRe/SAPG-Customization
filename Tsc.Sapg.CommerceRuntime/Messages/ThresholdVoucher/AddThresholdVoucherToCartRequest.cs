using Microsoft.Dynamics.Commerce.Runtime.Messages;
using System;
using System.Collections.Generic;
using System.Text;

namespace Tsc.Sapg.CommerceRuntime.Messages.ThresholdVoucher
{
    public class AddThresholdVoucherToCartRequest: Request
    {
        public AddThresholdVoucherToCartRequest(string voucherCode, string cartId)
        {
            this.VoucherCode = voucherCode;
            this.CartId = cartId;
        }


        public string VoucherCode { get; set; }
        public string CartId { get; set; }

    }
}
