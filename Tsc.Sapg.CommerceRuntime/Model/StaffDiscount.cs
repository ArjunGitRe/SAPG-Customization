
using Microsoft.Dynamics.Commerce.Runtime.DataModel;
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Runtime.Serialization;

namespace Tsc.Sapg.CommerceRuntime.Model
{
    [DataContract]
    public class StaffDiscount : CommerceEntity
    {
        public StaffDiscount() : base("StaffDiscount")
        {
        }

        [DataMember]
        [Column("Status")]
        public string Status { get; set; }

        [DataMember]
        [Column("DiscountCode")]
        public string DiscountCode { get; set; }

        [DataMember]
        [Column("DiscountCustomer")]
        public string DiscountCustomer { get; set; }

        [DataMember]
        [Column("DiscountBalance")]
        public decimal DiscountBalance { get; set; }

        [DataMember]
        [Column("EmployeeName")]
        public string EmployeeName { get; set; }

        [DataMember]
        [Column("EmployeeId")]
        public string EmployeeId { get; set; }

        [DataMember]
        [Column("BusinessUnit")]
        public string BusinessUnit { get; set; }

        [DataMember]
        [Column("LastPurchaseDate")]
        public DateTime LastPurchaseDate { get; set; }

        [DataMember]
        [Column("LastPurchaseAmount")]
        public decimal LastPurchaseAmount { get; set; }

        [DataMember]
        [Column("Message")]
        public string Message { get; set; }


        [DataMember]
        [Column("AffiliationName")]
        public string AffiliationName { get; set; }

        [Key]
        [DataMember]
        [Column("Id")]
        public long Id { get; set; }

    }
}
