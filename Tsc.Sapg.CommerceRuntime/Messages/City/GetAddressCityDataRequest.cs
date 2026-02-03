using Microsoft.Dynamics.Commerce.Runtime.Messages;
using System;
using System.Collections.Generic;
using System.Text;

namespace Tsc.Sapg.CommerceRuntime.Messages.City
{
    public class GetAddressCityDataRequest:Request
    {
        public GetAddressCityDataRequest(string regionId)
        {
            this.RegionId = regionId;
        }
        public string RegionId { get; set; }
    }
}
