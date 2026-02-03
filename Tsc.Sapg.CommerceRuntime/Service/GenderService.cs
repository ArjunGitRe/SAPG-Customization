using Microsoft.Dynamics.Commerce.Runtime;
using Microsoft.Dynamics.Commerce.Runtime.Messages;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Text;
using System.Threading.Tasks;
using Tsc.Sapg.CommerceRuntime.Messages.City;
using Tsc.Sapg.CommerceRuntime.Messages.Country;
using Tsc.Sapg.CommerceRuntime.Messages.Gender;
using Tsc.Sapg.CommerceRuntime.Messages.Info;
using Tsc.Sapg.CommerceRuntime.Model;

namespace Tsc.Sapg.CommerceRuntime.Service
{
    public class GenderService: IRequestHandlerAsync
    {
        public IEnumerable<Type> SupportedRequestTypes
        {
            get
            {
                return new[]
                {
                    typeof(GetGenderDetailsRequest)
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

            if (reqType == typeof(GetGenderDetailsRequest))
            {

                return await this.GetGenderDetailsAsync((GetGenderDetailsRequest)request).ConfigureAwait(false);
            }
            else
            {
                string message = string.Format("Request '{0}' is not Supported", reqType);
            }
            throw new NotImplementedException();
        }
        public async Task<Response> GetGenderDetailsAsync(GetGenderDetailsRequest request)
        {
            
            try
            {
                Collection<GenderOption> genderOptions = new Collection<GenderOption>();


                foreach (var name in Enum.GetNames(typeof(Gender)))
                {
                    GenderOption genderOption = new GenderOption();
                    genderOption.Text = name;
                    genderOption.Value = ((int)Enum.Parse(typeof(Gender), name)).ToString();
                    genderOptions.Add(genderOption);
                }

                return new GetGenderDetailsResponse(genderOptions);

            }
            catch (Exception ex)
            {

                throw;
            }
           
        }
    }
}
