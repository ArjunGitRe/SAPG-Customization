using Microsoft.Dynamics.Commerce.Runtime.ComponentModel.DataAnnotations;
using Microsoft.Dynamics.Commerce.Runtime.DataModel;
using System;
using System.Collections.Generic;
using System.Runtime.Serialization;
using System.Text;

namespace Tsc.Sapg.CommerceRuntime.Models.Item
{
    public class TscCategoryItem : CommerceEntity
    {
        public const string ItemIdColumn = "ITEMID";
        public const string CategoryIdColumn = "CATEGORYID";
        public const string InventDimIdColumn = "INVENTDIMID";
        public const string DataAreaIdColumn = "DATAAREAID";

        public TscCategoryItem() : base("TSCCATEGORYITEM")
        {
        }

        [Column(ItemIdColumn)]
        [DataMember]
        public string ItemId
        {
            get
            {
                return (string)this[ItemIdColumn];
            }

            set
            {
                this[ItemIdColumn] = value;
            }
        }

        [Column(CategoryIdColumn)]
        [DataMember]
        public long CategoryId
        {
            get
            {
                return (long)this[CategoryIdColumn];
            }

            set
            {
                this[CategoryIdColumn] = value;
            }
        }

        [Column(InventDimIdColumn)]
        [DataMember]
        public long? InventDimId
        {
            get
            {
                return (long?)this[InventDimIdColumn];
            }

            set
            {
                this[InventDimIdColumn] = value;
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

    }
}
