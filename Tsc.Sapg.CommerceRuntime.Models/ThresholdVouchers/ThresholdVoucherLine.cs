using Microsoft.Dynamics.Commerce.Runtime.ComponentModel.DataAnnotations;
using Microsoft.Dynamics.Commerce.Runtime.DataModel;
using System;
using System.Collections.Generic;
using SystemAnnotations = System.ComponentModel.DataAnnotations;
using System.Runtime.Serialization;
using System.Text;

namespace Tsc.Sapg.CommerceRuntime.Models.ThresholdVouchers
{
    public class ThresholdVoucherLine: CommerceEntity
    {

        public const string CategoryColumn = "CATEGORY";
        public const string ProductColumn = "PRODUCT";
        public const string VariantColumn = "VARIANT";
        public const string InventDimIdColumn = "INVENTDIMID";
        public const string CategoryHierarchyColumn = "CATEGORYHIERARCHY";
        public const string NameColumn = "NAME";
        public const string UnitOfMeasureColumn = "UNITOFMEASURE";
        public const string LineTypeColumn = "LINETYPE";
        public const string LineNumColumn = "LINENUM";
        public const string VoucherIdColumn = "VOUCHERID";
        public const string DataAreaIdColumn = "DATAAREAID";
        public const string RecIdColumn = "RECID";
        public const string CreatedDateTimeColumn = "CREATEDDATETIME";
        public const string CreatedByColumn = "CREATEDBY";

        public ThresholdVoucherLine(): base("ThresholdVoucherline")
        {

        }

        [Column(CategoryColumn)]
        [DataMember]
        public long Category
        {
            get
            {
                return (long)this[CategoryColumn];
            }

            set
            {
                this[CategoryColumn] = value;
            }
        }

        [Column(ProductColumn)]
        [DataMember]
        public long Product
        {
            get
            {
                return (long)this[ProductColumn];
            }

            set
            {
                this[ProductColumn] = value;
            }
        }

        [Column(VariantColumn)]
        [DataMember]
        public long Variant
        {
            get
            {
                return (long)this[VariantColumn];
            }

            set
            {
                this[VariantColumn] = value;
            }
        }

        [Column(InventDimIdColumn)]
        [DataMember]
        public string InventDimId
        {
            get
            {
                return (string)this[InventDimIdColumn];
            }

            set
            {
                this[InventDimIdColumn] = value;
            }
        }


        [Column(CategoryHierarchyColumn)]
        [DataMember]
        public long CategoryHierarchy
        {
            get
            {
                return (long)this[CategoryHierarchyColumn];
            }

            set
            {
                this[CategoryHierarchyColumn] = value;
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

        [Column(UnitOfMeasureColumn)]
        [DataMember]
        public long UnitOfMeasure
        {
            get
            {
                return (long)this[UnitOfMeasureColumn];
            }

            set
            {
                this[UnitOfMeasureColumn] = value;
            }
        }

        [Column(LineTypeColumn)]
        [DataMember]
        public int LineTypeValue
        {
            get
            {
                return (int)this[LineTypeColumn];
            }
            set
            {
                this[LineTypeColumn] = value;
            }
        }

        [IgnoreDataMember]
        public ThresholdDiscountLineType LineType
        {
            get
            {
                return (ThresholdDiscountLineType)LineTypeValue;
            }
        }

        [Column(LineNumColumn)]
        [DataMember]
        public decimal LineNum
        {
            get
            {
                return (decimal)this[LineNumColumn];
            }

            set
            {
                this[LineNumColumn] = value;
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

        [Key]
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

        [Column(CreatedByColumn)]
        [DataMember]
        public string CreatedBy
        {
            get
            {
                return (string)this[CreatedByColumn];
            }

            set
            {
                this[CreatedByColumn] = value;
            }
        }
    }
}
