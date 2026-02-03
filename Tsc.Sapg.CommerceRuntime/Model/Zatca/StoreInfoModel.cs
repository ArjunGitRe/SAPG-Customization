using Microsoft.Dynamics.Commerce.Runtime.DataModel;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Runtime.Serialization;
using System.Text;

namespace Tsc.Sapg.CommerceRuntime.Model.Zatca
{
    public class StoreInfoModel: CommerceEntity
    {
        private const string storeNameColumn = "STORENAME";
        private const string storeNumberColumn = "STORENUMBER";
        private const string countryCodeColumn = "ISOCODE";
        private const string districtColumn = "DICTRICTNAME";
        private const string postalCodeColumn = "ZIPCODE";
        private const string cityColumn = "CITY";
        private const string streetColumn = "STREET";
        private const string buildingNumberColumn = "STOREADDRESS";
       
        public StoreInfoModel():base("StoreInfoModel")
        {

        }
        [DataMember]
        [Column(storeNameColumn)]
        public string StoreName
        {
            get { return (string)this[storeNameColumn]; }
            set { this[storeNameColumn] = value; }
        }
        [DataMember]
        [Column(storeNumberColumn)]
        public string StoreNumber
        {
            get { return (string)this[storeNumberColumn]; }
            set { this[storeNumberColumn] = value; }
        }
        [DataMember]
        [Column(countryCodeColumn)]
        public string ISOCODE
        {
            get { return (string)this[countryCodeColumn]; }
            set { this[countryCodeColumn] = value; }
        }
        [DataMember]
        [Column(districtColumn)]
        public string DICTRICTNAME
        {
            get { return (string)this[districtColumn]; }
            set { this[districtColumn] = value; }
        }
        [DataMember]
        [Column(postalCodeColumn)]
        public string ZIPCODE
        {
            get { return (string)this[postalCodeColumn]; }
            set { this[postalCodeColumn] = value; }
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
        [Column(buildingNumberColumn)]
        public string STOREADDRESS
        {
            get { return (string)this[buildingNumberColumn]; }
            set { this[buildingNumberColumn] = value; }
        }
    }
}
