using Microsoft.Dynamics.Commerce.Runtime.Messages;
using System;
using System.Collections.Generic;
using System.Runtime.Serialization;
using System.Text;
using Tsc.Sapg.CommerceRuntime.Model;

namespace Tsc.Sapg.CommerceRuntime.Messages.PlanetIntegrationDetails
{
    public class SavePlanetIntegrationDataRequest:Request
    {
        public SavePlanetIntegrationDataRequest(Model.PlanetIntegration planetIntegration)
        {
            this.PlanetIntegraton = planetIntegration;
        }

        [DataMember]
        public Model.PlanetIntegration PlanetIntegraton { get; set; }
       
    }
}
