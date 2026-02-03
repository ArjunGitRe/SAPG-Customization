using Microsoft.Dynamics.Commerce.Runtime;
using Microsoft.Dynamics.Commerce.Runtime.DataModel;
using Microsoft.Dynamics.Commerce.Runtime.DataServices.Messages;
using Microsoft.Dynamics.Commerce.Runtime.Hosting.Contracts;
using Microsoft.Dynamics.Commerce.Runtime.Services.Messages;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime;
using System.Text;
using System.Threading.Tasks;
using Tsc.Sapg.CommerceRuntime.Messages.CustomerExtension;
using Tsc.Sapg.CommerceRuntime.Messages.InventoryBatch;
using Tsc.Sapg.CommerceRuntime.Messages.InventoryBatch.Data;
using Tsc.Sapg.CommerceRuntime.Model.Inventory;

namespace Tsc.Sapg.CommerceRuntime.Controller
{
    public class InventoryController : IController
    {
        [HttpPost]
        [Authorization(CommerceRoles.Employee, CommerceRoles.Device, CommerceRoles.Application)]
        public async Task<PagedResult<OutboundInventoryBatchLine>> GetOutBoundInventoryBatches(IEndpointContext context, string workDocumentId)
        {
            GetOutBoundInventoryBatchesDataRequest request = new GetOutBoundInventoryBatchesDataRequest(workDocumentId);
            GetOutBoundInventoryBatchesDataResponse response = await context.ExecuteAsync<GetOutBoundInventoryBatchesDataResponse>(request).ConfigureAwait(false);
            return response.InventoryBatches;

        }

        [HttpPost]
        [Authorization(CommerceRoles.Employee, CommerceRoles.Device, CommerceRoles.Application)]
        public async Task<PagedResult<InventoryInboundOutboundDocumentLine>> GetOutBoundInventoryLines(IEndpointContext context, string workDocumentId)
        {
            InventoryDocumentLineSearchCriteria searchCriteria = new InventoryDocumentLineSearchCriteria();
            searchCriteria.WorkDocumentId = workDocumentId;
            QueryResultSettings settings = QueryResultSettings.AllRecords;
            SearchInventoryDocumentLinesRequest request = new SearchInventoryDocumentLinesRequest(searchCriteria, settings);
            SearchInventoryDocumentLinesResponse searchInventoryDocumentLinesResponse = await context.ExecuteAsync<SearchInventoryDocumentLinesResponse>(request).ConfigureAwait(false);
            return searchInventoryDocumentLinesResponse.Lines;
        }

        [HttpPost]
        [Authorization(CommerceRoles.Employee, CommerceRoles.Device, CommerceRoles.Application)]
        public async Task<SaveOutBoundInventoryBatchesServiceResponse> SaveOutBoundInventoryBatchLines(IEndpointContext context, IEnumerable<OutboundInventoryBatchLine> inventoryBatches)
        {
            SaveOutBoundInventoryBatchesServiceRequest request = new SaveOutBoundInventoryBatchesServiceRequest(inventoryBatches.ToList());
            SaveOutBoundInventoryBatchesServiceResponse response = await context.ExecuteAsync<SaveOutBoundInventoryBatchesServiceResponse>(request).ConfigureAwait(false);
            return response;
        }

        [HttpPost]
        [Authorization(CommerceRoles.Employee, CommerceRoles.Device, CommerceRoles.Application)]
        public async Task<PagedResult<Batch>> GetItemAvailableBatches(IEndpointContext context, string itemId)
        {
            GetItemBatchesDataRequest request = new GetItemBatchesDataRequest(itemId);
            GetItemBatchesDataResponse response = await context.ExecuteAsync<GetItemBatchesDataResponse>(request).ConfigureAwait(false);
            return response.BatchInformations;
        }

        [HttpPost]
        [Authorization(CommerceRoles.Employee, CommerceRoles.Device, CommerceRoles.Application)]
        public async Task<List<ItemWiseBatch>> GetItemsAvailableBatches(IEndpointContext context, IEnumerable<string> itemIds)
        {
            GetItemWiseBatchesServiceRequest request = new GetItemWiseBatchesServiceRequest(itemIds.ToList());
            GetItemWiseBatchesServiceResponse response = await context.ExecuteAsync<GetItemWiseBatchesServiceResponse>(request).ConfigureAwait(false);
            return response.ItemWiseBatches;

        }

    }
}
