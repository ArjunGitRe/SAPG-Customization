import CashHandOverOperationResponse from "./CashHandOverOperationResponse";
import CashHandOverOperationRequest from "./CashHandOverOperationRequest";
import { ExtensionOperationRequestFactoryFunctionType, IOperationContext } from "PosApi/Create/Operations";
import { ClientEntities } from "PosApi/Entities";
let getOperationRequest: ExtensionOperationRequestFactoryFunctionType<CashHandOverOperationResponse> =
   
    function (
        context: IOperationContext,
        operationId: number,
        actionParameters: string[],
        correlationId: string
    ): Promise<ClientEntities.ICancelableDataResult<CashHandOverOperationRequest<CashHandOverOperationResponse>>> {
        let operationRequest: CashHandOverOperationRequest<CashHandOverOperationResponse> =
            new CashHandOverOperationRequest<CashHandOverOperationResponse>(correlationId);
        return Promise.resolve(<ClientEntities.ICancelableDataResult<CashHandOverOperationRequest<CashHandOverOperationResponse>>>{
            canceled: false,
            data: operationRequest
        });
    };
export default getOperationRequest;