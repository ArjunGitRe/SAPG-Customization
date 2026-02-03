using Microsoft.Dynamics.Commerce.Runtime;
using Microsoft.Dynamics.Commerce.Runtime.Data;
using Microsoft.Dynamics.Commerce.Runtime.DataModel;
using Microsoft.Dynamics.Commerce.Runtime.Messages;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Tsc.Sapg.CommerceRuntime.Messages.InventoryBatch.Data;
using Tsc.Sapg.CommerceRuntime.Messages.Product.Data;
using Tsc.Sapg.CommerceRuntime.Messages.ThresholdVoucher.Data;
using Tsc.Sapg.CommerceRuntime.Model.Inventory;
using Tsc.Sapg.CommerceRuntime.Models.Item;

namespace Tsc.Sapg.CommerceRuntime.Services
{
    public class ProductDataService : IRequestHandlerAsync
    {
        public IEnumerable<Type> SupportedRequestTypes
        {
            get
            {
                return new[]
                {
                    typeof(GetCategoryIdsByItemIdsDataRequest)
                };
            }
        }

        public async Task<Response> Execute(Request request)
        {
            if(request is GetCategoryIdsByItemIdsDataRequest getCategoryIdsByProductIdsDataRequest)
            {
                GetCategoryIdsByItemIdsDataResponse response = await HandleGetCategoryIdsByProductIdsDataResponseAsync(getCategoryIdsByProductIdsDataRequest).ConfigureAwait(false);
                return response;
            }
            throw new NotImplementedException();
        }

        private async Task<GetCategoryIdsByItemIdsDataResponse> HandleGetCategoryIdsByProductIdsDataResponseAsync(GetCategoryIdsByItemIdsDataRequest request)
        {
            var whereClauses = new List<string>();
            SqlPagedQuery sqlQuery = new SqlPagedQuery(QueryResultSettings.AllRecords);
            sqlQuery.DatabaseSchema = "EXT";
            sqlQuery.From = "TSCCATEGORYITEMSVIEW";
            sqlQuery.AddInClause<string>(request.ItemIds, "ITEMID", whereClauses);
#pragma warning disable PreventSqlInjectionAnalyzer // Expression assgined to SqlPagedQuery.Where should use only literals and constants to prevent SQL injection.
            sqlQuery.Where = whereClauses.FirstOrDefault();
#pragma warning restore PreventSqlInjectionAnalyzer // Expression assgined to SqlPagedQuery.Where should use only literals and constants to prevent SQL injection.
            using (DatabaseContext dbContext = new DatabaseContext(request.RequestContext))
            {
                PagedResult<TscCategoryItem> itemCategories = await dbContext.ReadEntityAsync<TscCategoryItem>(sqlQuery).ConfigureAwait(false);
                Dictionary<string, List<TscCategoryItem>> categoriesByItemId = new Dictionary<string, List<TscCategoryItem>>();
                if (itemCategories.Any())
                {
                    IEnumerable<string> itemIds = itemCategories.Select(x => x.ItemId).Distinct();
                    foreach(string itemId in itemIds)
                    {
                        List<TscCategoryItem> tscCategoryItems = itemCategories.Where(x => x.ItemId == itemId).ToList();
                        categoriesByItemId.Add(itemId, tscCategoryItems);
                    }
                }
                return new GetCategoryIdsByItemIdsDataResponse(categoriesByItemId);
            }
        }
    }
}
