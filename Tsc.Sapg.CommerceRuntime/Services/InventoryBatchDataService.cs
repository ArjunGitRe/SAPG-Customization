using Microsoft.Dynamics.Commerce.Runtime;
using Microsoft.Dynamics.Commerce.Runtime.Data;
using Microsoft.Dynamics.Commerce.Runtime.Data.Types;
using Microsoft.Dynamics.Commerce.Runtime.DataModel;
using Microsoft.Dynamics.Commerce.Runtime.DataServices.Messages;
using Microsoft.Dynamics.Commerce.Runtime.Messages;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using System.Transactions;
using Tsc.Sapg.CommerceRuntime.Messages.InventoryBatch.Data;
using Tsc.Sapg.CommerceRuntime.Model.Inventory;
using System.Linq;

namespace Tsc.Sapg.CommerceRuntime.Services
{
    public class InventoryBatchDataService : IRequestHandlerAsync
    {
        public IEnumerable<Type> SupportedRequestTypes {
            get {
                return new[] {
                    typeof(GetOutBoundInventoryBatchesDataRequest),
                    typeof(SaveOutBoundInventoryBatchesDataRequest),
                    typeof(UpdateOutBoundInventoryBatchesDataRequest),
                    typeof(GetItemBatchesDataRequest),
                    typeof(GetItemsBatchesDataRequest),
                    typeof(GetItemsBatchSettingsDataRequest)
                };
            }
        }

        public async Task<Response> Execute(Request request)
        {
            if(request is GetOutBoundInventoryBatchesDataRequest getOutBoundInventoryBatchesDataRequest)
            {
                return await HandleGetOutBoundInventoryBatchesDataRequestAsync(getOutBoundInventoryBatchesDataRequest).ConfigureAwait(false);
            }
            if(request is SaveOutBoundInventoryBatchesDataRequest saveOutBoundInventoryBatchesDataRequest)
            {
                return await HandleSaveOutBoundInventoryBatchesDataRequestAsync(saveOutBoundInventoryBatchesDataRequest).ConfigureAwait(false);
            }
            if (request is UpdateOutBoundInventoryBatchesDataRequest updateOutBoundInventoryBatchesDataRequest)
            {
                return await HandleUpdateOutBoundInventoryBatchesDataRequestAsync(updateOutBoundInventoryBatchesDataRequest).ConfigureAwait(false);
            }
            if(request is GetItemBatchesDataRequest getItemBatchesDataRequest)
            {
                return await HandleGetItemBatchesDataRequestAsync(getItemBatchesDataRequest).ConfigureAwait(false);
            }
            if (request is GetItemsBatchesDataRequest getItemsBatchesDataRequest)
            {
                return await HandleGetItemsBatchesDataRequestAsync(getItemsBatchesDataRequest).ConfigureAwait(false);
            }
            if(request is GetItemsBatchSettingsDataRequest getItemsBatchSettingsDataRequest)
            {
                return await HandleGetItemsBatchSettingsDataRequestAsync(getItemsBatchSettingsDataRequest).ConfigureAwait(false);
            }
            throw new NotImplementedException();
        }

        private async Task<Response> HandleGetItemsBatchSettingsDataRequestAsync(GetItemsBatchSettingsDataRequest getItemsBatchSettingsDataRequest)
        {
            var whereClauses = new List<string>();

            //string query = "SELECT EXPDATE, INVENTBATCHID, ITEMID FROM EXT.TSCINVENTBATCH WHERE ITEMID IN @itemId";
            SqlPagedQuery sqlQuery = new SqlPagedQuery(QueryResultSettings.AllRecords);
            //sqlQuery.Select = new ColumnSet("ITEMID", "RECID", "BATCHENABLED");
            sqlQuery.DatabaseSchema = "EXT";
            sqlQuery.From = "TSCINVENTTABLE";
            sqlQuery.AddInClause(getItemsBatchSettingsDataRequest.ItemIds, "ITEMID", whereClauses);
#pragma warning disable PreventSqlInjectionAnalyzer // Expression assgined to SqlPagedQuery.Where should use only literals and constants to prevent SQL injection.
            sqlQuery.Where = whereClauses.FirstOrDefault();
#pragma warning restore PreventSqlInjectionAnalyzer // Expression assgined to SqlPagedQuery.Where should use only literals and constants to prevent SQL injection.
            using (DatabaseContext dbContext = new DatabaseContext(getItemsBatchSettingsDataRequest.RequestContext))
            {
                PagedResult<ItemBatchSettings> itemBatchSettings = await dbContext.ReadEntityAsync<ItemBatchSettings>(sqlQuery).ConfigureAwait(false);
                return new GetItemsBatchSettingsDataResponse(itemBatchSettings);
            }
        }

