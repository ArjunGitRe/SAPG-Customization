using Microsoft.Dynamics.Commerce.Runtime;
using Microsoft.Dynamics.Commerce.Runtime.Messages;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Runtime.Serialization;
using System.Text;
using Tsc.Sapg.CommerceRuntime.Model;

namespace Tsc.Sapg.CommerceRuntime.Messages.Info
{
    [DataContract]
    public class GetMarketingChannelInformationResponse:Response
    {
        public GetMarketingChannelInformationResponse(Collection<MarketingChannel> marketingChannels)
        {
            this.MarketingChannels = marketingChannels; 
        }
        [DataMember]
        public Collection<MarketingChannel> MarketingChannels { get; set; }
    }
}
