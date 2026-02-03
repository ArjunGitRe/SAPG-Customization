using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Runtime.Serialization;
using System.Text;

namespace Tsc.Sapg.CommerceRuntime.Model.ExternalApp
{
    [DataContract]
    public class DataTableModel
    {
        // properties are not capital due to json mapping
        [JsonProperty("draw")]
        [DataMember]
        public int Draw { get; set; }

        [JsonProperty("start")]
        [DataMember]
        public int Start { get; set; }

        [JsonProperty("length")]
        [DataMember]
        public int Length { get; set; }

        [JsonProperty("columns")]
        [DataMember]
        public List<Column> Columns { get; set; }

        [JsonProperty("search")]
        [DataMember]
        public Search Search { get; set; }

        [JsonProperty("order")]
        [DataMember]
        public List<Order> Order { get; set; }
    }

    [DataContract]
    public class Column
    {
        [JsonProperty("data")]
        [DataMember]
        public string Data { get; set; }

        [JsonProperty("name")]
        [DataMember]
        public string Name { get; set; }

        [JsonProperty("searchable")]
        [DataMember]
        public bool Searchable { get; set; }

        [JsonProperty("orderable")]
        [DataMember]
        public bool Orderable { get; set; }

        [JsonProperty("search")]
        [DataMember]
        public Search Search { get; set; }
    }

    [DataContract]
    public class Search
    {
        [JsonProperty("value")]
        [DataMember]
        public string Value { get; set; }

        [JsonProperty("regex")]
        [DataMember]
        public string Regex { get; set; }
    }

    [DataContract]
    public class Order
    {
        [JsonProperty("column")]
        [DataMember]
        public int Column { get; set; }

        [JsonProperty("dir")]
        [DataMember]
        public string Dir { get; set; }
    }
}
