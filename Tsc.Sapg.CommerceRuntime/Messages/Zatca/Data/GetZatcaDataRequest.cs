using Microsoft.Dynamics.Commerce.Runtime.Messages;
using System;
using System.Collections.Generic;
using System.Text;

namespace Tsc.Sapg.CommerceRuntime.Messages.Zatca.Data
{
    public class GetZatcaDataRequest:Request
    {
        public GetZatcaDataRequest(string searchText,int size,int skip)
        {
            Size = size;
            Skip = skip;
            SearchText = searchText;
           
        }
        public int Size { get; set; }
        public int Skip { get; set; }
        public string SearchText { get; set; }
  
    }
}
