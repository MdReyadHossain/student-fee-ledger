import {
    ICollectPaymentPayload,
    IPaymentReversalResponse,
    IReversePaymentPayload,
} from '../state/features/payments/payments.interface';
import { IStudentPayment } from '../state/features/students/students.interface';
import httpRequest from './api/httpRequest';

class PaymentsService {
    collectPayment(payload: ICollectPaymentPayload) {
        return httpRequest.post<IStudentPayment>(
            `/students/${payload.studentId}/payments`,
            {
                branchId: payload.branchId,
                amount: payload.amount,
                receivedAt: payload.receivedAt,
            },
            {
                headers: {
                    'Idempotency-Key': payload.idempotencyKey,
                },
            }
        );
    }

    reversePayment(payload: IReversePaymentPayload) {
        return httpRequest.post<IPaymentReversalResponse>(
            `/payments/${payload.paymentId}/reversal`,
            {
                reason: payload.reason,
            },
            {
                headers: {
                    'Idempotency-Key': payload.idempotencyKey,
                },
            }
        );
    }
}

export default new PaymentsService();
