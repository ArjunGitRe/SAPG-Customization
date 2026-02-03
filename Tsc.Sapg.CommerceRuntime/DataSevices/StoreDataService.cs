using Microsoft.Dynamics.Commerce.Runtime;
using Microsoft.Dynamics.Commerce.Runtime.Data;
using Microsoft.Dynamics.Commerce.Runtime.Data.Types;
using Microsoft.Dynamics.Commerce.Runtime.Messages;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Tsc.Sapg.CommerceRuntime.Messages.Item;
using Tsc.Sapg.CommerceRuntime.Messages.Report;
using Tsc.Sapg.CommerceRuntime.Messages.Store;
using Tsc.Sapg.CommerceRuntime.Messages.StoreTradeLicense;
using Tsc.Sapg.CommerceRuntime.Model;

namespace Tsc.Sapg.CommerceRuntime.DataSevices
{
    public class StoreDataService: IRequestHandlerAsync
    {
        public IEnumerable<Type> SupportedRequestTypes
        {
            get
            {
                return new[]
                {
                    typeof(GetStoreArabicNameDataRequest),
                    typeof(TaxNumberRequest),
                    typeof(CustomerCountryRequest),
                    typeof(GetStoreTradeLiscenceRequest),
                    typeof(GetCustomerTRNRequest)
                  
                    
                };
            }
        }
        public async Task<Response> Execute(Request request)
        {
            if (request == null)
            {
                throw new ArgumentNullException("request");
            }

            Type reqType = request.GetType();

            if (reqType == typeof(GetStoreArabicNameDataRequest))
            {
                return await this.GetStoreArabicName((GetStoreArabicNameDataRequest)request).ConfigureAwait(false);
            }
            if (reqType == typeof(TaxNumberRequest))
            {
                return await this.GetStoreTaxValue((TaxNumberRequest)request).ConfigureAwait(false);
            }
            if (reqType == typeof(CustomerCountryRequest))
            {
                return await this.GetCustCountry((CustomerCountryRequest)request).ConfigureAwait(false);
            }
            if (reqType == typeof(GetStoreTradeLiscenceRequest))
            {
                return await this.GetStoreTradeLiscence((GetStoreTradeLiscenceRequest)request).ConfigureAwait(false);
            }
            if (reqType == typeof(GetCustomerTRNRequest))
            {
                return await this.GetCustomerTrnNumber((GetCustomerTRNRequest)request).ConfigureAwait(false);
            }
            else
            {
                string message = string.Format("Request '{0}' is not Supported", reqType);
            }
            throw new NotImplementedException();
        }

        private async Task<Response> GetCustCountry(CustomerCountryRequest request)
        {
            try
            {
                string sql = "SELECT NATIONALITY FROM EXT.TSCCUSTOMERADDITIONALINFO WHERE ACCOUNTNUM=@accountNum";
                using (DatabaseContext dbContext = new DatabaseContext(request.RequestContext))
                {
                    SqlQuery query = new SqlQuery();
                    query.QueryString = sql;
                    query.Parameters.Add("@accountNum", request.CustId);
                    string result = await dbContext.ExecuteScalarAsync<string>(query).ConfigureAwait(false);
                    return new CustomerCountryResponse(result);
                }
            }
            catch (Exception ex)
            {
                return new CustomerCountryResponse(null);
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

        public async Task<Response> GetStoreArabicName(GetStoreArabicNameDataRequest request)
        {
            string sql = "SELECT TSCRETAILSTOREARABICNAME FROM  ext.TSCRETAILSTORETABLEEXT WHERE STORENUMBER=@storeNumber";
            using (DatabaseContext dbContext = new DatabaseContext(request.RequestContext))
            {
                SqlQuery query = new SqlQuery();
                query.QueryString = sql;
                query.Parameters.Add("@storeNumber", request.StoreNumber);
                string result = await dbContext.ExecuteScalarAsync<string>(query).ConfigureAwait(false);
                return new GetStoreArabicNameDataResponse(result);
            }
               

        }
        public async Task<Response> GetStoreTradeLiscence(GetStoreTradeLiscenceRequest request)
        {
            string sql = "SELECT TSCSTORETRADELICENSE FROM  ext.TSCRETAILSTORETABLEEXT WHERE STORENUMBER=@storeNumber";
            using (DatabaseContext dbContext = new DatabaseContext(request.RequestContext))
            {
                SqlQuery query = new SqlQuery();
                query.QueryString = sql;
                query.Parameters.Add("@storeNumber", request.StoreNumber);
                string result = await dbContext.ExecuteScalarAsync<string>(query).ConfigureAwait(false);
                return new GetStoreTradeLiscenceResponse(result);
            }

        }
        public async Task<Response> GetCustomerTrnNumber(GetCustomerTRNRequest request)
        {
            try {
            string sql = "select REGISTRATIONNUMBER from ax.TAXREGISTRATION AS TR join ax.DIRPARTYLOCATION AS DP" +
                " ON TR.DIRPARTYLOCATION=DP.RECID JOIN AX.CUSTTABLE CU ON CU.PARTY=DP.PARTY   WHERE CU.ACCOUNTNUM=@custId";
            using (DatabaseContext dbContext = new DatabaseContext(request.RequestContext))
            {
                SqlQuery query = new SqlQuery();
                query.QueryString = sql;
                query.Parameters.Add("@custId", request.CustId);
                string result = await dbContext.ExecuteScalarAsync<string>(query).ConfigureAwait(false);
                if (result == null)
                {
                    result = "";
                }
                return new GetCustomerTRNResponse(result);
            }
            }
            catch (Exception ex)
            {
                return new GetCustomerTRNResponse(null);
            }
        }
    }
}
