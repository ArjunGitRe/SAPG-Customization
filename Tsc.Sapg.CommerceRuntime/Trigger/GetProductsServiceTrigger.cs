using Microsoft.Dynamics.Commerce.Runtime;
using Microsoft.Dynamics.Commerce.Runtime.DataModel;
using Microsoft.Dynamics.Commerce.Runtime.DataServices.Messages;
using Microsoft.Dynamics.Commerce.Runtime.Extensions;
using Microsoft.Dynamics.Commerce.Runtime.Messages;
using Microsoft.Dynamics.Commerce.Runtime.Services.Messages;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Tsc.Sapg.CommerceRuntime.Messages.InventoryBatch.Data;
using Tsc.Sapg.CommerceRuntime.Messages.Store;
using Tsc.Sapg.CommerceRuntime.Model.Inventory;
using TSC.CommerceExtensions;

namespace Tsc.Sapg.CommerceRuntime.Trigger
{
    public class GetProductsServiceTrigger : IRequestTriggerAsync
    {
        public IEnumerable<Type> SupportedRequestTypes
        {
            get
            {
                return new[]
                {
                    typeof(GetProductsServiceRequest),
                    //typeof(ProductsSqlServerDataService)
                   //typeof(GetCurrentCartAffiliationRequest)

                };
            }
        }


        public async Task OnExecuted(Request request, Response response)
        {
            if (response is GetProductsServiceResponse getProductsServiceResponse)
            {
                if (getProductsServiceResponse.Products.TotalCount <= 0 || getProductsServiceResponse.Products.TotalCount == null)
                {
                    return;
                }
                List<string> itemIds = getProductsServiceResponse.Products.Select(x => x.ItemId).ToList();
                GetItemsBatchSettingsDataRequest getItemsBatchSettingsDataRequest = new GetItemsBatchSettingsDataRequest(itemIds);
                GetItemsBatchSettingsDataResponse getItemsBatchSettingsDataResponse =
                    await request.RequestContext.ExecuteAsync<GetItemsBatchSettingsDataResponse>(getItemsBatchSettingsDataRequest).ConfigureAwait(false);
                if (getItemsBatchSettingsDataResponse.ItemBatchSettings != null
                    && getItemsBatchSettingsDataResponse.ItemBatchSettings.TotalCount > 0)
                {
                    foreach (SimpleProduct product in getProductsServiceResponse.Products)
                    {
                        ItemBatchSettings itemBatchSetting = getItemsBatchSettingsDataResponse.ItemBatchSettings.Where(x => x.ItemId.ToUpper() == product.ItemId.ToUpper()).FirstOrDefault();
                        if (itemBatchSetting != null)
                        {
                            product.SetBatchEnabled(itemBatchSetting.BatchEnabled);
                        }
                    }
                }
            }

        }

        public Task OnExecuting(Request request)
        {
            return Task.CompletedTask;
        }

    }
}
