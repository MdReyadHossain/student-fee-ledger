import { PayloadAction } from '@reduxjs/toolkit';
import { put, takeLatest } from 'redux-saga/effects';
import { call } from 'typed-redux-saga';
import paymentsService from '@/services/payments.service';
import { showErrorSnackbar, showSuccessSnackbar } from '../snackbar/snackbarSlice';
import { getStudentDetails } from '../students/studentsSlice';
import { ICollectPaymentPayload, IReversePaymentPayload } from './payments.interface';
import {
    collectPaymentFailed,
    collectPaymentSuccess,
    reversePaymentFailed,
    reversePaymentSuccess,
} from './paymentsSlice';

function* collectPaymentSaga(action: PayloadAction<ICollectPaymentPayload>) {
    try {
        const response = yield* call([paymentsService, paymentsService.collectPayment], action.payload);
        if (response?.status) {
            yield put(collectPaymentSuccess(response.data));
            yield put(showSuccessSnackbar(`Payment collected! Receipt #: ${response.data.receiptNumber}`));
            yield put(getStudentDetails(action.payload.studentId));
        } else {
            const msg = response?.message || 'Failed to collect payment';
            yield put(collectPaymentFailed(msg));
            yield put(showErrorSnackbar(msg));
        }
    } catch {
        yield put(collectPaymentFailed('Failed to collect payment'));
        yield put(showErrorSnackbar('Failed to collect payment'));
    }
}

function* reversePaymentSaga(action: PayloadAction<IReversePaymentPayload>) {
    try {
        const response = yield* call([paymentsService, paymentsService.reversePayment], action.payload);
        if (response?.status) {
            yield put(reversePaymentSuccess(response.data));
            yield put(showSuccessSnackbar(`Receipt #${response.data.receiptNumber} reversed.`));
            yield put(getStudentDetails(action.payload.studentId));
        } else {
            const msg = response?.message || 'Failed to reverse payment';
            yield put(reversePaymentFailed(msg));
            yield put(showErrorSnackbar(msg));
        }
    } catch {
        yield put(reversePaymentFailed('Failed to reverse payment'));
        yield put(showErrorSnackbar('Failed to reverse payment'));
    }
}

export default function* paymentsSaga() {
    yield takeLatest('payments/collectPayment', collectPaymentSaga);
    yield takeLatest('payments/reversePayment', reversePaymentSaga);
}
