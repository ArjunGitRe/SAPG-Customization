using Microsoft.Dynamics.Commerce.Runtime.DataModel;
using System;
using System.Collections.Generic;
using System.Runtime.Serialization;
using System.Text;

namespace Tsc.Sapg.CommerceRuntime.Model
{
    public class ItemName:CommerceEntity
    {
        public ItemName():base("ItemName")
        {       
        }

        [DataMember]
        public long ProductId { get; set; }

        [DataMember]
        public string Name { get; set; }
    }
}

