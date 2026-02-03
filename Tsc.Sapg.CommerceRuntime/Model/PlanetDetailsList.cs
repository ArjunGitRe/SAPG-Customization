using System;
using System.Collections.Generic;
using System.Runtime.Serialization;
using System.Text;

namespace Tsc.Sapg.CommerceRuntime.Model
{
    [DataContract]
    public class PlanetDetailsList
    {
        [DataMember]
        public List<PlanetDetails> customerDetails { get; set; }

    }
    public class PlanetDetails
    {
        
        [DataMember]
        public string FirstName { get; set; }
        [DataMember]
        public string LastName { get; set; }
        [DataMember]
        public string Gender { get; set; }
        [DataMember]
        public string Nationality { get; set; }
        [DataMember]
        public string CountryOfResidence { get; set; }
        [DataMember]
        public string PhoneNumber { get; set; }
        [DataMember]
        public string ShopperIdentityDocumentType { get; set; }
        [DataMember]
        public string ShopperIdentityDocumentNumber { get; set; }
        [DataMember]
        public string ShopperIdentityDocumentIssuedBy { get; set; }
        [DataMember]
        public string TaxRefundCode { get; set; }

    }
}
