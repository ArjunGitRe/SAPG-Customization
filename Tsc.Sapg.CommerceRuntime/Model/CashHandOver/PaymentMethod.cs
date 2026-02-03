namespace TSC.CashHandOver.CRT.DataModel
{
    using System.Runtime.Serialization;
    using Microsoft.Dynamics.Commerce.Runtime.ComponentModel.DataAnnotations;
    using Microsoft.Dynamics.Commerce.Runtime.DataModel;
    using SystemAnnotations = System.ComponentModel.DataAnnotations;


    public class PaymentMethod : CommerceEntity
    {
        private const string PaymentCodeColumn = "PAYMENTCODE";
        private const string PaymentNameColumn = "PAYMENTNAME";
        //private const string IdColumn = "EXAMPLEID";


        public PaymentMethod()
            : base("PaymentMethod")
        {
        }
        public PaymentMethod(int code, string name) : base("PaymentMethod")

        {
            PaymentCode = code;
            PaymentName = name;
        }
        [SystemAnnotations.Key]
        [DataMember]
        [Column(PaymentCodeColumn)]
        public int PaymentCode
        {
            get { return (int)this[PaymentCodeColumn]; }
            set { this[PaymentCodeColumn] = value; }
        }


        [DataMember]
        [Column(PaymentNameColumn)]
        public string PaymentName
        {
            get { return (string)this[PaymentNameColumn]; }
            set { this[PaymentNameColumn] = value; }
        }

        //[SystemAnnotations.Key]
        //[DataMember]
        //[Column(IdColumn)]
        //public long UnusualEntityId
        //{
        //    get { return (long)this[IdColumn]; }
        //    set { this[IdColumn] = value; }
        //}
    }
}