import { ExtensionOperationRequestBase } from "PosApi/Create/Operations";
import AddDefaultCustomerOperationResponse from "../DefaultCustomer/AddDefaultCustomerOperationResponse";

export default class AddDefaultCustomerOperationRequest<TResponse extends AddDefaultCustomerOperationResponse> extends ExtensionOperationRequestBase<TResponse> {
    constructor(correlationId: string) {
        super(4001, correlationId);
    }
}