using Microsoft.Dynamics.Commerce.Runtime;
using Microsoft.Dynamics.Commerce.Runtime.DataModel;
using Microsoft.Dynamics.Commerce.Runtime.Messages;
using Microsoft.Dynamics.Commerce.Runtime.RealtimeServices.Messages;
using Microsoft.Dynamics.Commerce.Runtime.Services.Messages;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Tsc.Sapg.CommerceRuntime.Messages.InventoryBatch.Data;
using Tsc.Sapg.CommerceRuntime.Model.Inventory;

namespace Tsc.Sapg.CommerceRuntime.Trigger
{
    public class OutboundInventoryTrigger: IRequestTriggerAsync
    {
        public IEnumerable<Type> SupportedRequestTypes
        {
            get
            {
                return new[] { typeof(CommitInventoryInboundOutboundDocumentOperationRealtimeRequest) };
            }
        }

        public async Task OnExecuted(Request request, Response response)
        {
            
        }

        public async Task OnExecuting(Request request)
        {
            if(request is CommitInventoryInboundOutboundDocumentOperationRealtimeRequest commitrequest)
            {
                if(commitrequest.Document.DocumentLines != null && commitrequest.Document.DocumentLines.Count > 0)
                {
                    string workDocumentId = commitrequest.Document.Document.WorkDocumentId;
                    GetOutBoundInventoryBatchesDataRequest getBatchReq = new GetOutBoundInventoryBatchesDataRequest(workDocumentId);
                    GetOutBoundInventoryBatchesDataResponse getBatchResp = await request.RequestContext.ExecuteAsync<GetOutBoundInventoryBatchesDataResponse>(getBatchReq).ConfigureAwait(false);

                    foreach(InventoryInboundOutboundDocumentLine line in commitrequest.Document.DocumentLines)
                    {
                        OutboundInventoryBatchLine batch = getBatchResp.InventoryBatches.Where(x => x.DocumentId == workDocumentId && x.LineId == line.LineId).FirstOrDefault();
                        if(batch != null)
                        {
                            line.SetProperty("TSCINVENTBATCHID", batch.BatchId);
                        }
                    }
                }
            }
            
        }
    }
}
