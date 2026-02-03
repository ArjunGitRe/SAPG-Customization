using Microsoft.Dynamics.Commerce.Runtime.ComponentModel.DataAnnotations;
using Microsoft.Dynamics.Commerce.Runtime.DataModel;
using System;
using System.Runtime.Serialization;

namespace Tsc.Sapg.CommerceRuntime.Model
{
    public class CustomerAdditionalInfomation:CommerceEntity
    {
        public const string AccountColumn = "ACCOUNTNUM";
        public const string DObColumn = "BIRTHDATE";
        public const string GenderColumn = "GENDER";
        public const string NationColumn = "NATIONALITY";
        public const string CityColumn = "CITY";
        public const string MarketingChannelColumn = "MARKETINGCHANNEL";
        public const string TrnColumn = "TRNNUMBER";
        public const string PromotionSmsColumn = "PROMOTIONSMS";
        public const string LoyaltyPromoColumn = "LOYALTYPROMOTION";
        public const string InterLoyaltyPromoColumn = "LOYALTYPROMOTIONINT";
        public const string PhonePrefixColumn = "PHONENUMBERPREFIX";
        public CustomerAdditionalInfomation():base("CustomerAdditionalInfomation")
        {        
        }

        [Column(AccountColumn)]
        [DataMember]
        public string AccountNumber 
        {
            get
            {
                return (string)this[AccountColumn];
            } 
            
            set
            {
                this[AccountColumn] = value;
            } 
        }

        [Column(DObColumn)]
        [DataMember]
        public DateTime DateOfBirth
        {
            get
            {
                return (DateTime)this[DObColumn];
            }

            set
            {
                this[DObColumn] = value;
            }
        }

        [Column(GenderColumn)]
        [DataMember]
        public int Gender
        {
            get
            {
                return (int)this[GenderColumn];
            }

            set
            {
                this[GenderColumn] = value;
            }
        }

        [Column(NationColumn)]
        [DataMember]
        public string Nationality
        {
            get
            {
                return (string)this[NationColumn];
            }

            set
            {
                this[NationColumn] = value;
            }
        }

        [Column(CityColumn)]
        [DataMember]
        public string City
        {
            get
            {
                return (string)this[CityColumn];
            }

            set
            {
                this[CityColumn] = value;
            }
        }

        [Column(MarketingChannelColumn)]
        [DataMember]
        public string MarketingChannel
        {
            get
            {
                return (string)this[MarketingChannelColumn];
            }

            set
            {
                this[MarketingChannelColumn] = value;
            }
        }

        [Column(TrnColumn)]
        [DataMember]
        public string TrnNumber
        {
            get
            {
                return (string)this[TrnColumn];
            }

            set
            {
                this[TrnColumn] = value;
            }
        }

        [Column(PromotionSmsColumn)]
        [DataMember]
        public int PromotionSms
        {
            get
            {
                return (int)this[PromotionSmsColumn];
            }

            set
            {
                this[PromotionSmsColumn] = value;
            }
        }

        [Column(LoyaltyPromoColumn)]
        [DataMember]
        public int LoyaltyPromotion
        {
            get
            {
                return (int)this[LoyaltyPromoColumn];
            }

            set
            {
                this[LoyaltyPromoColumn] = value;
            }
        }

        [Column(InterLoyaltyPromoColumn)]
        [DataMember]
        public int InternationalLoyaltyPromotion
        {
            get
            {
                return (int)this[InterLoyaltyPromoColumn];
            }

            set
            {
                this[InterLoyaltyPromoColumn] = value;
            }
        }


        [Column(PhonePrefixColumn)]
        [DataMember]
        public string PhonePrefix
        {
            get
            {
                return (string)this[PhonePrefixColumn];
            }

            set
            {
                this[PhonePrefixColumn] = value;
            }
        }

    }
}
