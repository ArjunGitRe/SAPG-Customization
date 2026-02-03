import ThresholdVoucherOperationRequest from "./ThresholdVoucherOperationRequest"
import ThresholdVoucherOperationResponse from "./ThresholdVoucherOperationResponse"
import { ExtensionOperationRequestFactoryFunctionType, IOperationContext } from "PosApi/Create/Operations"
import { ClientEntities } from "PosApi/Entities"

let getOperationRequest: ExtensionOperationRequestFactoryFunctionType<ThresholdVoucherOperationResponse> =

    function (context: IOperationContext, operationId: number, actionParameters: string[], correlationId: string):
        Promise<ClientEntities.ICancelableDataResult<ThresholdVoucherOperationRequest<ThresholdVoucherOperationResponse>>> {
        let operationRequest: ThresholdVoucherOperationRequest<ThresholdVoucherOperationResponse> = new ThresholdVoucherOperationRequest<ThresholdVoucherOperationResponse>(correlationId);
        return Promise.resolve(<ClientEntities.ICancelableDataResult<ThresholdVoucherOperationRequest<ThresholdVoucherOperationResponse>>>{
            canceled: false,
            data: operationRequest
        });
    };

export default getOperationRequest;
