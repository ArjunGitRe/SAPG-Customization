using Microsoft.Dynamics.Commerce.Runtime;
using Microsoft.Dynamics.Commerce.Runtime.DataModel;
using Microsoft.Dynamics.Commerce.Runtime.Messages;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace Tsc.Sapg.CommerceRuntime
{
    public class DefinePosExtensionPackageTrigger : IRequestTriggerAsync
    {
        public IEnumerable<Type> SupportedRequestTypes
        {
            get
            {
                return new[] { typeof(GetExtensionPackageDefinitionsRequest) };
            }
        }

        /// Post trigger to retrieve extension package.
        public Task OnExecuted(Request request, Response response)
        {
            ThrowIf.Null(request, "request");
            ThrowIf.Null(response, "response");

            var getExtensionsResponse = (GetExtensionPackageDefinitionsResponse)response;
            var extensionPackageDefinition = new ExtensionPackageDefinition();

            // Should match the PackageName used when packaging the customization package (i.e. in CustomizationPackage.props).
            extensionPackageDefinition.Name = "TSC.SAPG.Commerce";
            extensionPackageDefinition.Publisher = "TSC";
            extensionPackageDefinition.IsEnabled = true;

            getExtensionsResponse.ExtensionPackageDefinitions.Add(extensionPackageDefinition);

            return Task.CompletedTask;
        }

        /// Pre trigger code.
        public Task OnExecuting(Request request)
        {
            return Task.CompletedTask;
        }
    }
}
