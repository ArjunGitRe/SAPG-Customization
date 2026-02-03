using Microsoft.Dynamics.Commerce.Runtime.Messages;
using System;
using System.Collections.Generic;
using System.Text;
using Tsc.Sapg.CommerceRuntime.Model;

namespace Tsc.Sapg.CommerceRuntime.Messages.Item
{
    public class GetItemNameForProductsDataResponse:Response
    {
        public GetItemNameForProductsDataResponse(List<ItemName> productName)
        {
            this.ProductName = productName;
        }
        public  List<ItemName> ProductName { get; set; }
    }
}
