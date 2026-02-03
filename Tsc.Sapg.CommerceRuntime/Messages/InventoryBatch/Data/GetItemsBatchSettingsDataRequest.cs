using Microsoft.Dynamics.Commerce.Runtime.Messages;
using System;
using System.Collections.Generic;
using System.Text;

namespace Tsc.Sapg.CommerceRuntime.Messages.InventoryBatch.Data
{
    public class GetItemsBatchSettingsDataRequest: Request
    {
        public GetItemsBatchSettingsDataRequest(List<string> itemIds)
        {
            this.ItemIds = itemIds;
        }

        public List<string> ItemIds { get; set; }
    }
}
