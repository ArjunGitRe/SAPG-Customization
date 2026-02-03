using Microsoft.Dynamics.Commerce.Runtime.Messages;
using System;
using System.Collections.Generic;
using System.Text;
using InventoryModel = Tsc.Sapg.CommerceRuntime.Model.Inventory;

namespace Tsc.Sapg.CommerceRuntime.Messages.InventoryBatch
{
    public class SaveOutBoundInventoryBatchesServiceRequest: Request
    {
        public SaveOutBoundInventoryBatchesServiceRequest(List<InventoryModel.OutboundInventoryBatchLine> inventoryBatches)
        {
            this.InventoryBatches = inventoryBatches;
        }

        public List<InventoryModel.OutboundInventoryBatchLine> InventoryBatches { get; set; }
    }
}
