using Microsoft.Dynamics.Commerce.Runtime;
using Microsoft.Dynamics.Commerce.Runtime.Data;
using Microsoft.Dynamics.Commerce.Runtime.Messages;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Tsc.Sapg.CommerceRuntime.Enums;
using Tsc.Sapg.CommerceRuntime.Messages.Report;
using Tsc.Sapg.CommerceRuntime.Messages.Store;
using Tsc.Sapg.CommerceRuntime.Messages.Zatca;
using Tsc.Sapg.CommerceRuntime.Messages.Zatca.Data;
using Tsc.Sapg.CommerceRuntime.Messages.Zatca.Send;
using Tsc.Sapg.CommerceRuntime.Model;
using Tsc.Sapg.CommerceRuntime.Model.Zatca;

namespace Tsc.Sapg.CommerceRuntime.DataSevices.Zacta
{
    public class ZactaSellerDataService : IRequestHandlerAsync
    {
        public IEnumerable<Type> SupportedRequestTypes
        {
            get
            {
                return new[]
                {
                    typeof(GetStoreDetailsDataRequest),
                    typeof(TaxNumberRequest),
                    typeof(SaveQrCodeDataRequest),
                    typeof(GetQrCodeDataRequest),
                    typeof(SaveZatcaLogDataRequest),
                    typeof(GetCustomerZatcaDataRequest),
                    typeof(GetOrginalReceiptIdDataRequest),
                    typeof(GetZatcaDataRequest),
                    typeof(UpdateZatcaRequest),
                    typeof(GetZatcaShiftDetailsRequest)
                };
            }
        }

        public async  Task<Response> Execute(Request request)
        {

            if (request == null)
            {
                throw new ArgumentNullException("request");
            }

            Type reqType = request.GetType();

            if (reqType == typeof(GetStoreDetailsDataRequest))
            {
                return await this.GetStoreInfo((GetStoreDetailsDataRequest)request).ConfigureAwait(false);
            }
            if (reqType == typeof(TaxNumberRequest))
            {
                return await this.GetStoreTaxValue((TaxNumberRequest)request).ConfigureAwait(false);
            }
            if (reqType == typeof(SaveQrCodeDataRequest))
            {
                return await this.SaveQrCodeDataAsync((SaveQrCodeDataRequest)request).ConfigureAwait(false);
            }
            if (reqType == typeof(GetQrCodeDataRequest))
            {
                return await this.GetQrCodeDataAsync((GetQrCodeDataRequest)request).ConfigureAwait(false);
            }
            if (reqType == typeof(SaveZatcaLogDataRequest))
            {
                return await this.SaveLogDataAsync((SaveZatcaLogDataRequest)request).ConfigureAwait(false);
            }
            if (reqType == typeof(GetCustomerZatcaDataRequest))
            {
                return await this.GetCustZatcaCustInfoAsync((GetCustomerZatcaDataRequest)request).ConfigureAwait(false);
            }
            if (reqType == typeof(GetOrginalReceiptIdDataRequest))
            {
                return await this.GetOrginalReceiptAsync((GetOrginalReceiptIdDataRequest)request).ConfigureAwait(false);
            }
            if (reqType == typeof(GetZatcaDataRequest))
            {
                return await this.GetZatcaDetailstAsync((GetZatcaDataRequest)request).ConfigureAwait(false);
            }
            if (reqType == typeof(UpdateZatcaRequest))
            {
                return await this.UpdateZatcaDetailstAsync((UpdateZatcaRequest)request).ConfigureAwait(false);
            }
            if (reqType == typeof(GetZatcaShiftDetailsRequest))
            {
                return await this.GetZatcaShiftDetailstAsync((GetZatcaShiftDetailsRequest)request).ConfigureAwait(false);
            }
            else
            {
                string message = string.Format("Request '{0}' is not Supported", reqType);
            }
            throw new NotImplementedException();
        }


        private async Task<Response> GetZatcaShiftDetailstAsync(GetZatcaShiftDetailsRequest request)
        {
            string sql = @"SELECT COUNT(*) AS STATUS FROM EXT.TSCRETAILZATCATRANS WHERE STATUS = @status AND STORE=@store AND TERMINAL=@terminal";
            using (DatabaseContext dbContext = new DatabaseContext(request.RequestContext))
            {
                SqlQuery query = new SqlQuery();
                query.QueryString = sql;
                query.Parameters.Add("@status", (int)ZatcaStatus.Error);
                query.Parameters.Add("@store", request.RequestContext.GetDeviceConfiguration().StoreNumber);
                query.Parameters.Add("@terminal", request.RequestContext.GetDeviceConfiguration().TerminalId);
                int result = await dbContext.ExecuteScalarAsync<int>(query).ConfigureAwait(false);
                return new GetZatcaShiftDetailsResponse(result);
            }
        }

