using Microsoft.Dynamics.Commerce.Runtime.ComponentModel.DataAnnotations;
using Microsoft.Dynamics.Commerce.Runtime.DataModel;
using System;
using System.Collections.Generic;
using SystemAnnotations = System.ComponentModel.DataAnnotations;
using System.Text;
using System.Runtime.Serialization;

namespace Tsc.Sapg.CommerceRuntime.Model.Inventory
{
    [DataContract]
    public class OutboundInventoryBatchLine: CommerceEntity
    {
        const string RecIdColumn = "RECID";
        const string DocumentIdColumn = "WORKDOCUMENTID";
        const string LineIdColumn = "LINEID";
        const string ProductIdColumn = "PRODUCTID";
        const string BatchNoColumn = "INVENTBATCHID";


        public OutboundInventoryBatchLine(): base("InventoryBatch")
        {

        }

        [SystemAnnotations.Key]
        [Key]
        [DataMember]
        [Column(RecIdColumn)]
        public long RecId { 
            get {
                return (long)this[RecIdColumn];
            } 
            set {
                this[RecIdColumn] = value;
            } 
        }

       
        [DataMember]
        [Column(DocumentIdColumn)]
        public string DocumentId {
            get
            {
                return (string)this[DocumentIdColumn];
            }
            set
            {
                this[DocumentIdColumn] = value;
            }
        }

       
        [DataMember]
        [Column(LineIdColumn)]
        public string LineId {
            get
            {
                return (string)this[LineIdColumn];
            }
            set
            {
                this[LineIdColumn] = value;
            }
        }

        
        [DataMember]
        [Column(ProductIdColumn)]
        public long ProductId {
            get
            {
                return (long)this[ProductIdColumn];
            }
            set
            {
                this[ProductIdColumn] = value;
            }
        }

        
        [DataMember]
        [Column(BatchNoColumn)]
        public string BatchId {
            get
            {
                return (string)this[BatchNoColumn];
            }
            set
            {
                this[BatchNoColumn] = value;
            }
        }

    }
}
