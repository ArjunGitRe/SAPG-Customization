//using Microsoft.Dynamics.Commerce.Runtime;
//using Microsoft.Dynamics.Commerce.Runtime.Data.Services.Messages;
//using Microsoft.Dynamics.Commerce.Runtime.DataServices.Messages;
//using Microsoft.Dynamics.Commerce.Runtime.Messages;
//using System;
//using System.Collections.Generic;
//using System.Text;
//using System.Threading.Tasks;

//namespace Tsc.Sapg.CommerceRuntime.Trigger
//{
//    public class ReturnTransactionTrigger : IRequestTriggerAsync
//    {
//        public IEnumerable<Type> SupportedRequestTypes
//        {
//            get
//            {
//                return new[] { typeof(return) };
//            }
//        }

//        public Task OnExecuted(Request request, Response response)
//        {
//            GetReceiptTypesResponse getReceiptTypesResponse = (GetReceiptTypesResponse)response;
//            return Task.CompletedTask;
//        }

//        public Task OnExecuting(Request request)
//        {
//            return Task.CompletedTask;
//        }
//    }
//}
