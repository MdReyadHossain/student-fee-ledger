export interface ICollectPaymentPayload {
    studentId: number;
    branchId: number;
    amount: number;
    receivedAt?: string;
    idempotencyKey: string;
}

export interface IReversePaymentPayload {
    paymentId: number;
    studentId: number;
    reason: string;
    idempotencyKey: string;
}

export interface IPaymentReversalResponse {
    id: number;
    paymentId: number;
    receiptNumber: string;
    studentId: number;
    branchId: number;
    branchName: string;
    amount: number;
    reason: string;
    reversedAt: string;
}
