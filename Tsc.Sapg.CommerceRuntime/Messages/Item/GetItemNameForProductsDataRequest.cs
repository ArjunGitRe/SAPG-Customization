using Microsoft.Dynamics.Commerce.Runtime.Messages;
using System;
using System.Collections.Generic;
using System.Text;

namespace Tsc.Sapg.CommerceRuntime.Messages.Item
{
    public class GetItemNameForProductsDataRequest:Request
    {
        public GetItemNameForProductsDataRequest(List<long> productIds)
        {
            this.ProductIds = productIds;
        }
        public List<long> ProductIds { get; set; }
    }
}
