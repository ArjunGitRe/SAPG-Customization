using Microsoft.Dynamics.Commerce.Runtime.Messages;
using System;
using System.Collections.Generic;
using System.Text;

namespace Tsc.Sapg.CommerceRuntime.Messages.Item
{
    public class GetItemNameProductsDataRequest:Request
    {
        public GetItemNameProductsDataRequest(List<long> productIds)
        {
            ProductIds = productIds;
        }
        public List<long> ProductIds { get; set; }
    }
}
