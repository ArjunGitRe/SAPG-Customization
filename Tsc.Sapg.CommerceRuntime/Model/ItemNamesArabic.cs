using Microsoft.Dynamics.Commerce.Runtime.DataModel;
using System;
using System.Collections.Generic;
using System.Runtime.Serialization;
using System.Text;

namespace Tsc.Sapg.CommerceRuntime.Model
{
    public class ItemNamesArabic : CommerceEntity
    {
        public ItemNamesArabic() : base("ItemNamesArabic")
        {

        }
        [DataMember]
        public long ProductId { get; set; }

        [DataMember]
        public string Name { get; set; }
    }
}

