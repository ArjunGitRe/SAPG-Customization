using Microsoft.Dynamics.Commerce.Runtime;
using Microsoft.Dynamics.Commerce.Runtime.Messages;
using System;
using System.Collections.Generic;
using System.Text;
using InventoryModel = Tsc.Sapg.CommerceRuntime.Model.Inventory;

namespace Tsc.Sapg.CommerceRuntime.Messages.InventoryBatch.Data
{
    public class GetOutBoundInventoryBatchesDataResponse: Response
    {
        public GetOutBoundInventoryBatchesDataResponse(PagedResult<InventoryModel.OutboundInventoryBatchLine> inventoryBatches)
        {
            this.InventoryBatches = inventoryBatches;
        }

        public PagedResult<InventoryModel.OutboundInventoryBatchLine> InventoryBatches { get; set; }
    }
}
