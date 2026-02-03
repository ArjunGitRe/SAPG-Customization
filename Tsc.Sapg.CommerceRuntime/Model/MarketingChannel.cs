using Microsoft.Dynamics.Commerce.Runtime.ComponentModel.DataAnnotations;
using Microsoft.Dynamics.Commerce.Runtime.DataModel;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Runtime.Serialization;
using System.Text;

namespace Tsc.Sapg.CommerceRuntime.Model
{
    public class MarketingChannel: CommerceEntity
    {
        public const string DescriptionColumn = "Description";
        public const string TypeIdColumn = "TypeId";
        public const string DataAreaColumn = "DataAreaId";
        public const string RecVersionColumn = "RecVersion";
        public const string RecIdColumn = "RecId";
        public MarketingChannel():base("SMMACTIVITYTYPEGROUP")
        {
            
        }
        [Column(DescriptionColumn)]
        [DataMember]
        public string Description
        {
            get
            {
                return (string)this[DescriptionColumn];
            }

            set
            {
                this[DescriptionColumn] = value;
            }
        }
        [System.ComponentModel.DataAnnotations.Key]
        [Column(TypeIdColumn)]
        [DataMember]
        public string TypeId
        {
            get
            {
                return (string)this[TypeIdColumn];
            }

            set
            {
                this[TypeIdColumn] = value;
            }
        }
        [Column(DataAreaColumn)]
        [DataMember]
        public string DataAreaId
        {
            get
            {
                return (string)this[DataAreaColumn];
            }

            set
            {
                this[DataAreaColumn] = value;
            }
        }
        [Column(RecVersionColumn)]
        [DataMember]
        public string RecVersion
        {
            get
            {
                return (string)this[RecVersionColumn];
            }

            set
            {
                this[RecVersionColumn] = value;
            }
        }
        [Column(RecIdColumn)]
        [DataMember]
        public string RecId
        {
            get
            {
                return (string)this[RecIdColumn];
            }

            set
            {
                this[RecIdColumn] = value;
            }
        }
    }
}
