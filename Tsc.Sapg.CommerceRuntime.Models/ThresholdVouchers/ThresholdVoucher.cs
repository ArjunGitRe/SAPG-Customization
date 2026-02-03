using Microsoft.Dynamics.Commerce.Runtime.ComponentModel.DataAnnotations;
using Microsoft.Dynamics.Commerce.Runtime.DataModel;
using System;
using System.Collections.Generic;
using System.Runtime.Serialization;
using System.Text;
using SystemAnnotation = System.ComponentModel.DataAnnotations;

namespace Tsc.Sapg.CommerceRuntime.Models.ThresholdVouchers
{
    public class ThresholdVoucher: CommerceEntity
    {
        public const string CurrencyCodeColumn = "CURRENCYCODE";
        public const string DescriptionColumn = "DESCRIPTION";
        public const string NameColumn = "NAME";
        public const string ValidFromColumn = "VALIDFROM";
        public const string ValidToColumn = "VALIDTO";
        public const string VoucherIdColumn = "VOUCHERID";
        public const string DataAreaIdColumn = "DATAAREAID";
        public const string RecIdColumn = "RECID";
        public const string ModifiedDateTimeColumn = "MODIFIEDDATETIME";
        public const string VoucherValidDaysColumn = "VOUCHERVALIDDAYS";

        public ThresholdVoucher(): base("ThresholdVoucher")
        {

        }

        [Column(CurrencyCodeColumn)]
        [DataMember]
        public string CurrencyCode
        {
            get
            {
                return (string)this[CurrencyCodeColumn];
            }

            set
            {
                this[CurrencyCodeColumn] = value;
            }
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

        [Column(NameColumn)]
        [DataMember]
        public string Name
        {
            get
            {
                return (string)this[NameColumn];
            }

            set
            {
                this[NameColumn] = value;
            }
        }

        [Column(ValidFromColumn)]
        [DataMember]
        public DateTimeOffset ValidFrom
        {
            get
            {
                return (DateTimeOffset)this[ValidFromColumn];
            }

            set
            {
                this[ValidFromColumn] = value;
            }
        }

        [Column(ValidToColumn)]
        [DataMember]
        public DateTimeOffset ValidTo
        {
            get
            {
                return (DateTimeOffset)this[ValidToColumn];
            }

            set
            {
                this[ValidToColumn] = value;
            }
        }

        [Column(VoucherIdColumn)]
        [DataMember]
        public string VoucherId
        {
            get
            {
                return (string)this[VoucherIdColumn];
            }

            set
            {
                this[VoucherIdColumn] = value;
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

        [SystemAnnotation.Key]
        [Column(RecIdColumn)]
        [DataMember]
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

        [Column(ModifiedDateTimeColumn)]
        [DataMember]
        public DateTimeOffset ModifiedDate
        {
            get
            {
                return (DateTimeOffset)this[ModifiedDateTimeColumn];
            }

            set
            {
                this[ModifiedDateTimeColumn] = value;
            }
        }

        [Column(VoucherValidDaysColumn)]
        [DataMember]
        public int ValidDays
        {
            get
            {
                return (int)this[VoucherValidDaysColumn];
            }

            set
            {
                this[VoucherValidDaysColumn] = value;
            }
        }

    }
}
