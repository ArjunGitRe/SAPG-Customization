using Microsoft.Dynamics.Commerce.Runtime.Messages;
using System;
using System.Collections.Generic;
using System.Text;
using Tsc.Sapg.CommerceRuntime.Model;

namespace Tsc.Sapg.CommerceRuntime.Messages.ArabicNameList
{
    public class GetArabicDescriptionListResponse : Response
    {
        public GetArabicDescriptionListResponse(List<ItemNamesArabic> productName)
        {
            this.ProductName = productName;
        }
        public List<ItemNamesArabic> ProductName { get; set; }
    }
}