        private async Task<Response> HandleGetItemsBatchesDataRequestAsync(GetItemsBatchesDataRequest getItemsBatchesDataRequest)
        {
            if(getItemsBatchesDataRequest.ItemIds == null || getItemsBatchesDataRequest.ItemIds.Count <= 0)
            {
                throw new ArgumentException("Item id is required");
            }
            var whereClauses = new List<string>();

            //string query = "SELECT EXPDATE, INVENTBATCHID, ITEMID FROM EXT.TSCINVENTBATCH WHERE ITEMID IN @itemId";
            SqlPagedQuery sqlQuery = new SqlPagedQuery(QueryResultSettings.AllRecords);
            sqlQuery.DatabaseSchema = "EXT";
            sqlQuery.From = "TSCINVENTBATCH";
            sqlQuery.AddInClause(getItemsBatchesDataRequest.ItemIds, "ITEMID", whereClauses);
#pragma warning disable PreventSqlInjectionAnalyzer // Expression assgined to SqlPagedQuery.Where should use only literals and constants to prevent SQL injection.
            sqlQuery.Where = whereClauses.FirstOrDefault();
#pragma warning restore PreventSqlInjectionAnalyzer // Expression assgined to SqlPagedQuery.Where should use only literals and constants to prevent SQL injection.
            using (DatabaseContext dbContext = new DatabaseContext(getItemsBatchesDataRequest.RequestContext))
            {
                PagedResult<Batch> batchInformations = await dbContext.ReadEntityAsync<Batch>(sqlQuery).ConfigureAwait(false);
                return new GetItemsBatchesDataResponse(batchInformations);
            }
        }

        private async Task<Response> HandleGetItemBatchesDataRequestAsync(GetItemBatchesDataRequest getItemBatchesDataRequest)
        {
            string query = "SELECT EXPDATE, INVENTBATCHID, ITEMID FROM EXT.TSCINVENTBATCH WHERE ITEMID = @itemId";
            SqlQuery sqlQuery = new SqlQuery();
            sqlQuery.QueryString = query;
            sqlQuery.Parameters.Add("@itemId", getItemBatchesDataRequest.ItemId);
            using(DatabaseContext dbContext = new DatabaseContext(getItemBatchesDataRequest.RequestContext))
            {
                PagedResult<Batch> batchInformations = await dbContext.ReadEntityAsync<Batch>(sqlQuery).ConfigureAwait(false);
                return new GetItemBatchesDataResponse(batchInformations);
            }
        }

        private async Task<Response> HandleUpdateOutBoundInventoryBatchesDataRequestAsync(UpdateOutBoundInventoryBatchesDataRequest updateOutBoundInventoryBatchesDataRequest)
        {
            string sql = @"UPDATE [ext].[TSCINVENTORYINBOUNDOUTBOUNDDOCUMENTLINEBATCH] SET [WORKDOCUMENTID] = @workDocumentId,[INVENTBATCHID]=@inventBatchId
                            ,[LINEID] = @lineId,[PRODUCTID] = @productId WHERE RECID = @recId";
            using (TransactionScope transactionScope = new TransactionScope(TransactionScopeAsyncFlowOption.Enabled))
            {
                using (DatabaseContext dbContext = new DatabaseContext(updateOutBoundInventoryBatchesDataRequest.RequestContext))
                {
                    foreach (OutboundInventoryBatchLine batch in updateOutBoundInventoryBatchesDataRequest.InventoryBatches)
                    {
                        SqlQuery query = new SqlQuery();
                        query.QueryString = sql;
                        query.Parameters.Add("@workDocumentId", batch.DocumentId);
                        query.Parameters.Add("@inventBatchId", batch.BatchId);
                        query.Parameters.Add("@lineId", batch.LineId);
                        query.Parameters.Add("@productId", batch.ProductId);
                        query.Parameters.Add("@recId", batch.RecId);
                        await dbContext.ExecuteNonQueryAsync(query).ConfigureAwait(false);
                    }
                    transactionScope.Complete();
                }

            }
            return new UpdateOutBoundInventoryBatchesDataResponse();
        }

