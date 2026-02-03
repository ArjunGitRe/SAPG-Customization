import PlanetIntegrationOperationResponse from "./PlanetIntegrationOperationResponse";
import PlanetIntegrationOperationRequest from "./PlanetIntegrationOperationRequest";
import { ExtensionOperationRequestFactoryFunctionType, IOperationContext } from "PosApi/Create/Operations";
import { ClientEntities } from "PosApi/Entities";
let getOperationRequest: ExtensionOperationRequestFactoryFunctionType<PlanetIntegrationOperationResponse> =

    function (
        context: IOperationContext,
        operationId: number,
        actionParameters: string[],
        correlationId: string

    ): Promise<ClientEntities.ICancelableDataResult<PlanetIntegrationOperationRequest<PlanetIntegrationOperationResponse>>> {
        let operationRequest: PlanetIntegrationOperationRequest<PlanetIntegrationOperationResponse> = new PlanetIntegrationOperationRequest<PlanetIntegrationOperationResponse>(correlationId);
        return Promise.resolve(<ClientEntities.ICancelableDataResult<PlanetIntegrationOperationRequest<PlanetIntegrationOperationResponse>>>{
            canceled: false,
            data: operationRequest
        });
    };
export default getOperationRequest;