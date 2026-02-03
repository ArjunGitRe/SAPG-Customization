using Microsoft.Dynamics.Commerce.Runtime;
using Microsoft.Dynamics.Commerce.Runtime.Messages;
using System;
using System.Collections.Generic;
using System.Text;
using Tsc.Sapg.CommerceRuntime.Model.Inventory;

namespace Tsc.Sapg.CommerceRuntime.Messages.InventoryBatch.Data
{
    public class GetItemBatchesDataResponse : Response
    {
        public GetItemBatchesDataResponse(PagedResult<Batch> batchInformations)
        {
            this.BatchInformations = batchInformations;
        }

        public PagedResult<Batch> BatchInformations { get; set; }

    }
}
