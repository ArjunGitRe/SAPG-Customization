using Microsoft.Dynamics.Commerce.Runtime;
using Microsoft.Dynamics.Commerce.Runtime.DataModel;
using Microsoft.Dynamics.Commerce.Runtime.Messages;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Runtime.Serialization;
using System.Text;
using Tsc.Sapg.CommerceRuntime.Model;

namespace Tsc.Sapg.CommerceRuntime.Messages.PhonePrefix
{
    [DataContract]
    public class GetMobileNumberCountryCodesResponse:Response
    {
        
        public GetMobileNumberCountryCodesResponse(Collection<Model.CountryCode> countryCodes)
        {
            this.CountryCode = countryCodes;
        }
        [DataMember]
        public Collection<Model.CountryCode> CountryCode  { get; set; }
        
    }
}
