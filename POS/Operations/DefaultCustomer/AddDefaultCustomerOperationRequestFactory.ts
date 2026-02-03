import AddDefaultCustomerOperationResponse from "../DefaultCustomer/AddDefaultCustomerOperationResponse";
import AddDefaultCustomerOperationRequest from "../DefaultCustomer/AddDefaultCustomerOperationRequest";
import { ExtensionOperationRequestFactoryFunctionType, IOperationContext } from "PosApi/Create/Operations";
import { ClientEntities } from "PosApi/Entities";
let getOperationRequest: ExtensionOperationRequestFactoryFunctionType<AddDefaultCustomerOperationResponse> =
   
    function (
        context: IOperationContext,
        operationId: number,
        actionParameters: string[],
        correlationId: string

    ): Promise<ClientEntities.ICancelableDataResult<AddDefaultCustomerOperationRequest<AddDefaultCustomerOperationResponse>>> {
        let operationRequest: AddDefaultCustomerOperationRequest<AddDefaultCustomerOperationResponse> = new AddDefaultCustomerOperationRequest<AddDefaultCustomerOperationResponse>(correlationId);
        return Promise.resolve(<ClientEntities.ICancelableDataResult<AddDefaultCustomerOperationRequest<AddDefaultCustomerOperationResponse>>>{
            canceled: false,
            data: operationRequest
        });
    };
export default getOperationRequest;