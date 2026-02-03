
using Microsoft.Dynamics.Commerce.Runtime;
using Microsoft.Dynamics.Commerce.Runtime.Messages;
using System;
using System.Collections.Generic;
using System.Runtime.Serialization;
using System.Text;
using TSC.CashHandOver.CRT.DataModel;

namespace TSC.CashHandOver.CRT.Messages.CashHandOver
{
    public class GetPaymentMethodResponse : Response
    {


        public GetPaymentMethodResponse(IEnumerable<PaymentMethod> paymentMethods)
        {
            PaymentMethods = paymentMethods;
        }

        [DataMember]
        public IEnumerable<PaymentMethod> PaymentMethods { get; private set; }
    }



}


