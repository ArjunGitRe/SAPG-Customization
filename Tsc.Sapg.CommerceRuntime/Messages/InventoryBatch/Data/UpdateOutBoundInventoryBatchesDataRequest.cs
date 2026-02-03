using Microsoft.Dynamics.Commerce.Runtime.Messages;
using System;
using System.Collections.Generic;
using System.Text;
using InventoryModel = Tsc.Sapg.CommerceRuntime.Model.Inventory;

namespace Tsc.Sapg.CommerceRuntime.Messages.InventoryBatch.Data
{
    public class UpdateOutBoundInventoryBatchesDataRequest: Request
    {
        public UpdateOutBoundInventoryBatchesDataRequest(IEnumerable<InventoryModel.OutboundInventoryBatchLine> inventoryBatches)
        {
            this.InventoryBatches = inventoryBatches;
        }

        public IEnumerable<InventoryModel.OutboundInventoryBatchLine> InventoryBatches { get; set; }
    }
}