        private async Task<Response> HandleSaveOutBoundInventoryBatchesDataRequestAsync(SaveOutBoundInventoryBatchesDataRequest saveOutBoundInventoryBatchesDataRequest)
        {
            string sql = @"INSERT INTO [ext].[TSCINVENTORYINBOUNDOUTBOUNDDOCUMENTLINEBATCH] ([WORKDOCUMENTID],[INVENTBATCHID],[LINEID],[PRODUCTID],[DATAAREAID])
                VALUES(@workDocumentId, @inventBatchId, @lineId,@productId,@dataAreaId)";
            using (TransactionScope transactionScope = new TransactionScope(TransactionScopeAsyncFlowOption.Enabled))
            {
                using (DatabaseContext dbContext = new DatabaseContext(saveOutBoundInventoryBatchesDataRequest.RequestContext))
                {
                    foreach(OutboundInventoryBatchLine batch in saveOutBoundInventoryBatchesDataRequest.InventoryBatches)
                    {
                        SqlQuery query = new SqlQuery();
                        query.QueryString = sql;
                        query.Parameters.Add("@workDocumentId", batch.DocumentId);
                        query.Parameters.Add("@inventBatchId", batch.BatchId);
                        query.Parameters.Add("@lineId", batch.LineId);
                        query.Parameters.Add("@productId", batch.ProductId);
                        query.Parameters.Add("@dataAreaId", saveOutBoundInventoryBatchesDataRequest.RequestContext.GetChannelConfiguration().InventLocationDataAreaId);
                        await dbContext.ExecuteNonQueryAsync(query).ConfigureAwait(false);
                    }
                    transactionScope.Complete();
                }
                
            }
            return new SaveOutBoundInventoryBatchesDataResponse();
        }

        private async Task<Response> HandleGetOutBoundInventoryBatchesDataRequestAsync(GetOutBoundInventoryBatchesDataRequest getOutBoundInventoryBatchesDataRequest)
        {
            string sql = @"SELECT [RECID],[WORKDOCUMENTID],[INVENTBATCHID],[LINEID],[PRODUCTID] 
                            FROM EXT.TSCINVENTORYINBOUNDOUTBOUNDDOCUMENTLINEBATCH WHERE WORKDOCUMENTID=@workDocumentId";
            using (DatabaseContext dbContext = new DatabaseContext(getOutBoundInventoryBatchesDataRequest.RequestContext))
            {
                //SqlQuery query = new SqlQuery();
                //query.QueryString = sql;
                //query.Parameters.Add("@workDocumentId", getOutBoundInventoryBatchesDataRequest.WorkDocumentId);
                ParameterSet parameters = new ParameterSet();
                parameters.Add("@workDocumentId", getOutBoundInventoryBatchesDataRequest.WorkDocumentId);
                DataSet dataSet = await dbContext.ExecuteQueryDataSetAsync(sql, parameters).ConfigureAwait(false);
                List<OutboundInventoryBatchLine> batches = new List<OutboundInventoryBatchLine>();
                foreach(DataRow row in dataSet.Tables[0].Rows)
                {
                    OutboundInventoryBatchLine batch = new OutboundInventoryBatchLine();
                    batch.BatchId = row["INVENTBATCHID"].ToString();
                    batch.DocumentId = row["WORKDOCUMENTID"].ToString();
                    batch.LineId = row["LINEID"].ToString();
                    batch.ProductId = long.Parse(row["PRODUCTID"].ToString());
                    batch.RecId = long.Parse(row["RECID"].ToString());
                    batches.Add(batch);
                }
                //PagedResult<InventoryBatch> inventoryBatches = await dbContext.ReadEntityAsync<InventoryBatch>(query).ConfigureAwait(false);
                PagedResult<OutboundInventoryBatchLine> inventoryBatches = batches == null ? null : batches.AsPagedResult();
                GetOutBoundInventoryBatchesDataResponse response = new GetOutBoundInventoryBatchesDataResponse(inventoryBatches);
                return response;
            }
        }
    }
}