        private async Task<Response> UpdateZatcaDetailstAsync(UpdateZatcaRequest request)
        {
            string sql = @"UPDATE EXT.TSCRETAILZATCATRANS SET QRCODE = @qrCode,STATUS = @status, ERRORMESSAGE = @errorMessage WHERE TRANSACTIONID = @transId";
            using (DatabaseContext dbContext = new DatabaseContext(request.RequestContext))
            {
                SqlQuery query = new SqlQuery();
                query.QueryString = sql;
                query.Parameters.Add("@qrCode", request.QrCodeDetails.QRCODE);
                query.Parameters.Add("@status", request.QrCodeDetails.STATUS);
                query.Parameters.Add("@errorMessage", request.QrCodeDetails.ERRORMESSAGE);
                query.Parameters.Add("@transId", request.TransactionId);

                await dbContext.ExecuteNonQueryAsync(query).ConfigureAwait(false);
                return new UpdateZatcaResponse();
            }
        }

        private async Task<Response> GetZatcaDetailstAsync(GetZatcaDataRequest request)
        {
            string sql = @"SELECT TERMINAL,STORE,TRANSACTIONID,TRANSDATE,RECEIPTID,STATUS,
                           ERRORMESSAGE FROM ext.TSCRETAILZATCATRANS WHERE  RECEIPTID LIKE (@searchText) 
                           OR TRANSDATE LIKE(@searchText)  ORDER BY TRANSDATE OFFSET @skip ROWS FETCH NEXT @top ROWS ONLY";
            string searchText = request.SearchText;
            using (DatabaseContext dbContext = new DatabaseContext(request.RequestContext))
            {
                SqlQuery query = new SqlQuery();
                query.QueryString = sql;
                query.Parameters.Add("@searchText", $"%{searchText}%");
                query.Parameters.Add("@skip", request.Skip);
                query.Parameters.Add("@top", request.Size);
                PagedResult<QrCodeModel> result = await dbContext.ReadEntityAsync<QrCodeModel>(query).ConfigureAwait(false);
                return new GetZatcaDataResponse(result);
            }
        }

        private async Task<Response> GetOrginalReceiptAsync(GetOrginalReceiptIdDataRequest request)
        {
            string sql = "SELECT RECEIPTID FROM EXT.TSCRETAILTRANSACTIONTABLEVIEW WHERE TRANSACTIONID=@transId";
            using (DatabaseContext dbContext = new DatabaseContext(request.RequestContext))
            {
                SqlQuery query = new SqlQuery();
                query.QueryString = sql;
                query.Parameters.Add("@transId", request.ReturnTransId);
                string result = await dbContext.ExecuteScalarAsync<string>(query).ConfigureAwait(false);
                return new GetOrginalReceiptIdDataResponse(result);
            }
        }

        private async Task<Response> GetCustZatcaCustInfoAsync(GetCustomerZatcaDataRequest request)
        {
           string sql = @"SELECT [FIRSTNAME],[LASTNAME],[LONGNAME],[COUNTRYREGIONID],[CITY],[ZIPCODE],[STREET] FROM [ext].[TSCCUSTOMERDETAILSVIEW] where ACCOUNTNUM =@accNo";

            using (DatabaseContext dbContext = new DatabaseContext(request.RequestContext))
            {
                SqlQuery query = new SqlQuery();
                query.QueryString = sql;
                query.Parameters.Add("@accNo", request.AccountNumber);
                PagedResult<ZatcaCustomerModel> result = await dbContext.ReadEntityAsync<ZatcaCustomerModel>(query).ConfigureAwait(false);
                return new GetCustomerZatcaDataResponse(result);
            }
        }

        private async Task<Response> SaveLogDataAsync(SaveZatcaLogDataRequest request)
        {
            string sql = @"INSERT INTO [EXT].[TSCZATCAERRORLOG](TERMINAL,STORE,TRANSACTIONID,DATAAREAID,
                           RECEIPTID,ERRORMESSAGE,JSONREQUEST)VALUES(@terminal,@store,@transactionId,@dataAreaId,@receiptId,@errorMessage,@jsonRequest)";

