using Microsoft.Dynamics.Commerce.Runtime.ComponentModel.DataAnnotations;
using Microsoft.Dynamics.Commerce.Runtime.DataModel;
using System;
using System.Collections.Generic;
using System.Runtime.Serialization;
using System.Text;

namespace Tsc.Sapg.CommerceRuntime.Model.Inventory
{
    [DataContract]
    public class Batch : CommerceEntity
    {
        public const string BatchNoColumn = "INVENTBATCHID";
        public const string ExpDateColumn = "EXPDATE";
        public const string ItemIdColumn = "ITEMID";
        public const string RecIdColumn = "RECID";


        public Batch() : base("InventBatch")
        {

        }

        [DataMember]
        [Column(BatchNoColumn)]
        public string BatchId {
            get
            {
                return (string)this[BatchNoColumn];
            }
            set
            {
                this[BatchNoColumn] = value;
            }
        }

        [DataMember]
        [Column(ExpDateColumn)]
        public DateTime ExpDate {
            get
            {
                return (DateTime)this[ExpDateColumn];
            }
            set
            {
                this[ExpDateColumn] = value;
            }
        }

        [DataMember]
        [Column(ItemIdColumn)]
        public string ItemId {
            get
            {
                return (string)this[ItemIdColumn];
            }
            set
            {
                this[ItemIdColumn] = value;
            }
        }

        [System.ComponentModel.DataAnnotations.Key]
        [DataMember]
        [Column(RecIdColumn)]
        public long Id {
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
