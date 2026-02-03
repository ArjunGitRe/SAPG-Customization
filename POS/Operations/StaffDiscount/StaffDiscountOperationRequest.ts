import { ExtensionOperationRequestBase } from "PosApi/Create/Operations"
import StaffDiscountOperationResponse from "./StaffDiscountOperationResponse"

export default class StaffDiscountOperationRequest<TResponse extends StaffDiscountOperationResponse> extends ExtensionOperationRequestBase<TResponse>
{
    constructor(correlationId: string)
    {
        super(4006, correlationId);
    }
}