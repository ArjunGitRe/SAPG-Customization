using Microsoft.Dynamics.Commerce.Runtime.DataModel;
using System.Runtime.Serialization;
using SystemAnnotations = System.ComponentModel.DataAnnotations;

namespace TSC.CashHandOver.CRT.DataModel
{
    public class Cashier : CommerceEntity
    {

        public Cashier()
           : base("Cashier")
        {
        }

        [SystemAnnotations.Key]
        [DataMember]
        public string Id { get; set; }


        [DataMember]
        public string Name { get; set; }

    }







}
