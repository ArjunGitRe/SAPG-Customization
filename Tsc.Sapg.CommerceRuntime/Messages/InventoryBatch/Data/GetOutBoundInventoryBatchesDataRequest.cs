using Microsoft.Dynamics.Commerce.Runtime.Messages;
using System;
using System.Collections.Generic;
using System.Text;

namespace Tsc.Sapg.CommerceRuntime.Messages.InventoryBatch.Data
{
    public class GetOutBoundInventoryBatchesDataRequest: Request
    {
        public GetOutBoundInventoryBatchesDataRequest(string workDocumentId)
        {
            WorkDocumentId = workDocumentId;
        }

        public string WorkDocumentId { get; set; }

    }
}
