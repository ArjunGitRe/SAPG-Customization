using Microsoft.Dynamics.Commerce.Runtime;
using System;
using System.Collections.Generic;
using System.Runtime.Serialization;
using System.Text;

namespace Tsc.Sapg.CommerceRuntime.Model.Inventory
{
    [DataContract]
    public class ItemWiseBatch
    {
        public ItemWiseBatch()
        {
            var batchList = new List<Batch>();
            Batches = batchList.AsPagedResult();
        }

        [DataMember]
        public string ItemId { get; set; }

        [DataMember]
        public bool BatchEnabled { get; set; }

        [DataMember]
        public PagedResult<Batch> Batches { get; set; }
    }
}
