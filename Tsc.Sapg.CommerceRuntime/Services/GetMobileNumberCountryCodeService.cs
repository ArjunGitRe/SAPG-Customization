using Microsoft.Dynamics.Commerce.Runtime;
using Microsoft.Dynamics.Commerce.Runtime.Data;
using Microsoft.Dynamics.Commerce.Runtime.Messages;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Tsc.Sapg.CommerceRuntime.Messages.Country;
using Tsc.Sapg.CommerceRuntime.Messages.GetPhoneDetails;
using Tsc.Sapg.CommerceRuntime.Messages.GetCustomerLoyaltyCard;
using Tsc.Sapg.CommerceRuntime.Messages.GetPhoneNumber;
using Tsc.Sapg.CommerceRuntime.Messages.InventoryBatch.Data;
using Tsc.Sapg.CommerceRuntime.Messages.PhonePrefix;
using Tsc.Sapg.CommerceRuntime.Messages.SmsOptionMessage;
using Tsc.Sapg.CommerceRuntime.Model;
using System.Collections.ObjectModel;

namespace Tsc.Sapg.CommerceRuntime.Services
{
    public class GetMobileNumberCountryCodeService : IRequestHandlerAsync
    {
        public IEnumerable<Type> SupportedRequestTypes
        {
            get
            {
                return new[]
                {
                   
                    typeof (GetMobileNumberCountryCodesRequest),
                    typeof (CheckPhoneNumberExistsRequest),
                    typeof (GetCountryWisePhoneNumberLengthRequest)
                   

                };
            }
        }

        public async Task<Response> Execute(Request request)
        {
            if (request == null)
            {
                throw new ArgumentNullException("request");
            }
            else if (request is GetMobileNumberCountryCodesRequest getMobileNumberCountryCodesRequest)
            {
                return await GetMobileNumberCountryCode(getMobileNumberCountryCodesRequest).ConfigureAwait(false);
            }
            else if (request is CheckPhoneNumberExistsRequest checkPhoneNumberExistsRequest)
            {
                return await CheckPhoneNumberExists(checkPhoneNumberExistsRequest).ConfigureAwait(false);
            }
            else if (request is GetCountryWisePhoneNumberLengthRequest getCountryWisePhoneNumberLengthRequest)
            {
                return await GetCountryWisePhoneNumberLength(getCountryWisePhoneNumberLengthRequest).ConfigureAwait(false);
            }
            else
            {
                string message = string.Format("Request '{0}' is not supported.", "");
                Console.WriteLine(message);
                throw new NotSupportedException(message);
            }
        }

        private async Task<Response> CheckPhoneNumberExists(CheckPhoneNumberExistsRequest checkPhoneNumberExistsRequest)
        {
            string query = @"SELECT COUNT(*)FROM ax.LOGISTICSELECTRONICADDRESS WHERE TYPE = 1 AND LOCATOR = @phone";
            SqlQuery sqlQuery = new SqlQuery();
            sqlQuery.QueryString = query;
            sqlQuery.Parameters.Add("@phone", checkPhoneNumberExistsRequest.Phone);
            using (DatabaseContext dbContext = new DatabaseContext(checkPhoneNumberExistsRequest.RequestContext))
            {
                int count =await dbContext.ExecuteScalarAsync<int>(sqlQuery).ConfigureAwait(false);
                return new CheckPhoneNumberExistsResponse(count);
            }
        }

        private async Task<Response> GetMobileNumberCountryCode(GetMobileNumberCountryCodesRequest request)
        {

            if (string.IsNullOrEmpty(request.LanguageId))
            {
                request.LanguageId = request.RequestContext.LanguageId;
            }
            string sql = @"select MOBILECOUNTRYCODE,MOBILENUMBERLENGTH,COUNTRYREGIONID,LONGNAME,SHORTNAME,LANGUAGEID from ext.TSCCOUNTRYCODEVIEW WHERE LANGUAGEID=@languageId";
            using (DatabaseContext dbContext = new DatabaseContext(request.RequestContext))
            {
                SqlQuery query = new SqlQuery();
                query.QueryString = sql;
                query.Parameters.Add("@languageId", request.LanguageId);
                PagedResult<Model.CountryCode> result = await dbContext.ReadEntityAsync<Model.CountryCode>(query).ConfigureAwait(false);
                if (result != null && result.TotalCount > 0)
                {
                    result = result.OrderBy(x => x.LongName).AsPagedResult();
                }
                Collection<Model.CountryCode> colData = new Collection<Model.CountryCode>();
                colData.AddRange(result);
                return new GetMobileNumberCountryCodesResponse(colData);
            }

           
        }
      
            private async Task<Response> GetCountryWisePhoneNumberLength(GetCountryWisePhoneNumberLengthRequest request)
            {
            if (string.IsNullOrEmpty(request.LanguageId))
            {
                request.LanguageId = request.RequestContext.LanguageId;
            }
            string query = @"SELECT MOBILENUMBERLENGTH FROM ext.TSCCOUNTRYCODEVIEW WHERE MOBILECOUNTRYCODE = @prefix AND LANGUAGEID = @languageId";
            SqlQuery sqlQuery = new SqlQuery();
            sqlQuery.QueryString = query;
            sqlQuery.Parameters.Add("@languageId", request.LanguageId);
            sqlQuery.Parameters.Add("@prefix", request.Prefix);
            using (DatabaseContext dbContext = new DatabaseContext(request.RequestContext))
            {
                int mobileNumberLength = await dbContext.ExecuteScalarAsync<int>(sqlQuery).ConfigureAwait(false);
                return new GetCountryWisePhoneNumberLengthResponse(mobileNumberLength);
            }

        }

    }
}
