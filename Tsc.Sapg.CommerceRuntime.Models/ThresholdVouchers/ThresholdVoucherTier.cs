using Microsoft.Dynamics.Commerce.Runtime.ComponentModel.DataAnnotations;
using Microsoft.Dynamics.Commerce.Runtime.DataModel;
using System;
using System.Collections.Generic;
using System.Runtime.Serialization;
using System.Text;

namespace Tsc.Sapg.CommerceRuntime.Models.ThresholdVouchers
{
    public class ThresholdVoucherTier: CommerceEntity
    {
        public const string AmountThresholdColumn = "AMOUNTTHRESHOLD";
        public const string DiscountMethodColumn = "DISCOUNTMETHOD";
        public const string DiscountValueColumn = "DISCOUNTVALUE";
        public const string VoucherIdColumn = "VOUCHERID";
        public const string DataAreaIdColumn = "DATAAREAID";
        public const string RecIdColumn = "RECID";
        public const string MaxDiscountColumn = "MAXDISCOUNT";
        

        public ThresholdVoucherTier(): base("ThresholdVoucherTier")
        {

        }

        [Column(AmountThresholdColumn)]
        [DataMember]
        public decimal AmountThreshold
        {
            get
            {
                return (decimal)this[AmountThresholdColumn];
            }

            set
            {
                this[AmountThresholdColumn] = value;
            }
        }

        [IgnoreDataMember]
        public DiscountMethod DiscountMethod
        {
            get
            {
                return (DiscountMethod)DiscountMethodValue;
            }
        }

        [Column(DiscountMethodColumn)]
        [DataMember]
        public int DiscountMethodValue
        {
            get
            {
                return (int)this[DiscountMethodColumn];
            }

            set
            {
                this[DiscountMethodColumn] = value;
            }
        }

        //public ThresholdVoucherType DiscountMethod
        //{
        //    get
        //    {
        //        return (ThresholdVoucherType)this[DiscountMethodColumn];
        //    }
        //}

        [Column(DiscountValueColumn)]
        [DataMember]
        public decimal DiscountValue
        {
            get
            {
                return (decimal)this[DiscountValueColumn];
            }

            set
            {
                this[DiscountValueColumn] = value;
            }
        }

        [Column(MaxDiscountColumn)]
        [DataMember]
        public decimal MaxDiscount
        {
            get
            {
                return (decimal)this[MaxDiscountColumn];
            }

            set
            {
                this[MaxDiscountColumn] = value;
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

    }
}
