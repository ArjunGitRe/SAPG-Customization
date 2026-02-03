using Microsoft.Dynamics.Commerce.Runtime.DataModel;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Runtime.Serialization;
using System.Text;

namespace Tsc.Sapg.CommerceRuntime.Model
{
    [DataContract]
    public class CountryRegion : CommerceEntity
    {
        
        public const string CountryRegionColumn = "CountryRegionId";
        public const string IsoCodeColumn = "Isocode";
        public const string LongNameColumn = "LongName";
        public const string ShortNameColumn = "ShortName";
        public const string LanguageIdColumn = "LanguageId";
        public CountryRegion() : base("CountryRegion")
        {    
        }
        [Key]
        [Column(CountryRegionColumn)]
        [DataMember]
        public string CountryRegionId
        {
            get
            {
                return (string)this[CountryRegionColumn];
            }

            set
            {
                this[CountryRegionColumn] = value;
            }
        }
        [Column(IsoCodeColumn)]
        [DataMember]
        public string Isocode
        {
            get
            {
                return (string)this[IsoCodeColumn];
            }

            set
            {
                this[IsoCodeColumn] = value;
            }
        }
        [Column(LongNameColumn)]
        [DataMember]
        public string LongName
        {
            get
            {
                return (string)this[LongNameColumn];
            }

            set
            {
                this[LongNameColumn] = value;
            }
        }
        [Column(ShortNameColumn)]
        [DataMember]
        public string ShortName
        {
            get
            {
                return (string)this[ShortNameColumn];
            }

            set
            {
                this[ShortNameColumn] = value;
            }
        }
        [Column(LanguageIdColumn)]
        [DataMember]
        public string LanguageId
        {
            get
            {
                return (string)this[LanguageIdColumn];
            }

            set
            {
                this[LanguageIdColumn] = value;
            }
        }
    }
}
