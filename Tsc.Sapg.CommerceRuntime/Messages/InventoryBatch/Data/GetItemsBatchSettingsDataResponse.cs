using Microsoft.Dynamics.Commerce.Runtime;
using Microsoft.Dynamics.Commerce.Runtime.Messages;
using System;
using System.Collections.Generic;
using System.Text;
using Tsc.Sapg.CommerceRuntime.Model.Inventory;

namespace Tsc.Sapg.CommerceRuntime.Messages.InventoryBatch.Data
{
    public class GetItemsBatchSettingsDataResponse: Response
    {
        public GetItemsBatchSettingsDataResponse(PagedResult<ItemBatchSettings> itemBatchSettings)
        {
            this.ItemBatchSettings = itemBatchSettings;
        }

        public PagedResult<ItemBatchSettings> ItemBatchSettings { get; set; }

    }
}
