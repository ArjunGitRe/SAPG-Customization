using System;
using System.Collections.Generic;
using System.Runtime.Serialization;
using System.Text;

namespace Tsc.Sapg.CommerceRuntime.Model
{
    [DataContract]
    public class DropDownOption
    {
        [DataMember]
         public string Text { get; set; }
        [DataMember]
        public string Value { get; set; }
    }
}
