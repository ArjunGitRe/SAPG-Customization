using Microsoft.Dynamics.Commerce.Runtime.Messages;
using System;
using System.Collections.Generic;
using System.Runtime.Serialization;
using System.Text;
using Tsc.Sapg.CommerceRuntime.Model.Inventory;

namespace Tsc.Sapg.CommerceRuntime.Messages.InventoryBatch
{
    [DataContract]
    public class GetItemWiseBatchesServiceResponse : Response
    {
        public GetItemWiseBatchesServiceResponse(List<ItemWiseBatch> itemWiseBatches)
        {
            this.ItemWiseBatches = itemWiseBatches;
        }

        [DataMember]
        public List<ItemWiseBatch> ItemWiseBatches { get; set; }

    }
}
