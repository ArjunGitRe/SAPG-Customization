using Microsoft.Dynamics.Commerce.Runtime.DataModel;
using System;
using System.Collections.Generic;
using SystemAnnotation = System.ComponentModel.DataAnnotations;
using System.Text;
using System.Runtime.Serialization;
using Microsoft.Dynamics.Commerce.Runtime.ComponentModel.DataAnnotations;

namespace TSC.Extensions.Runtime.ItemCustomizations.SAPG.Model
{
    [DataContract]
    public class LoyaltyCustomerDiscountOtp : CommerceEntity
    {
        const string RecIdColumn = "RECID";
        const string CustomerIdColumn = "CUSTOMERID";
        const string OtpColumn = "OTP";
        const string OtpUsedColumn = "OTPUSED";
        const string CreatedStoreColumn = "CREATEDSTORE";
        const string CreatedTerminalColumn = "CREATEDTERMINAL";
        const string CreatedStaffColumn = "CREATEDSTAFF";
        const string AffiliationCodeColumn = "AFFILIATIONCODE";
        const string ResponseColumn = "RESPONSE";
        const string SmsSendColumn = "SMSSEND";
        const string UpdatedInBackOfficeColumn = "UPDATEDINBACKOFFICE";

        public LoyaltyCustomerDiscountOtp():base("LoyaltyCustomerDiscountOtp")
        {

        }


        [SystemAnnotation.Key]
        [DataMember]
        [Column(RecIdColumn)]
        public long Id 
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
        [Column(OtpUsedColumn)]
        public bool OtpUsed
        {
            get
            {
                return (bool)this[OtpUsedColumn];
            }
            set
            {
                this[OtpUsedColumn] = value;
            }
        }

        [DataMember]
        [Column(CreatedStoreColumn)]
        public string CreatedStore
        {
            get
            {
                return (string)this[CreatedStoreColumn];
            }
            set
            {
                this[CreatedStoreColumn] = value;
            }
        }

        [DataMember]
        [Column(CreatedTerminalColumn)]
        public string CreatedTerminal
        {
            get
            {
                return (string)this[CreatedTerminalColumn];
            }
            set
            {
                this[CreatedTerminalColumn] = value;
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
        [Column(AffiliationCodeColumn)]
        public string AffiliationCode
        {
            get
            {
                return (string)this[AffiliationCodeColumn];
            }
            set
            {
                this[AffiliationCodeColumn] = value;
            }
        }

        //[DataMember]
        //[Column(RecIdColumn)]
        [IgnoreDataMember]
        public string DataAreaId { get; set; }

        [DataMember]
        [Column(ResponseColumn)]
        public string Response
        {
            get
            {
                return (string)this[ResponseColumn];
            }
            set
            {
                this[ResponseColumn] = value;
            }
        }

        [DataMember]
        [Column(SmsSendColumn)]
        public bool SmsSend
        {
            get
            {
                return (bool)this[SmsSendColumn];
            }
            set
            {
                this[SmsSendColumn] = value;
            }
        }

        [DataMember]
        [Column(UpdatedInBackOfficeColumn)]
        public bool UpdatedInBackOffice
        {
            get
            {
                if(this[UpdatedInBackOfficeColumn] == null)
                {
                    return false;
                }
                return (bool)this[UpdatedInBackOfficeColumn];
            }
            set
            {
                this[UpdatedInBackOfficeColumn] = value;
            }
        }

    }
}
