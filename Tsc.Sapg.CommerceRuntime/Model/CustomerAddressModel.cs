using Microsoft.Dynamics.Commerce.Runtime.DataModel;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Runtime.Serialization;
using System.Text;

namespace Tsc.Sapg.CommerceRuntime.Model
{
    public class CustomerAddressModel : CommerceEntity
    {
        private const string CityColumn = "CITY";
        private const string CountryColumn = "COUNTY";
        private const string StateColumn = "STATE";
        private const string StreetColumn = "STREET";
        private const string AddressColumn = "ADDRESS";
        public CustomerAddressModel() : base("CustomerAddressModel")
        {
        }
        [Key]
        [DataMember]
        [Column(CityColumn)]

        public string CITY
        {
            get { return (string)this[CityColumn]; }
            set { this[CityColumn] = value; }
        }
        [DataMember]
        [Column(CountryColumn)]

        public string COUNTY
        {
            get { return (string)this[CountryColumn]; }
            set { this[CountryColumn] = value; }
        }
        [DataMember]
        [Column(StateColumn)]

        public string STATE
        {
            get { return (string)this[StateColumn]; }
            set { this[StateColumn] = value; }
        }

        [DataMember]
        [Column(StreetColumn)]

        public string STREET
        {
            get { return (string)this[StreetColumn]; }
            set { this[StreetColumn] = value; }
        }

        [DataMember]
        [Column(AddressColumn)]

        public string ADDRESS
        {
            get { return (string)this[AddressColumn]; }
            set { this[AddressColumn] = value; }
        }



    
    }
}
