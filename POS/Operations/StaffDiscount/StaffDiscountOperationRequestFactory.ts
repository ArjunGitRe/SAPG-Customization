import StaffDiscountOperationRequest from "./StaffDiscountOperationRequest"
import StaffDiscountOperationResponse from "./StaffDiscountOperationResponse"
import { ExtensionOperationRequestFactoryFunctionType, IOperationContext } from "PosApi/Create/Operations"
import { ClientEntities } from "PosApi/Entities"

let getOperationRequest: ExtensionOperationRequestFactoryFunctionType<StaffDiscountOperationResponse> =

    function (context: IOperationContext, operationId: number, actionParameters: string[], correlationId: string):
        Promise<ClientEntities.ICancelableDataResult<StaffDiscountOperationRequest<StaffDiscountOperationResponse>>> {
        let operationRequest: StaffDiscountOperationRequest<StaffDiscountOperationResponse> = new StaffDiscountOperationRequest<StaffDiscountOperationResponse>(correlationId);
        return Promise.resolve(<ClientEntities.ICancelableDataResult<StaffDiscountOperationRequest<StaffDiscountOperationResponse>>>{
            canceled: false,
            data: operationRequest
        });
    };

export default getOperationRequest;
