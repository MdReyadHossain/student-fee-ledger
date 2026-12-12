import { createSlice, PayloadAction } from '@reduxjs/toolkit';
import { IStudentPayment } from '../students/students.interface';
import {
    ICollectPaymentPayload,
    IPaymentReversalResponse,
    IReversePaymentPayload,
} from './payments.interface';

const initialState = {
    collectPayment: {
        data: null as IStudentPayment | null,
        isLoading: false,
        isSuccess: false,
        isError: false,
        errorMessage: '',
    },
    reversePayment: {
        data: null as IPaymentReversalResponse | null,
        isLoading: false,
        isSuccess: false,
        isError: false,
        errorMessage: '',
    },
};

const paymentsSlice = createSlice({
    name: 'payments',
    initialState,
    reducers: {
        collectPayment: (state, _action: PayloadAction<ICollectPaymentPayload>) => {
            state.collectPayment.isLoading = true;
            state.collectPayment.isSuccess = false;
            state.collectPayment.isError = false;
            state.collectPayment.errorMessage = '';
        },
        collectPaymentSuccess: (state, action: PayloadAction<IStudentPayment>) => {
            state.collectPayment.data = action.payload;
            state.collectPayment.isLoading = false;
            state.collectPayment.isSuccess = true;
            state.collectPayment.isError = false;
            state.collectPayment.errorMessage = '';
        },
        collectPaymentFailed: (state, action: PayloadAction<string | undefined>) => {
            state.collectPayment.isLoading = false;
            state.collectPayment.isSuccess = false;
            state.collectPayment.isError = true;
            state.collectPayment.errorMessage = action.payload ?? 'Failed to collect payment';
        },
        resetCollectPayment: (state) => {
            state.collectPayment.data = null;
            state.collectPayment.isLoading = false;
            state.collectPayment.isSuccess = false;
            state.collectPayment.isError = false;
            state.collectPayment.errorMessage = '';
        },

        reversePayment: (state, _action: PayloadAction<IReversePaymentPayload>) => {
            state.reversePayment.isLoading = true;
            state.reversePayment.isSuccess = false;
            state.reversePayment.isError = false;
            state.reversePayment.errorMessage = '';
        },
        reversePaymentSuccess: (state, action: PayloadAction<IPaymentReversalResponse>) => {
            state.reversePayment.data = action.payload;
            state.reversePayment.isLoading = false;
            state.reversePayment.isSuccess = true;
            state.reversePayment.isError = false;
            state.reversePayment.errorMessage = '';
        },
        reversePaymentFailed: (state, action: PayloadAction<string | undefined>) => {
            state.reversePayment.isLoading = false;
            state.reversePayment.isSuccess = false;
            state.reversePayment.isError = true;
            state.reversePayment.errorMessage = action.payload ?? 'Failed to reverse payment';
        },
        resetReversePayment: (state) => {
            state.reversePayment.data = null;
            state.reversePayment.isLoading = false;
            state.reversePayment.isSuccess = false;
            state.reversePayment.isError = false;
            state.reversePayment.errorMessage = '';
        },
    },
});

export const {
    collectPayment,
    collectPaymentSuccess,
    collectPaymentFailed,
    resetCollectPayment,
    reversePayment,
    reversePaymentSuccess,
    reversePaymentFailed,
    resetReversePayment,
} = paymentsSlice.actions;

export default paymentsSlice.reducer;