            using (DatabaseContext dbContext = new DatabaseContext(request.RequestContext))
            {
                SqlQuery query = new SqlQuery();
                query.QueryString = sql;
                query.Parameters.Add("@terminal", request.RequestContext.GetDeviceConfiguration().TerminalId);
                query.Parameters.Add("@store", request.RequestContext.GetDeviceConfiguration().StoreNumber);
                query.Parameters.Add("@dataAreaId", request.RequestContext.GetChannelConfiguration().InventLocationDataAreaId);
                query.Parameters.Add("transactionId", request.ZatcaLogModel.TRANSACTIONID);
                query.Parameters.Add("receiptId", request.ZatcaLogModel.RECEIPTID);
                query.Parameters.Add("errorMessage", request.ZatcaLogModel.ERRORMESSAGE);
                query.Parameters.Add("@jsonRequest",request.ZatcaLogModel.JSONREQUEST);

                await dbContext.ExecuteNonQueryAsync(query).ConfigureAwait(false);
                return new SaveZatcaLogDataResponse();
            }
        }
      
        private async Task<GetQrCodeDataResponse> GetQrCodeDataAsync(GetQrCodeDataRequest request)
        {
            string sql = "SELECT QRCODE FROM [ext].[TSCRETAILZATCATRANS] WHERE TRANSACTIONID=@transactionId";
            try
            {
                using (DatabaseContext dbContext = new DatabaseContext(request.RequestContext))
                {
                    SqlQuery query = new SqlQuery();
                    query.QueryString = sql;
                    query.Parameters.Add("@transactionId", request.TransactionId);
                    string result = await dbContext.ExecuteScalarAsync<string>(query).ConfigureAwait(false);
                    if (result == null)
                    {
                        return new GetQrCodeDataResponse(null);
                    }
                    return new GetQrCodeDataResponse(result);
                    
                }
            }
            catch (Exception ex)
            {
                Console.Error.WriteLine($"Error retrieving QR code data: {ex.Message}");
                return new GetQrCodeDataResponse(null);
            }
        }

        private async Task<SaveQrCodeDataResponse> SaveQrCodeDataAsync(SaveQrCodeDataRequest request)
        {
            string sql = @"INSERT INTO [EXT].[TSCRETAILZATCATRANS](TERMINAL,STORE,TRANSACTIONID,DATAAREAID,TRANSDATE,ERRORMESSAGE,STATUS,
                           RECEIPTID,QRCODE)VALUES(@terminal,@store,@transactionId,@dataAreaId,@transDate,@errorMessage,@status,@receiptId,@qrCode)";

            using (DatabaseContext dbContext = new DatabaseContext(request.RequestContext))
            {
                SqlQuery query = new SqlQuery();
                query.QueryString = sql;
                query.Parameters.Add("@terminal", request.RequestContext.GetDeviceConfiguration().TerminalId);
                query.Parameters.Add("@store", request.RequestContext.GetDeviceConfiguration().StoreNumber);
                query.Parameters.Add("@transactionId", request.QrCode.TransactionId);
                query.Parameters.Add("@dataAreaId", request.RequestContext.GetChannelConfiguration().InventLocationDataAreaId);
                query.Parameters.Add("@transDate", request.QrCode.TRANSDATE);
                query.Parameters.Add("@errorMessage", request.QrCode.ERRORMESSAGE);
                query.Parameters.Add("@status",request.QrCode.STATUS);
                query.Parameters.Add("@receiptId", request.QrCode.RECEIPTID);
                query.Parameters.Add("@qrCode", request.QrCode.QRCODE);

                await dbContext.ExecuteNonQueryAsync(query).ConfigureAwait(false);
                return new SaveQrCodeDataResponse();
            }
        }

        private async Task<Response> GetStoreTaxValue(TaxNumberRequest request)
        {
            string sql = "SELECT TAXIDENTIFICATIONNUMBER FROM EXT.TSCRETAILSTORETABLEVIEW WHERE STORENUMBER=@storeNumber";
            using (DatabaseContext dbContext = new DatabaseContext(request.RequestContext))
            {
                SqlQuery query = new SqlQuery();
                query.QueryString = sql;
                query.Parameters.Add("@storeNumber", request.StoreNumber);
                string result = await dbContext.ExecuteScalarAsync<string>(query).ConfigureAwait(false);
                return new TaxNumberResponse(result);
            }
        }

        private async Task<Response> GetStoreInfo(GetStoreDetailsDataRequest request)
        {
            string sql = @"SELECT * FROM EXT.TSCSTOREVIEWEXT WHERE STORENUMBER = @storeNumber";
            using (DatabaseContext dbContext = new DatabaseContext(request.RequestContext))
            {
                SqlQuery query = new SqlQuery();
                query.QueryString = sql;
                query.Parameters.Add("@STORENUMBER", request.StoreId);
                PagedResult<StoreInfoModel> result = await dbContext.ReadEntityAsync<StoreInfoModel>(query).ConfigureAwait(false);
                return new GetStoreDetailsDataResponse(result);
            }
        }
    }
}
