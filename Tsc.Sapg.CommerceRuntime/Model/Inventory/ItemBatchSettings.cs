using Microsoft.Dynamics.Commerce.Runtime.ComponentModel.DataAnnotations;
using Microsoft.Dynamics.Commerce.Runtime.DataModel;
using System;
using System.Collections.Generic;
using System.Runtime.Serialization;
using System.Text;

namespace Tsc.Sapg.CommerceRuntime.Model.Inventory
{
    [DataContract]
    public class ItemBatchSettings: CommerceEntity
    {
        const string RecIdColumn = "RECID";
        const string ItemIdColumn = "ITEMID";
        const string BatchEnabledColumn = "BATCHENABLED";


        public ItemBatchSettings():base("BatchSettings")
        {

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

        [Column(BatchEnabledColumn)]
        [DataMember]
        public int BatchEnabled
        {
            get
            {
                return (int)this[BatchEnabledColumn];
            }
            set
            {
                this[BatchEnabledColumn] = value;
            }
        }
    }
}
