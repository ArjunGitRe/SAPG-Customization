using Microsoft.Dynamics.Commerce.Runtime.DataModel;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Runtime.Serialization;
using System.Text;

namespace Tsc.Sapg.CommerceRuntime.Model
{
    public class LoyaltyDiscountMapping : CommerceEntity
    {
        public const string TypeIdColumn = "Typeid";
        public const string DescriptionColum = "Description";
        public const string DataAreaIdColumn = "Dataareaid";
        public const string RecIdColumn = "Recid";
        public const string AffiliationColumn = "Affiliation";
        public const string SmsTemplateColumn = "Smstemplate";
        public LoyaltyDiscountMapping() : base("TSCLOYALTYDISCOUNTMAPPINGTABLE")
        {
        }

        [Key]
        [Column(TypeIdColumn)]
        [DataMember]
        public int TypeId
        {
            get
            {
                return (int)this[TypeIdColumn];
            }
            set
            {
                this[TypeIdColumn] = value;
            }
        }

        [Column(DescriptionColum)]
        [DataMember]
        public string Description
        {
            get
            {
                return (string)this[DescriptionColum];
            }
            set
            {
                this[DescriptionColum] = value;
            }
        }

        [Column(DataAreaIdColumn)]
        [DataMember]
        public string DataAreaID
        {
            get
            {
                return (string)this[DataAreaIdColumn];
            }
            set
            {
                this[DataAreaIdColumn] = value;
            }
        }

        [Column(RecIdColumn)]
        [DataMember]
        public long RecId
        {
            get
            {
                return (long)this[RecIdColumn];
            }
            set
            {
                this[RecIdColumn] = value;
            }
        }

        [Column(AffiliationColumn)]
        [DataMember]
        public string Affiliation
        {
            get
            {
                return (string)this[AffiliationColumn];
            }
            set
            {
                this[AffiliationColumn] = value;
            }
        }

        [Column(SmsTemplateColumn)]
        [DataMember]
        public string SmsTemplate
        {
            get
            {
                return (string)this[SmsTemplateColumn];
            }
            set
            {
                this[SmsTemplateColumn] = value;
            }
        }


    }

}
