using Microsoft.Dynamics.Commerce.Runtime;
using Microsoft.Dynamics.Commerce.Runtime.Data;
using Microsoft.Dynamics.Commerce.Runtime.DataModel;
using Microsoft.Dynamics.Commerce.Runtime.Messages;
using Microsoft.Dynamics.Retail.Diagnostics.Extensions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using Tsc.Sapg.CommerceRuntime.Messages.CustomerExtension;
using Tsc.Sapg.CommerceRuntime.Messages.Item;
using Tsc.Sapg.CommerceRuntime.Messages.PlanetIntegrationDetails.Data;
using Tsc.Sapg.CommerceRuntime.Messages.UpdateCustLoyaltySmsSend;
using Tsc.Sapg.CommerceRuntime.Messages.UpdateIntCustomerLoyalty;
using Tsc.Sapg.CommerceRuntime.Messages.UpdateLoyaltyUsed;
using Tsc.Sapg.CommerceRuntime.Model;

namespace Tsc.Sapg.CommerceRuntime.DataSevices
{
    public class CustomerAdditionalInfomationDataService: IRequestHandlerAsync
    {
        public IEnumerable<Type> SupportedRequestTypes
        {
            get
            {
                return new[]
                {
                    typeof(GetCustomerAdditionalInformationRequest),
                    typeof(SaveCustomerAdditionalInformationDataRequest),
                    typeof(UpdateCustomerAdditionalInformationDataRequest),
                    typeof(GetCustomersAdditionalInformationRequest),
                    typeof(UpdateCustomerLoyaltySmsSendRequest),
                    typeof(UpdateCustomerLoyaltyUsedRequest)  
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

            if (reqType == typeof(GetCustomerAdditionalInformationRequest))
            {
                return await this.GetCustomerAdditionalInfoAsync((GetCustomerAdditionalInformationRequest)request).ConfigureAwait(false);
            }
            if (reqType == typeof(GetCustomersAdditionalInformationRequest))
            {
                return await this.GetCustomersAdditionalInfoAsync((GetCustomersAdditionalInformationRequest)request).ConfigureAwait(false);
            }
            if (reqType == typeof(SaveCustomerAdditionalInformationDataRequest))
            {
                return await this.SaveCustomerAdditionalInfoAsync((SaveCustomerAdditionalInformationDataRequest)request).ConfigureAwait(false);
            }
            if (reqType == typeof(UpdateCustomerAdditionalInformationDataRequest))
            {
                return await this.UpdateCustomerAdditionalInfoAsync((UpdateCustomerAdditionalInformationDataRequest)request).ConfigureAwait(false);
            }
            if (reqType == typeof(UpdateCustomerLoyaltySmsSendRequest))
            {
                return await this.UpdateCustomerLoyaltySmsSend((UpdateCustomerLoyaltySmsSendRequest)request).ConfigureAwait(false);
            }
            if (reqType == typeof(UpdateCustomerLoyaltyUsedRequest))
            {
                return await this.UpdateCustomerLoyaltyUsed((UpdateCustomerLoyaltyUsedRequest)request).ConfigureAwait(false);
            }
            else
            {
                string message = string.Format("Request '{0}' is not Supported", reqType);
            }
            throw new NotImplementedException();
        }

        public async Task<Response> GetCustomerAdditionalInfoAsync(GetCustomerAdditionalInformationRequest request)
        {
            string sql = @"SELECT BIRTHDATE,GENDER,NATIONALITY,CITY,MARKETINGCHANNEL,TRNNUMBER,PROMOTIONSMS,
                          LOYALTYPROMOTION,LOYALTYPROMOTIONINT,ACCOUNTNUM,PHONENUMBERPREFIX FROM [ext].[TSCCUSTOMERADDITIONALINFO] WHERE ACCOUNTNUM=@accountNumber";
            using (DatabaseContext dbContext = new DatabaseContext(request.RequestContext))
            {
                SqlQuery query = new SqlQuery();
                query.QueryString = sql;
                query.Parameters.Add("@accountNumber", request.AccountNumber);
                PagedResult<CustomerAdditionalInfomation> result = await dbContext.ReadEntityAsync<CustomerAdditionalInfomation>(query).ConfigureAwait(false);
                return new GetCustomerAdditionalInformationResponse(result.FirstOrDefault());
            }
        }

        public async Task<Response> GetCustomersAdditionalInfoAsync(GetCustomersAdditionalInformationRequest request)
        {
           
                string sql = @"SELECT BIRTHDATE,GENDER,NATIONALITY,CITY,MARKETINGCHANNEL,TRNNUMBER,PROMOTIONSMS,
                          LOYALTYPROMOTION,LOYALTYPROMOTIONINT,ACCOUNTNUM,PHONENUMBERPREFIX FROM [ext].[TSCCUSTOMERADDITIONALINFO] WHERE ACCOUNTNUM in (@accountNumber)";
                using (DatabaseContext dbContext = new DatabaseContext(request.RequestContext))
                {
                    SqlQuery query = new SqlQuery();
                    query.QueryString = sql;
                    query.Parameters.Add("@accountNumber", string.Join(",",request.AccountNumbers.ToArray()));
                    PagedResult<CustomerAdditionalInfomation> result = await dbContext.ReadEntityAsync<CustomerAdditionalInfomation>(query).ConfigureAwait(false);
                    List<CustomerAdditionalInfomation> customerAdditionalInfos = result.Results.ToList();
                    return new GetCustomersAdditionalInformationResponse(customerAdditionalInfos);
                }
            

        }
       

        public async Task<Response> SaveCustomerAdditionalInfoAsync(SaveCustomerAdditionalInformationDataRequest request)
        {
            string sql = @"INSERT INTO [ext].TSCCUSTOMERADDITIONALINFO (ACCOUNTNUM,BIRTHDATE,GENDER,NATIONALITY,CITY,MARKETINGCHANNEL,TRNNUMBER
                        ,PROMOTIONSMS,LOYALTYPROMOTION,LOYALTYPROMOTIONINT,PHONENUMBERPREFIX) 
                        VALUES (@accNo,@dateOfBirth,@gender,@nationality,@city,@marketing,
                         @trnNumber,@promotionSms,@loyaltyPromotion,@intLoyaltyPromotion,@phonePrefix)";
            using (var dbContext = new DatabaseContext(request.RequestContext))
            {
                SqlQuery query = new SqlQuery();
                query.QueryString = sql;
                query.Parameters.Add("@accNo", request.CustomerAdditionalInfomation.AccountNumber);
                query.Parameters.Add("@dateOfBirth", request.CustomerAdditionalInfomation.DateOfBirth);
                query.Parameters.Add("@gender", request.CustomerAdditionalInfomation.Gender);
                query.Parameters.Add("@nationality", request.CustomerAdditionalInfomation.Nationality);
                query.Parameters.Add("@city", request.CustomerAdditionalInfomation.City);
                query.Parameters.Add("@marketing", request.CustomerAdditionalInfomation.MarketingChannel);
                query.Parameters.Add("@trnNumber", request.CustomerAdditionalInfomation.TrnNumber);
                query.Parameters.Add("@promotionSms", request.CustomerAdditionalInfomation.PromotionSms);
                query.Parameters.Add("@loyaltyPromotion", request.CustomerAdditionalInfomation.LoyaltyPromotion);
                query.Parameters.Add("@intLoyaltyPromotion", request.CustomerAdditionalInfomation.InternationalLoyaltyPromotion);
                query.Parameters.Add("@phonePrefix", request.CustomerAdditionalInfomation.PhonePrefix);
                
                await dbContext.ExecuteNonQueryAsync(query).ConfigureAwait(false);
                return new SaveCustomerAdditionalInformationDataResponse();

            }
        }

        public async Task<Response>UpdateCustomerAdditionalInfoAsync(UpdateCustomerAdditionalInformationDataRequest request)
        {
            string sql = @"UPDATE [ext].TSCCUSTOMERADDITIONALINFO SET BIRTHDATE = @dateOfBirth,
                                GENDER = @gender,
                                NATIONALITY = @nationality,
                                CITY = @city,
                                MARKETINGCHANNEL = @marketing,
                                TRNNUMBER = @trnNumber 
                                WHERE ACCOUNTNUM = @accNo";
            //PHONENUMBERPREFIX=@phonePrefix

            using (var dbContext = new DatabaseContext(request.RequestContext))
            {
                SqlQuery query = new SqlQuery();
                query.QueryString = sql;
                query.Parameters.Add("@accNo", request.CustomerAdditionalInfomation.AccountNumber);
                query.Parameters.Add("@dateOfBirth", request.CustomerAdditionalInfomation.DateOfBirth);
                query.Parameters.Add("@gender", request.CustomerAdditionalInfomation.Gender);
                query.Parameters.Add("@nationality", request.CustomerAdditionalInfomation.Nationality);
                query.Parameters.Add("@city", request.CustomerAdditionalInfomation.City);
                query.Parameters.Add("@marketing", request.CustomerAdditionalInfomation.MarketingChannel);
                query.Parameters.Add("@trnNumber", request.CustomerAdditionalInfomation.TrnNumber);
               // query.Parameters.Add("@phonePrefix", request.CustomerAdditionalInfomation.PhonePrefix);
                //query.Parameters.Add("@promotionSms", request.CustomerAdditionalInfomation.PromotionSms);
                //query.Parameters.Add("@loyaltyPromotion", request.CustomerAdditionalInfomation.LoyaltyPromotion);
                //query.Parameters.Add("@intLoyaltyPromotion", request.CustomerAdditionalInfomation.InternationalLoyaltyPromotion);

                await dbContext.ExecuteNonQueryAsync(query).ConfigureAwait(false);
                return new UpdateCustomerAdditionalInformationDataResponse();

            }

        }
        private async Task<Response> UpdateCustomerLoyaltySmsSend(UpdateCustomerLoyaltySmsSendRequest request)
        {
            string sql = @"update [ext].[TSCCUSTOMERADDITIONALINFO] set PROMOTIONSMS=@Status where ACCOUNTNUM=@accountNumber";
            using (DatabaseContext dbContext = new DatabaseContext(request.RequestContext))
            {
                SqlQuery query = new SqlQuery();
                query.QueryString = sql;
                query.Parameters.Add("@accountNumber", request.CustomerId);
                query.Parameters.Add("@Status", (int)request.Status);
                await dbContext.ExecuteNonQueryAsync(query).ConfigureAwait(false);
                return new UpdateCustomerLoyaltySmsSendResponse();
            }
        }
        private async Task<Response> UpdateCustomerLoyaltyUsed(UpdateCustomerLoyaltyUsedRequest request)
        {
            string sql = @"update [ext].[TSCCUSTOMERADDITIONALINFO] set LOYALTYPROMOTION=@Status where ACCOUNTNUM=@accountNumber";
            using (DatabaseContext dbContext = new DatabaseContext(request.RequestContext))
            {
                SqlQuery query = new SqlQuery();
                query.QueryString = sql;
                query.Parameters.Add("@accountNumber", request.CustomerId);
                query.Parameters.Add("@Status", (int)request.Status);
                await dbContext.ExecuteNonQueryAsync(query).ConfigureAwait(false);
                return new UpdateCustomerLoyaltyUsedResponse();
            }
        }
    }
}
