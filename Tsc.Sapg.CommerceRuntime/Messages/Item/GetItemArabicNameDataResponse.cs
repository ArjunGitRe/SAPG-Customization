using Microsoft.Dynamics.Commerce.Runtime.Messages;
using System;
using System.Collections.Generic;
using System.Text;

namespace Tsc.Sapg.CommerceRuntime.Messages.Item
{
    public class GetItemArabicNameDataResponse : Response
    {
        public GetItemArabicNameDataResponse(string arabicName)
        {
            this.ArabicName = arabicName;
        }
        public  string ArabicName { get; set; }
        

    }
}
