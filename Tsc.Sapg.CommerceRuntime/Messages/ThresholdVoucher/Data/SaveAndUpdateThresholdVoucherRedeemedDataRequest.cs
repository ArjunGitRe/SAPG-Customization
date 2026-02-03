using Microsoft.Dynamics.Commerce.Runtime.DataModel;
using Microsoft.Dynamics.Commerce.Runtime.Messages;
using System;
using System.Collections.Generic;
using System.Text;

namespace Tsc.Sapg.CommerceRuntime.Messages.ThresholdVoucher.Data
{
    public class SaveAndUpdateThresholdVoucherRedeemedDataRequest:Request
    {
        public SaveAndUpdateThresholdVoucherRedeemedDataRequest(Cart cart)
        {
           this.Cart = cart;
        }
        public Cart Cart { get; set; }
    }
}
