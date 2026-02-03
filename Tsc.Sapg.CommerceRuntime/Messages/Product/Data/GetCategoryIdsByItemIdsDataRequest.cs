using Microsoft.Dynamics.Commerce.Runtime.Messages;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Runtime.Serialization;
using System.Text;

namespace Tsc.Sapg.CommerceRuntime.Messages.Product.Data
{
    public class GetCategoryIdsByItemIdsDataRequest: Request
    {
        public GetCategoryIdsByItemIdsDataRequest(ReadOnlyCollection<string> itemIds)
        {
            this.ItemIds = itemIds;
        }

        [DataMember]
        public ReadOnlyCollection<string> ItemIds { get; private set; }

    }
}
