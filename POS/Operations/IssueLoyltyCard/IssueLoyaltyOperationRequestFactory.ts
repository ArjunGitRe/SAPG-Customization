import IssueLoyaltyOperationResponse from "./IssueLoyaltyOperationResponse";
import IssueLoyaltyOperationRequest from "./IssueLoyaltyOperationRequest";
import { ExtensionOperationRequestFactoryFunctionType, IOperationContext } from "PosApi/Create/Operations";
import { ClientEntities } from "PosApi/Entities";
let getOperationRequest: ExtensionOperationRequestFactoryFunctionType<IssueLoyaltyOperationResponse> =
    function (
        context: IOperationContext,
        operationId: number,
        actionParameters: string[],
        correlationId: string

    ): Promise<ClientEntities.ICancelableDataResult<IssueLoyaltyOperationRequest<IssueLoyaltyOperationResponse>>> {
        let operationRequest: IssueLoyaltyOperationRequest<IssueLoyaltyOperationResponse> =
            new IssueLoyaltyOperationRequest<IssueLoyaltyOperationResponse>(correlationId);
        return Promise.resolve(<ClientEntities.ICancelableDataResult<IssueLoyaltyOperationRequest<IssueLoyaltyOperationResponse>>>{
            canceled: false,
            data: operationRequest
        });
    };
export default getOperationRequest;