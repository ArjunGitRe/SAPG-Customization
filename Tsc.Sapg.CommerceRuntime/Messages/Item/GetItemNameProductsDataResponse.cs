using Microsoft.Dynamics.Commerce.Runtime.Messages;
using System;
using System.Collections.Generic;
using System.Text;
using Tsc.Sapg.CommerceRuntime.Model;

namespace Tsc.Sapg.CommerceRuntime.Messages.Item
{
    public class GetItemNameProductsDataResponse:Response
    {
        public GetItemNameProductsDataResponse(List<ItemName> productName)
        {
            ProductName = productName;
        }
        public List<ItemName> ProductName { get; set; }
    }
}
