import PlanetIntegrationDetailsOperationResponse from "./PlanetIntegrationDetailsOperationResponse";
import PlanetIntegrationDetailsOperationRequest from "./PlanetIntegrationDetailsOperationRequest";
import { ExtensionOperationRequestFactoryFunctionType, IOperationContext } from "PosApi/Create/Operations";
import { ClientEntities } from "PosApi/Entities";
let getOperationRequest: ExtensionOperationRequestFactoryFunctionType<PlanetIntegrationDetailsOperationResponse> =

    function (
        context: IOperationContext,
        operationId: number,
        actionParameters: string[],
        correlationId: string

    ): Promise<ClientEntities.ICancelableDataResult<PlanetIntegrationDetailsOperationRequest<PlanetIntegrationDetailsOperationResponse>>> {
        let operationRequest: PlanetIntegrationDetailsOperationRequest<PlanetIntegrationDetailsOperationResponse> = new PlanetIntegrationDetailsOperationRequest<PlanetIntegrationDetailsOperationResponse>(correlationId);
        return Promise.resolve(<ClientEntities.ICancelableDataResult<PlanetIntegrationDetailsOperationRequest<PlanetIntegrationDetailsOperationResponse>>>{
            canceled: false,
            data: operationRequest
        });
    };
export default getOperationRequest;