using Microsoft.Dynamics.Commerce.Runtime.DataModel;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Runtime.Serialization;
using System.Text;

namespace Tsc.Sapg.CommerceRuntime.Model
{
    public class AuthenticatePlanetDetails: CommerceEntity
    {
        public const string RetailChannelIdColumn = "RetailChannelId";
        public const string TerminalColumn = "TscTerminalId";
        public const string ClientIdColumn = "TscClientId";
        public const string ClientSecretColumn = "TscClientSecret";
        public const string GrandTypeColumn = "TscGrandType";
        public const string RecidColumn = "Recid";
        public const string MerchandiseGroupColumn = "TscMerchandiseGroup";
        public AuthenticatePlanetDetails() : base("AuthenticatePlanetDetails")
        {
            
        }
        [Column(RetailChannelIdColumn)]
        [DataMember]
        public string RetailChannelId
        {
            get
            {
                return (string)this[RetailChannelIdColumn];
            }
            set
            {
                this[RetailChannelIdColumn] = value;
            }
        }
        [Column(TerminalColumn)]
        [DataMember]
        public string TscTerminalId
        {
            get
            {
                return (string)this[TerminalColumn];
            }
            set
            {
                this[TerminalColumn] = value;
            }
        }
        [Column(ClientIdColumn)]
        [DataMember]
        public string TscClientId
        {
            get
            {
                return (string)this[ClientIdColumn];
            }
            set
            {
                this[ClientIdColumn] = value;
            }
        }
        [Column(ClientSecretColumn)]
        [DataMember]
        public string TscClientSecret
        {
            get
            {
                return (string)this[ClientSecretColumn];
            }
            set
            {
                this[ClientSecretColumn] = value;
            }
        }
        [Column(GrandTypeColumn)]
        [DataMember]
        public string TscGrandType
        {
            get
            {
                return (string)this[GrandTypeColumn];
            }
            set
            {
                this[GrandTypeColumn] = value;
            }
        }
        [Column(RecidColumn)]
        [DataMember]
        public string Recid
        {
            get
            {
                return (string)this[RecidColumn];
            }
            set
            {
                this[RecidColumn] = value;
            }
        }
        [Column(MerchandiseGroupColumn)]
        [DataMember]
        public string TscMerchandiseGroup
        {
            get
            {
                return (string)this[MerchandiseGroupColumn];
            }
            set
            {
                this[MerchandiseGroupColumn] = value;
            }
        }
    }
}

      
      
      
     
      
      
