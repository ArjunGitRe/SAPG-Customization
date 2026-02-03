import { ExtensionOperationRequestType, ExtensionOperationRequestHandlerBase } from "PosApi/Create/Operations";
import PlanetIntegrationDetailsOperationResponse from "./PlanetIntegrationDetailsOperationResponse";
import PlanetIntegrationDetailsOperationRequest from "./PlanetIntegrationDetailsOperationRequest";
import { ClientEntities } from "PosApi/Entities";

export default class PlanetIntegrationDetailsOperationRequestHandler<TResponse extends PlanetIntegrationDetailsOperationResponse> extends ExtensionOperationRequestHandlerBase<TResponse> {

    public supportedRequestType(): ExtensionOperationRequestType<TResponse> {
        return PlanetIntegrationDetailsOperationRequest;
    }


    public async executeAsync(printRequest: PlanetIntegrationDetailsOperationRequest<TResponse>): Promise<ClientEntities.ICancelableDataResult<TResponse>> {

        this.context.navigator.navigate("PlanetCustomersDetailsView");

        return Promise.resolve({ canceled: false, data: <TResponse>new PlanetIntegrationDetailsOperationResponse });
    }

}