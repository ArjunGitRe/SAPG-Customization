using Microsoft.Dynamics.Commerce.Runtime.Messages;
using System;
using System.Collections.Generic;
using System.Runtime.Serialization;
using System.Text;
using Tsc.Sapg.CommerceRuntime.Models.Item;

namespace Tsc.Sapg.CommerceRuntime.Messages.Product.Data
{
    public class GetCategoryIdsByItemIdsDataResponse: Response
    {
        public GetCategoryIdsByItemIdsDataResponse(Dictionary<string, List<TscCategoryItem>> categoriesByItemId)
        {
            this.CategoriesByItemId = categoriesByItemId;
        }

        [DataMember]
        public Dictionary<string, List<TscCategoryItem>> CategoriesByItemId { get; private set; }
    }
}
