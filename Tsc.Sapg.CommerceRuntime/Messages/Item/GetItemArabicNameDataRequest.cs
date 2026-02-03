using Microsoft.Dynamics.Commerce.Runtime.Messages;
using System;
using System.Collections.Generic;
using System.Text;

namespace Tsc.Sapg.CommerceRuntime.Messages.Item
{
    public class GetItemArabicNameDataRequest:Request
    {
        public GetItemArabicNameDataRequest(long productId)
        {
            this.ProductId = productId;
        }
        public long ProductId { get; set; }
    }
}
