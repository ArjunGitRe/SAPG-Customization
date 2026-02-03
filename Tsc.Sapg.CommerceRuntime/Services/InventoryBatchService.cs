using Microsoft.Dynamics.Commerce.Runtime;
using Microsoft.Dynamics.Commerce.Runtime.Messages;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Tsc.Sapg.CommerceRuntime.Messages.InventoryBatch;
using Tsc.Sapg.CommerceRuntime.Messages.InventoryBatch.Data;
using Tsc.Sapg.CommerceRuntime.Model.Inventory;

namespace Tsc.Sapg.CommerceRuntime.Services
{
    public class InventoryBatchService : IRequestHandlerAsync
    {
        public IEnumerable<Type> SupportedRequestTypes
        {
            get
            {
                return new[] {
                    typeof(SaveOutBoundInventoryBatchesServiceRequest),
                    typeof(GetItemWiseBatchesServiceRequest)
                };
            }
        }

        public async Task<Response> Execute(Request request)
        {
            if(request is SaveOutBoundInventoryBatchesServiceRequest saveOutBoundInventoryBatchesServiceRequest)
            {
                return await HandleSaveOutBoundInventoryBatchesServiceRequestAsync(saveOutBoundInventoryBatchesServiceRequest).ConfigureAwait(false);
            }
            if(request is GetItemWiseBatchesServiceRequest getItemWiseBatchesServiceRequest)
            {
                return await HandleGetItemWiseBatchesServiceRequestAsync(getItemWiseBatchesServiceRequest).ConfigureAwait(false);
            }
            throw new NotImplementedException();
        }

        private async Task<Response> HandleGetItemWiseBatchesServiceRequestAsync(GetItemWiseBatchesServiceRequest request)
        {
            GetItemsBatchSettingsDataRequest batchSettingsDataRequest = new GetItemsBatchSettingsDataRequest(request.ItemIds);
            GetItemsBatchSettingsDataResponse batchSettingsDataResponse = await request.RequestContext.ExecuteAsync<GetItemsBatchSettingsDataResponse>(batchSettingsDataRequest).ConfigureAwait(false);

            List<ItemWiseBatch> itemWiseBatches = new List<ItemWiseBatch>();
            foreach(string itemId in request.ItemIds)
            {
                ItemWiseBatch itemWiseBatch = new ItemWiseBatch();
                itemWiseBatch.BatchEnabled = false;
                itemWiseBatch.ItemId = itemId;
                itemWiseBatches.Add(itemWiseBatch);
            }

            foreach(ItemBatchSettings settings in batchSettingsDataResponse.ItemBatchSettings)
            {
                ItemWiseBatch batchEntry = itemWiseBatches.Where(x => x.ItemId.ToUpper() == settings.ItemId.ToUpper()).FirstOrDefault();
                if(batchEntry != null)
                {
                    batchEntry.BatchEnabled = settings.BatchEnabled == 1 ? true : false;
                }
            }

            List<string> ItemIds = itemWiseBatches.Where(x => x.BatchEnabled).Select(x => x.ItemId).ToList();

            if(ItemIds.Count > 0)
            {
                GetItemsBatchesDataRequest getItemBatches = new GetItemsBatchesDataRequest(ItemIds);
                GetItemsBatchesDataResponse getItemBatchesResponse = await request.RequestContext.ExecuteAsync<GetItemsBatchesDataResponse>(getItemBatches).ConfigureAwait(false);

                foreach (ItemWiseBatch itemWiseBatch in itemWiseBatches)
                {
                    itemWiseBatch.Batches = getItemBatchesResponse.BatchInformations.Where(x => x.ItemId.ToLower() == itemWiseBatch.ItemId.ToLower()).AsPagedResult();
                }
            }
            
            return new GetItemWiseBatchesServiceResponse(itemWiseBatches);
        }

        private async Task<Response> HandleSaveOutBoundInventoryBatchesServiceRequestAsync(SaveOutBoundInventoryBatchesServiceRequest saveOutBoundInventoryBatchesServiceRequest)
        {
            List<OutboundInventoryBatchLine> updateBatches = new List<OutboundInventoryBatchLine>();
            List<OutboundInventoryBatchLine> createBatches = new List<OutboundInventoryBatchLine>();

            //Get existing lines
            GetOutBoundInventoryBatchesDataRequest batchesDataRequest = new GetOutBoundInventoryBatchesDataRequest(saveOutBoundInventoryBatchesServiceRequest.InventoryBatches[0].DocumentId);
            GetOutBoundInventoryBatchesDataResponse batchDataResponse = await saveOutBoundInventoryBatchesServiceRequest.RequestContext.ExecuteAsync<GetOutBoundInventoryBatchesDataResponse>(batchesDataRequest).ConfigureAwait(false);

            //get all lines form pos
            foreach (OutboundInventoryBatchLine line in saveOutBoundInventoryBatchesServiceRequest.InventoryBatches)
            {
                OutboundInventoryBatchLine batch = batchDataResponse.InventoryBatches.Where(x => x.DocumentId == line.DocumentId && x.LineId == line.LineId).FirstOrDefault();
                if(batch == null)
                {
                    createBatches.Add(batch);
                }
                else
                {
                    updateBatches.Add(batch);
                }
            }

            SaveOutBoundInventoryBatchesDataRequest saveRequest = new SaveOutBoundInventoryBatchesDataRequest(createBatches);
            await saveOutBoundInventoryBatchesServiceRequest.RequestContext.ExecuteAsync<SaveOutBoundInventoryBatchesDataResponse>(saveRequest).ConfigureAwait(false);

            UpdateOutBoundInventoryBatchesDataRequest updateRequest = new UpdateOutBoundInventoryBatchesDataRequest(updateBatches);
            await saveOutBoundInventoryBatchesServiceRequest.RequestContext.ExecuteAsync<UpdateOutBoundInventoryBatchesDataResponse>(updateRequest).ConfigureAwait(false);

            return new SaveOutBoundInventoryBatchesServiceResponse();
        }
    }
}
