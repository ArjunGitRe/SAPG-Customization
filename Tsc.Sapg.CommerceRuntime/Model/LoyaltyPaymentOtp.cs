using Microsoft.Dynamics.Commerce.Runtime.ComponentModel.DataAnnotations;
using Microsoft.Dynamics.Commerce.Runtime.DataModel;
using System;
using System.Collections.Generic;
using SystemAnnotations = System.ComponentModel.DataAnnotations;
using System.Runtime.Serialization;
using System.Text;

namespace Tsc.Sapg.CommerceRuntime.Model
{
    [DataContract]
    public class LoyaltyPaymentOtp: CommerceEntity
    {
        const string IdColumn = "RECID";
        const string TransactionIdColumn = "TRANSACTIONID";
        const string CustomerIdColumn = "CUSTOMERID";
        const string LoyaltyCardIdColumn = "CARDNUMBER";
        const string AmountPaidColumn = "AMOUNDPAID";
        const string OtpColumn = "OTP";
        const string TerminalIdColumn = "TERMINALID";
        const string StoreIdColumn = "STOREID";
        const string DataAreaIdColumn = "DATAAREAID";
        const string CreatedDateColumn = "CREATEDDATE";
        const string CreatedStaffColumn = "CREATEDSTAFF";
        const string OtpValidatedColumn = "OTPVALIDATED";

        public LoyaltyPaymentOtp(): base("LoyaltyPaymentOtp")
        {

        }

        [DataMember]
        [SystemAnnotations.Key]
        [Column(IdColumn)]
        public long Id 
        { 
            get {
                return (long)this[IdColumn];
            } 
            set {
                this[IdColumn] = value;
            } 
        }

        [DataMember]
        [Column(TransactionIdColumn)]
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

        [DataMember]
        [Column(CustomerIdColumn)]
        public string CustomerId
        {
            get
            {
                return (string)this[CustomerIdColumn];
            }
            set
            {
                this[CustomerIdColumn] = value;
            }
        }

        [DataMember]
        [Column(LoyaltyCardIdColumn)]
        public string LoyaltyCardId
        {
            get
            {
                return (string)this[LoyaltyCardIdColumn];
            }
            set
            {
                this[LoyaltyCardIdColumn] = value;
            }
        }

        [DataMember]
        [Column(AmountPaidColumn)]
        public decimal AmountPaid
        {
            get
            {
                return (decimal)this[AmountPaidColumn];
            }
            set
            {
                this[AmountPaidColumn] = value;
            }
        }

        [DataMember]
        [Column(OtpColumn)]
        public string Otp
        {
            get
            {
                return (string)this[OtpColumn];
            }
            set
            {
                this[OtpColumn] = value;
            }
        }

        [DataMember]
        [Column(TerminalIdColumn)]
        public string TerminalId
        {
            get
            {
                return (string)this[TerminalIdColumn];
            }
            set
            {
                this[TerminalIdColumn] = value;
            }
        }

        [DataMember]
        [Column(StoreIdColumn)]
        public string StoreId
        {
            get
            {
                return (string)this[StoreIdColumn];
            }
            set
            {
                this[StoreIdColumn] = value;
            }
        }

        [DataMember]
        [Column(DataAreaIdColumn)]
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


        [DataMember]
        [Column(CreatedDateColumn)]
        public DateTime CreatedDate
        {
            get
            {
                if(this[CreatedDateColumn] == null)
                {
                    return DateTime.Parse("1900-01-01");
                }
                return (DateTime)this[CreatedDateColumn];
            }
            set
            {
                this[CreatedDateColumn] = value;
            }
        }

        [DataMember]
        [Column(CreatedStaffColumn)]
        public string CreatedStaff
        {
            get
            {
                return (string)this[CreatedStaffColumn];
            }
            set
            {
                this[CreatedStaffColumn] = value;
            }
        }

        [DataMember]
        [Column(OtpValidatedColumn)]
        public bool OtpValidated
        {
            get
            {
                return (bool)this[OtpValidatedColumn];
            }
            set
            {
                this[OtpValidatedColumn] = value;
            }
        }
    }
}
