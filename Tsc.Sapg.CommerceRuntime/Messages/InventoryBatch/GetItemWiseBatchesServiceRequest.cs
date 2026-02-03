using Microsoft.Dynamics.Commerce.Runtime.Messages;
using System;
using System.Collections.Generic;
using System.Text;

namespace Tsc.Sapg.CommerceRuntime.Messages.InventoryBatch
{
    public class GetItemWiseBatchesServiceRequest: Request
    {
        public GetItemWiseBatchesServiceRequest(List<string> itemIds)
        {
            this.ItemIds = itemIds;
        }

        public List<string> ItemIds { get; set; }



    }
}
