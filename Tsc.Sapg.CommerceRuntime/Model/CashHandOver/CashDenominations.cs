namespace TSC.CashHandOver.CRT.DataModel
{
    using System.Runtime.Serialization;
    using Microsoft.Dynamics.Commerce.Runtime.ComponentModel.DataAnnotations;
    using Microsoft.Dynamics.Commerce.Runtime.DataModel;
    using SystemAnnotations = System.ComponentModel.DataAnnotations;
    public class CashDenominations : CommerceEntity
    {
        private const string DenominationValueColumn = "DENOMINATIONVALUE";
        private const string DenominationNameColumn = "DENOMINATIONNAME";

        //private const string IdColumn = "EXAMPLEID";


        public CashDenominations()
            : base("CashDenomination")
        {
        }
        public CashDenominations(double code, string name) : base("CashDenomination")

        {
            DenominationValue = code;
            DenominationName = name;

        }
        [SystemAnnotations.Key]
        [DataMember]
        [Column(DenominationValueColumn)]
        public double DenominationValue
        {
            get { return (double)this[DenominationValueColumn]; }
            set { this[DenominationValueColumn] = value; }
        }


        [DataMember]
        [Column(DenominationNameColumn)]
        public string DenominationName
        {
            get { return (string)this[DenominationNameColumn]; }
            set { this[DenominationNameColumn] = value; }
        }
    }

}
