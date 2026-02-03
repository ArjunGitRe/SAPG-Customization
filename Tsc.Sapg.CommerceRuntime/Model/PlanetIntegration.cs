using Microsoft.Dynamics.Commerce.Runtime.DataModel;
using System;
using System.Collections.Generic;
using System.Text;
using System.Runtime.Serialization;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Numerics;
//using Microsoft.Dynamics.Commerce.Runtime.ComponentModel.DataAnnotations;

namespace Tsc.Sapg.CommerceRuntime.Model
{
    public class PlanetIntegration:CommerceEntity
    {
        public const string FirstNameColumn = "FirstName";
        public const string LastNameColumn = "LastName";
        public const string DObColumn = "BirthDate";
        public const string GenderColumn = "Gender";
        public const string NationColumn = "Nationality";
        public const string ResidentColumn = "CountryOfResidence";
        public const string PhoneColumn = "PhoneNumber";
        public const string DocTypeColumn = "ShopperIdentityDocumentType";
        public const string DocNumColumn = "ShopperIdentityDocumentNumber";
        public const string ExpDateColumn = "ShopperIdentityDocumentExpirationDate";
        public const string DocIssueColumn = "ShopperIdentityDocumentIssuedBy";
        public const string TaxRefundColumn = "TaxRefundCode";
        public const string ChannelColumn = "Channel";
        public const string DataAreaIdColumn = "DataAreaId";
        public const string RecIdColumn = "Recid";
        public const string TransactionIdColumn = "TransactionId";
        public const string StatusColumn = "Status";
        public PlanetIntegration():base("PlanetIntegration")
        {  
        }

        [Column(FirstNameColumn)]
        [DataMember]
        public string FirstName
        { 
            get 
            {
                return (string)this[FirstNameColumn];
            }
            set 
            {
                this[FirstNameColumn] = value;
            }
        }

        [Column(LastNameColumn)]
        [DataMember]
        public string LastName
        {
            get
            {
                return (string)this[LastNameColumn];
            }
            set
            {
                this[LastNameColumn] = value;
            }

        }

        [Column(DObColumn)]
        [DataMember]
        public DateTime BirthDate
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
        public string Gender
        {
            get
            {
                return (string)this[GenderColumn];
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

        [Column(ResidentColumn)]
        [DataMember]
        public string CountryOfResidence
        {
            get
            {
                return (string)this[ResidentColumn];
            }
            set
            {
                this[ResidentColumn] = value;
            }
        }

        [Column(PhoneColumn)]
        [DataMember]
        public string PhoneNumber
        {
            get
            {
                return (string)this[PhoneColumn];
            }
            set
            {
                this[PhoneColumn] = value;
            }
        }

        [Column(DocTypeColumn)]
        [DataMember]
        public string ShopperIdentityDocumentType
        {
            get
            {
                return (string)this[DocTypeColumn];
            }
            set
            {
                this[DocTypeColumn] = value;
            }
        }

        [Column(DocNumColumn)]
        [DataMember]
        public string ShopperIdentityDocumentNumber
        {
            get
            {
                return (string)this[DocNumColumn];
            }
            set
            {
                this[DocNumColumn] = value;
            }
        }

        [Column(ExpDateColumn)]
        [DataMember]
        public DateTime ShopperIdentityDocumentExpirationDate
        {
            get
            {
                return (DateTime)this[ExpDateColumn];
            }
            set
            {
                this[ExpDateColumn] = value;
            }
        }

        [Column(DocIssueColumn)]
        [DataMember]
        public string ShopperIdentityDocumentIssuedBy
        {
            get
            {
                return (string)this[DocIssueColumn];
            }
            set
            {
                this[DocIssueColumn] = value;
            }
        }

        [Column(TaxRefundColumn)]
        [DataMember]
        public string TaxRefundCode
        {
            get
            {
                return (string)this[TaxRefundColumn];
            }
            set
            {
                this[TaxRefundColumn] = value;
            }
        }
        [Column(ChannelColumn)]
        [DataMember]
        public long Channel
        {
            get
            {
                return (long)this[ChannelColumn];
            }
            set
            {
                this[ChannelColumn] = value;
            }
        }
        [Column(DataAreaIdColumn)]
        [DataMember]
        public string DataAreaId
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
        [Microsoft.Dynamics.Commerce.Runtime.ComponentModel.DataAnnotations.Key]
        [Key]
        [Column(RecIdColumn)]
        [DataMember]
        public long Recid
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

        [Column(TransactionIdColumn)]
        [DataMember]
        public string TransactionId
        {
            get
            {
                return (string)this[TransactionIdColumn];
            }
            set
            {
                this[TransactionIdColumn] = value;
            }
        }
        [Column(StatusColumn)]
        [DataMember]
        public string Status
        {
            get
            {
                return (string)this[StatusColumn];
            }
            set
            {
                this[StatusColumn] = value;
            }
        }
    }
}
