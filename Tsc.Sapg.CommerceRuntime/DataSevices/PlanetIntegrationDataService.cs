using Microsoft.Dynamics.Commerce.Runtime;
using Microsoft.Dynamics.Commerce.Runtime.Data;
using Microsoft.Dynamics.Commerce.Runtime.Data.Types;
using Microsoft.Dynamics.Commerce.Runtime.Messages;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Tsc.Sapg.CommerceRuntime.Messages.Item;
using Tsc.Sapg.CommerceRuntime.Messages.PlanetIntegrationDetails;
using Tsc.Sapg.CommerceRuntime.Messages.PlanetIntegrationDetails.Data;
using Tsc.Sapg.CommerceRuntime.Model;

namespace Tsc.Sapg.CommerceRuntime.DataSevices
{
    public class PlanetIntegrationDataService : IRequestHandlerAsync
    {
        public IEnumerable<Type> SupportedRequestTypes
        {
            get
            {
                return new[]
                {
                    typeof(SavePlanetIntegrationDataRequest),
                    typeof(GetPlanetIntegrationDataRequest),
                    typeof(UpdatePlanetIntegrationDataRequest),
                    typeof(UpdatePlanetTaxRefundNumberRequest),
                    typeof(GetPlanetIntegrationListDataRequest),
                    typeof(CancelPlanetTaxRefundNumberRequest),
                    typeof(GetItemNameProductsDataRequest)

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
            if (request is SavePlanetIntegrationDataRequest planetReq)
            {
                var plReq = await SavePlanetDetailsAsync(planetReq).ConfigureAwait(false);
                return plReq;
            }
            if (request is UpdatePlanetTaxRefundNumberRequest planetRefundReq)
            {
                var plReq = await UpdatePlanetTaxRefundAsync(planetRefundReq).ConfigureAwait(false);
                return plReq;
            }
            if (request is UpdatePlanetIntegrationDataRequest planetUpdateReqt)
            {
                var upReq = await UpdatePlanetDetailsAsync(planetUpdateReqt).ConfigureAwait(false);
                return upReq;
            }
            /* if (reqType == typeof(SavePlanetIntegrationDetailsRequest))
             {
                 await this.SavePlanetDetailsAsync((SavePlanetIntegrationDetailsRequest)request).ConfigureAwait(false);
                 return new SavePlanetIntegrationDetailsResponse("", "");
             }*/
            if (request is GetPlanetIntegrationDataRequest getReq)
            {
                var resp = await HandleGetPlanetDetailsAsync(getReq).ConfigureAwait(false);
                return resp;
            }
            if (request is GetPlanetIntegrationListDataRequest getDataListReq)
            {
                var resp = await HandleGetPlanetDetailsDataListAsync(getDataListReq).ConfigureAwait(false);
                return resp;
            }
            if (request is CancelPlanetTaxRefundNumberRequest planetCancelRefundReq)
            {
                var plReqCancel = await CancelPlanetTaxRefundAsync(planetCancelRefundReq).ConfigureAwait(false);
                return plReqCancel;
            }
            if (request is GetItemNameProductsDataRequest planetProductReq)
            {
                var plProdReq = await GetProductNameAsync(planetProductReq).ConfigureAwait(false);
                return plProdReq;
            }
            else
            {
                string message = string.Format("Request '{0}' is not Supported", reqType);
            }
            throw new NotImplementedException();
        }

        public async Task<Response> HandleGetPlanetDetailsDataListAsync(GetPlanetIntegrationListDataRequest request)
        {
            string sql = @"SELECT FIRSTNAME, LASTNAME, BIRTHDATE, GENDER, NATIONALITY, COUNTRYOFRESIDENCE, CHANNEL, PHONENUMBER, RECID,SHOPPERIDENTITYDOCUMENTTYPE, SHOPPERIDENTITYDOCUMENTNUMBER, SHOPPERIDENTITYDOCUMENTEXPIRATIONDATE, 
                            SHOPPERIDENTITYDOCUMENTISSUEDBY, TRANSACTIONID, TAXREFUNDCODE,STATUS FROM [ext].[RETAILTRANSACTIONPLANETTRANS] WHERE FIRSTNAME LIKE (@searchText)
                            OR PHONENUMBER LIKE (@searchText) ORDER BY CREATEDDATETIME OFFSET @skip ROWS FETCH NEXT @top ROWS ONLY";
            string searchText = request.SearchText;
            using (DatabaseContext dbContext = new DatabaseContext(request.RequestContext))
            {
                SqlQuery query = new SqlQuery();
                query.QueryString = sql;
                query.Parameters.Add("@searchText", $"%{searchText}%");
                query.Parameters.Add("@skip", request.Skip);
                query.Parameters.Add("@top", request.Size);
                PagedResult<PlanetIntegration> result = await dbContext.ReadEntityAsync<PlanetIntegration>(query).ConfigureAwait(false);
                return new GetPlanetIntegrationListDataResponse(result);
            }
        }

        public async Task<GetPlanetIntegrationDataResponse> HandleGetPlanetDetailsAsync(GetPlanetIntegrationDataRequest request)
        {
            string sql = @"SELECT TOP 1 FIRSTNAME,LASTNAME,BIRTHDATE,GENDER,NATIONALITY,COUNTRYOFRESIDENCE,CHANNEL,PHONENUMBER,RECID,SHOPPERIDENTITYDOCUMENTTYPE,
                           SHOPPERIDENTITYDOCUMENTNUMBER,SHOPPERIDENTITYDOCUMENTEXPIRATIONDATE,SHOPPERIDENTITYDOCUMENTISSUEDBY,TRANSACTIONID,TAXREFUNDCODE,STATUS
                           FROM [ext].[RETAILTRANSACTIONPLANETTRANS] WHERE TRANSACTIONID=@transactionId";
            using (DatabaseContext dbContext = new DatabaseContext(request.RequestContext))
            {
                SqlQuery query = new SqlQuery();
                query.QueryString = sql;
                query.Parameters.Add("@transactionId", request.TransactionId);
                PagedResult<PlanetIntegration> result = await dbContext.ReadEntityAsync<PlanetIntegration>(query).ConfigureAwait(false);
                return new GetPlanetIntegrationDataResponse(result.FirstOrDefault());
            }
        }


        public async Task<SavePlanetIntegrationDataResponse> SavePlanetDetailsAsync(SavePlanetIntegrationDataRequest request)
        {
            string sql = @"INSERT INTO [ext].[RETAILTRANSACTIONPLANETTRANS](FIRSTNAME,LASTNAME,BIRTHDATE,GENDER,NATIONALITY,COUNTRYOFRESIDENCE,CHANNEL,PHONENUMBER,TRANSACTIONID,
                            SHOPPERIDENTITYDOCUMENTTYPE,SHOPPERIDENTITYDOCUMENTNUMBER,SHOPPERIDENTITYDOCUMENTEXPIRATIONDATE,
                            SHOPPERIDENTITYDOCUMENTISSUEDBY,DATAAREAID)VALUES(@fname,@lname,@dob,@gender,@nation,@resid,@channel,
                            @phone,@transactionid,@docType,@docNum,@docExp,@issBy,@dataAreaId)";
            using (DatabaseContext dbContext = new DatabaseContext(request.RequestContext))
            {

                SqlQuery query = new SqlQuery();
                query.QueryString = sql;
                query.Parameters.Add("@fname", request.PlanetIntegraton.FirstName);
                query.Parameters.Add("@lname", request.PlanetIntegraton.LastName);
                query.Parameters.Add("@dob", request.PlanetIntegraton.BirthDate);
                query.Parameters.Add("@gender", request.PlanetIntegraton.Gender);
                query.Parameters.Add("@nation", request.PlanetIntegraton.Nationality);
                query.Parameters.Add("@resid", request.PlanetIntegraton.CountryOfResidence.Trim());
                query.Parameters.Add("@channel", request.RequestContext.GetChannel().RecordId);
                query.Parameters.Add("@phone", request.PlanetIntegraton.PhoneNumber);
                query.Parameters.Add("@transactionid", request.PlanetIntegraton.TransactionId);
                query.Parameters.Add("@docType", request.PlanetIntegraton.ShopperIdentityDocumentType);
                query.Parameters.Add("@docNum", request.PlanetIntegraton.ShopperIdentityDocumentNumber);
                query.Parameters.Add("@docExp", request.PlanetIntegraton.ShopperIdentityDocumentExpirationDate);
                query.Parameters.Add("@issBy", request.PlanetIntegraton.ShopperIdentityDocumentIssuedBy);
                query.Parameters.Add("@dataAreaId", request.RequestContext.GetChannelConfiguration().InventLocationDataAreaId);

                await dbContext.ExecuteNonQueryAsync(query).ConfigureAwait(false);
                return new SavePlanetIntegrationDataResponse("", "success");



            }
        }
        public async Task<UpdatePlanetIntegrationDataResponse> UpdatePlanetDetailsAsync(UpdatePlanetIntegrationDataRequest request)
        {
            string sql = @"UPDATE [ext].[RETAILTRANSACTIONPLANETTRANS] SET FIRSTNAME = @fname,LASTNAME = @lname,BIRTHDATE = @dob,GENDER = @gender,NATIONALITY = @nation,
                           COUNTRYOFRESIDENCE = @resid,PHONENUMBER = @phone,SHOPPERIDENTITYDOCUMENTTYPE = @docType,SHOPPERIDENTITYDOCUMENTNUMBER = @docNum,
                           SHOPPERIDENTITYDOCUMENTEXPIRATIONDATE = @docExp,SHOPPERIDENTITYDOCUMENTISSUEDBY = @issBy WHERE TRANSACTIONID=@transactionId";
            using (DatabaseContext dbContext = new DatabaseContext(request.RequestContext))
            {

                SqlQuery query = new SqlQuery();
                query.QueryString = sql;
                query.Parameters.Add("@fname", request.PlanetIntegration.FirstName);
                query.Parameters.Add("@lname", request.PlanetIntegration.LastName);
                query.Parameters.Add("@dob", request.PlanetIntegration.BirthDate);
                query.Parameters.Add("@gender", request.PlanetIntegration.Gender);
                query.Parameters.Add("@nation", request.PlanetIntegration.Nationality);
                query.Parameters.Add("@resid", request.PlanetIntegration.CountryOfResidence);
                query.Parameters.Add("@phone", request.PlanetIntegration.PhoneNumber);
                query.Parameters.Add("@docType", request.PlanetIntegration.ShopperIdentityDocumentType);
                query.Parameters.Add("@docNum", request.PlanetIntegration.ShopperIdentityDocumentNumber);
                query.Parameters.Add("@docExp", request.PlanetIntegration.ShopperIdentityDocumentExpirationDate);
                query.Parameters.Add("@issBy", request.PlanetIntegration.ShopperIdentityDocumentIssuedBy);

                query.Parameters.Add("@transactionId", request.TransactionId);


                await dbContext.ExecuteNonQueryAsync(query).ConfigureAwait(false);
                return new UpdatePlanetIntegrationDataResponse("Success");


            }
        }
        public async Task<UpdatePlanetTaxRefundNumberResponse> UpdatePlanetTaxRefundAsync(UpdatePlanetTaxRefundNumberRequest request)
        {
            string sql = @"UPDATE [ext].[RETAILTRANSACTIONPLANETTRANS] SET TAXREFUNDCODE = @taxRefund , STATUS= 'ACTIVE' WHERE TRANSACTIONID = @transactionId;";
            using (DatabaseContext dbContext = new DatabaseContext(request.RequestContext))
            {
                SqlQuery query = new SqlQuery();
                query.QueryString = sql;
                query.Parameters.Add("@taxRefund", request.TaxRefundCode);

                query.Parameters.Add("@transactionId", request.TransactionId);

                await dbContext.ExecuteNonQueryAsync(query).ConfigureAwait(false);
                return new UpdatePlanetTaxRefundNumberResponse("Success");
            }

        }

        //public async Task<CancelPlanetTaxRefundNumberResponse> CancelPlanetTaxRefundAsync(CancelPlanetTaxRefundNumberRequest request)
        //{
        //    string sql = @"DELETE FROM [ext].[RETAILTRANSACTIONPLANETTRANS] WHERE TRANSACTIONID = @transactionId;";
        //    using (DatabaseContext dbContext = new DatabaseContext(request.RequestContext))
        //    {
        //        SqlQuery query = new SqlQuery();
        //        query.QueryString = sql;
        //        query.Parameters.Add("@transactionId", request.TransactionId);

        //        await dbContext.ExecuteNonQueryAsync(query).ConfigureAwait(false);
        //        return new CancelPlanetTaxRefundNumberResponse();
        //    }

        //}
        public async Task<CancelPlanetTaxRefundNumberResponse> CancelPlanetTaxRefundAsync(CancelPlanetTaxRefundNumberRequest request)
        {
            string sql = @"UPDATE [ext].[RETAILTRANSACTIONPLANETTRANS]  SET STATUS ='CANCELLED' WHERE TRANSACTIONID = @transactionId;";
            using (DatabaseContext dbContext = new DatabaseContext(request.RequestContext))
            {
                SqlQuery query = new SqlQuery();
                query.QueryString = sql;
                query.Parameters.Add("@transactionId", request.TransactionId);

                await dbContext.ExecuteNonQueryAsync(query).ConfigureAwait(false);
                return new CancelPlanetTaxRefundNumberResponse();
            }

        }
        public async Task<Response> GetProductNameAsync(GetItemNameProductsDataRequest request)
        {
            try
            {
                string sql = @"SELECT NAME,PRODUCT FROM EXT.ECORESPRODUCTTRANSLATIONVIEW WHERE PRODUCT IN (@productIds)  AND LANGUAGEID = 'en-us'";

                using (DatabaseContext dbContext = new DatabaseContext(request.RequestContext))
                {

                    SqlQuery query = new SqlQuery();

                    StringBuilder whereCondition = new StringBuilder();
                    foreach (long productId in request.ProductIds)
                    {
                        whereCondition.Append($"{productId}, ");
                    }
                    string parameterValue = whereCondition.ToString().Trim().Trim(',');
                    sql = sql.Replace("@productIds", parameterValue);
                    query.QueryString = sql;
                    //query.Parameters.Add("@productIds", parameterValue);
                    DataSet resultList = await dbContext.ExecuteQueryDataSetAsync(sql, new ParameterSet()).ConfigureAwait(false);

                    List<ItemName> itemNames = new List<ItemName>();

                    foreach (DataRow item in resultList.Tables[0].Rows)
                    {

                        long productId = Convert.ToInt64(item["PRODUCT"]);
                        string name = Convert.ToString(item["NAME"]);

                        // Create a new ItemName object and add it to the list.
                        itemNames.Add(new ItemName { ProductId = productId, Name = name });


                    }
                    return new GetItemNameProductsDataResponse(itemNames);
                }

            }
            catch (Exception ex)
            {
                return new GetItemNameProductsDataResponse(null);
            }

        }

    }
}

