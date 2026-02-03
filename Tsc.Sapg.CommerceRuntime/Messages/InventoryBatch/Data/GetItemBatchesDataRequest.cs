using Microsoft.Dynamics.Commerce.Runtime.Messages;
using System;
using System.Collections.Generic;
using System.Text;

namespace Tsc.Sapg.CommerceRuntime.Messages.InventoryBatch.Data
{
    public class GetItemBatchesDataRequest : Request
    {
        public GetItemBatchesDataRequest(string itemId)
        {
            ItemId = itemId;
        }

        public string ItemId { get; set; }

    }
}
