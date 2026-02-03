using Microsoft.Dynamics.Commerce.Runtime.DataModel;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Runtime.Serialization;
using System.Text;

namespace Tsc.Sapg.CommerceRuntime.Model.Zatca
{
    public class ZatcaCustomerModel: CommerceEntity
    {
        private const string firstNameColumn = "FIRSTNAME";
        private const string cityColumn = "CITY";
        private const string streetColumn = "STREET";
        private const string countryCodeColumn = "COUNTRYREGIONID";
        private const string postalCodeColumn = "ZIPCODE";
        public ZatcaCustomerModel():base("ZatcaCustomerModel")
        {
        }
        [DataMember]
        [Column(firstNameColumn)]
        public string FIRSTNAME
        {
            get { return (string)this[firstNameColumn]; }
            set { this[firstNameColumn] = value; }
        }
        [DataMember]
        [Column(cityColumn)]
        public string CITY
        {
            get { return (string)this[cityColumn]; }
            set { this[cityColumn] = value; }
        }
        [DataMember]
        [Column(streetColumn)]
        public string STREET
        {
            get { return (string)this[streetColumn]; }
            set { this[streetColumn] = value; }
        }
        [DataMember]
        [Column(countryCodeColumn)]
        public string COUNTRYREGIONID
        {
            get { return (string)this[countryCodeColumn]; }
            set { this[countryCodeColumn] = value; }
        }
        [DataMember]
        [Column(postalCodeColumn)]
        public string ZIPCODE
        {
            get { return (string)this[postalCodeColumn]; }
            set { this[postalCodeColumn] = value; }
        }
       
    }
}
