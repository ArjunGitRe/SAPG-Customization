using Microsoft.Dynamics.Commerce.Runtime;
using Microsoft.Dynamics.Commerce.Runtime.Data;
using Microsoft.Dynamics.Commerce.Runtime.Messages;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Threading.Tasks;
using Tsc.Sapg.CommerceRuntime.Messages.CreateOTPMessage;

namespace Tsc.Sapg.CommerceRuntime.DataSevices
{
    public class OtpService : IRequestHandlerAsync
    {
        static HashSet<int> usedNumbers = new HashSet<int>();
        public IEnumerable<Type> SupportedRequestTypes
        {
            get
            {
                return new[]
                {
                    typeof(CreateOtpRequest)
                };
            }
        }

        public async  Task<Response> Execute(Request request)
        {
            Type reqType = request.GetType();
            if (request == null)
            {
                throw new ArgumentNullException("request");
            }
            else if (request is CreateOtpRequest)
            {
                return await CreateOtp(request).ConfigureAwait(false);
            }
           
            //else if (request is GetAffiliationCodeForCustomerOtpDataRequest)
            //{
            //    return GetAffiliationCode(request);
            //}
            else
            {
                string message = string.Format("Request '{0}' is not supported.", "");
                //Console.WriteLine(message);
                throw new NotSupportedException(message);
            }
        }

        //private async Task<Response> GetAffiliationCode(Request request)
        //{
        //    GetAffiliationCodeForCustomerOtpDataRequest req = request as GetAffiliationCodeForCustomerOtpDataRequest;
        //    List<LoyaltyCustomerCouponOtp> list = IssueLoyaltyCardTrigger.CouponOtpList.Where(details => details.CustomerId == req.CustomerId && details.OTP == req.OTP).ToList();
        //    return new GetAffiliationCodeForCustomerOtpDataResponse(list);
        //}

        
         
        private async Task<Response> CreateOtp(Request request)
        {
            string otp = await GenerateUniqueRandomNumber().ConfigureAwait(false);
            return new CreateOtpResponse(otp);
        }

        public async Task<string> GenerateUniqueRandomNumber()
        {
            Random rand = new Random();
            while (true)
            {
                int randomNumber = rand.Next(100000, 999999);
                if (!usedNumbers.Contains(randomNumber))
                {
                    usedNumbers.Add(randomNumber);
                    return randomNumber.ToString("D6");
                }
            }
        }
    }
}

