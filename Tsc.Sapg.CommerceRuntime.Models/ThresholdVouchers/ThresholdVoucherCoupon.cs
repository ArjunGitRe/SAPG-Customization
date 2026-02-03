using Microsoft.Dynamics.Commerce.Runtime.ComponentModel.DataAnnotations;
using Microsoft.Dynamics.Commerce.Runtime.DataModel;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Runtime.Serialization;
using System.Text;
using SystemAnnotation = System.ComponentModel.DataAnnotations;

namespace Tsc.Sapg.CommerceRuntime.Models.ThresholdVouchers
{
    public class ThresholdVoucherCoupon : CommerceEntity
    {
        public const string TransactionIdColumn = "TRANSACTIONID";
        public const string VoucherCodeColumn = "VOUCHERCODE";
        public const string VoucherAmountColumn = "VOUCHERAMOUNT";
        public const string VoucherValidityColumn = "VOUCHERVALIDITY";
        public const string VoucherRedeemedColumn = "VOUCHERREDEEMED";
        public const string StoreColumn = "STORE";
        public const string TerminalColumn = "TERMINAL";
        public const string DataAreaIdColumn = "DATAAREAID";
        public const string RecIdColumn = "RECID";
        public const string ModifiedDateTimeColumn = "MODIFIEDDATETIME";
        public const string CreatedDateTimeColumn = "CREATEDDATETIME";
        public const string CurrencyColumn = "CURRENCY";
        public const string RedeemedTransactionIdColumn = "REDEEMEDTRANSACTIONID";
        public const string RedeemedStoreColumn = "REDEEMEDSTORE";
        public const string RedeemedTerminalColumn = "REDEEMEDTERMINAL";
        

        public ThresholdVoucherCoupon() : base("TSCTHRESHOLDVOUCHERCOUPON")
        {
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

        [Column(VoucherCodeColumn)]
        [DataMember]
        public string VoucherCode
        {
            get
            {
                return (string)this[VoucherCodeColumn];
            }

            set
            {
                this[VoucherCodeColumn] = value;
            }
        }

        [Column(VoucherAmountColumn)]
        [DataMember]
        public decimal VoucherAmount
        {
            get
            {
                return (decimal)this[VoucherAmountColumn];
            }

            set
            {
                this[VoucherAmountColumn] = value;
            }
        }

        /// <summary>
        /// Voucher valida date in UTC
        /// </summary>
        [Column(VoucherValidityColumn)]
        [DataMember]
        public DateTime VoucherValidity
        {
            get
            {
                return (DateTime)this[VoucherValidityColumn];
            }

            set
            {
                this[VoucherValidityColumn] = value;
            }
        }

        [Column(VoucherRedeemedColumn)]
        [DataMember]
        public bool VoucherRedeemed
        {
            get
            {
                return (bool)this[VoucherRedeemedColumn];
            }

            set
            {
                this[VoucherRedeemedColumn] = value;
            }
        }

        [Column(StoreColumn)]
        [DataMember]
        public string Store
        {
            get
            {
                return (string)this[StoreColumn];
            }

            set
            {
                this[StoreColumn] = value;
            }
        }

        [Column(TerminalColumn)]
        [DataMember]
        public string Terminal
        {
            get
            {
                return (string)this[TerminalColumn];
            }

            set
            {
                this[TerminalColumn] = value;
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

        [Column(ModifiedDateTimeColumn)]
        [DataMember]
        public DateTime ModifiedDateTime
        {
            get
            {
                return (DateTime)this[ModifiedDateTimeColumn];
            }

            set
            {
                this[ModifiedDateTimeColumn] = value;
            }
        }

        [Column(CreatedDateTimeColumn)]
        [DataMember]
        public DateTimeOffset CreatedDateTime
        {
            get
            {
                return (DateTimeOffset)this[CreatedDateTimeColumn];
            }

            set
            {
                this[CreatedDateTimeColumn] = value;
            }
        }

        [Column(CurrencyColumn)]
        [DataMember]
        public string Currency
        {
            get
            {
                return (string)this[CurrencyColumn];
            }

            set
            {
                this[CurrencyColumn] = value;
            }
        }

        [Column(RedeemedStoreColumn)]
        [DataMember]
        public string RedeemedStore
        {
            get
            {
                return (string)this[RedeemedStoreColumn];
            }

            set
            {
                this[RedeemedStoreColumn] = value;
            }
        }

        [Column(RedeemedTransactionIdColumn)]
        [DataMember]
        public string RedeemedTransactionId
        {
            get
            {
                return (string)this[RedeemedTransactionIdColumn];
            }

            set
            {
                this[RedeemedTransactionIdColumn] = value;
            }
        }

        [Column(RedeemedTerminalColumn)]
        [DataMember]
        public string RedeemedTerminal
        {
            get
            {
                return (string)this[RedeemedTerminalColumn];
            }

            set
            {
                this[RedeemedTerminalColumn] = value;
            }
        }

        //[DataMember]
        //public string VoucherValidityStr 
        //{
        //    get
        //    {
        //        return VoucherValidity.ToString("dd-MM-yyyy");
        //    } 
        //    set 
        //    { 
        //        VoucherValidity = DateTime.ParseExact(value, "yyyy/MM/dd", CultureInfo.InvariantCulture);
        //    } 
        //}

    }
}
