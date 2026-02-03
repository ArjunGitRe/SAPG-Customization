import ValidateLoyaltyDiscountOtpOperationResponse from "./ValidateLoyaltyDiscountOtpOperationResponse";
import ValidateLoyaltyDiscountOtpOperationRequest from "./ValidateLoyaltyDiscountOtpOperationRequest";
import { ExtensionOperationRequestFactoryFunctionType, IOperationContext } from "PosApi/Create/Operations";
import { ClientEntities } from "PosApi/Entities";
let getOperationRequest: ExtensionOperationRequestFactoryFunctionType<ValidateLoyaltyDiscountOtpOperationResponse> =
    function (
        context: IOperationContext,
        operationId: number,
        actionParameters: string[],
        correlationId: string

    ): Promise<ClientEntities.ICancelableDataResult<ValidateLoyaltyDiscountOtpOperationRequest<ValidateLoyaltyDiscountOtpOperationResponse>>> {
        let operationRequest: ValidateLoyaltyDiscountOtpOperationRequest<ValidateLoyaltyDiscountOtpOperationResponse> =
            new ValidateLoyaltyDiscountOtpOperationRequest<ValidateLoyaltyDiscountOtpOperationResponse>(correlationId);
        return Promise.resolve(<ClientEntities.ICancelableDataResult<ValidateLoyaltyDiscountOtpOperationRequest<ValidateLoyaltyDiscountOtpOperationResponse>>>{
            canceled: false,
            data: operationRequest
        });
    };
export default getOperationRequest;