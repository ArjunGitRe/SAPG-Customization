using Microsoft.Dynamics.Commerce.Runtime;
using Microsoft.Dynamics.Commerce.Runtime.Messages;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Runtime.Serialization;
using System.Text;
using Tsc.Sapg.CommerceRuntime.Model;

namespace Tsc.Sapg.CommerceRuntime.Messages.Country
{
    [DataContract]
    public class GetCountryRegionsDataResponse:Response
    {
        public GetCountryRegionsDataResponse(Collection<CountryRegion>countryRegions)
        {
            this.CountryRegions = countryRegions;
        }
        [DataMember]
        public Collection<CountryRegion> CountryRegions { get; set; }
    }
}
