using Microsoft.Dynamics.Commerce.Runtime;
using Microsoft.Dynamics.Commerce.Runtime.DataModel;
using Microsoft.Dynamics.Commerce.Runtime.Messages;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Runtime.Serialization;
using System.Text;

namespace Tsc.Sapg.CommerceRuntime.Messages.City
{
    [DataContract]
    public class GetAddressCityDataResponse:Response
    {
        public GetAddressCityDataResponse(IEnumerable<CityInfo>cityInfos)
        {
            this.CityInfos = cityInfos;
            
        }
        [DataMember]
        public IEnumerable<CityInfo> CityInfos { get; set; }
    }
}
