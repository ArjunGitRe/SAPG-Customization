import SalesReportOperationResponse from "./SalesReportOperationResponse";
import SalesReportOperationRequest from "./SalesReportOperationRequest";
import { ExtensionOperationRequestFactoryFunctionType, IOperationContext } from "PosApi/Create/Operations";
import { ClientEntities } from "PosApi/Entities";
let getOperationRequest: ExtensionOperationRequestFactoryFunctionType<SalesReportOperationResponse> =

    function (
        context: IOperationContext,
        operationId: number,
        actionParameters: string[],
        correlationId: string

    ): Promise<ClientEntities.ICancelableDataResult<SalesReportOperationRequest<SalesReportOperationResponse>>> {
        let operationRequest: SalesReportOperationRequest<SalesReportOperationResponse> = new SalesReportOperationRequest<SalesReportOperationResponse>(correlationId);
        return Promise.resolve(<ClientEntities.ICancelableDataResult<SalesReportOperationRequest<SalesReportOperationResponse>>>{
            canceled: false,
            data: operationRequest
        });
    };
export default getOperationRequest;