import { PayloadAction } from '@reduxjs/toolkit';
import { debounce } from 'redux-saga/effects';
import { call, put } from 'typed-redux-saga';
import { showErrorSnackbar } from '../snackbar/snackbarSlice';
import { ITransactionListPayload } from './transactions.interface';
import { getAllTransactionListFailed, getAllTransactionListSuccess } from './transactionsSlice';
import transactionsService from '@/services/transactions.service';

function* transactionsWatcher() {
    yield debounce(500, 'transactions/getAllTransactionList', getAllTransactionListSaga);
}

function* getAllTransactionListSaga(action: PayloadAction<ITransactionListPayload>) {
    try {
        const response = yield* call(transactionsService.getAllTransactions, action.payload);

        if (response?.status) {
            yield put(getAllTransactionListSuccess(response?.data));
        } else {
            yield put(getAllTransactionListFailed());
        }
    } catch (err) {
        console.log('Error: ', err);
        yield put(getAllTransactionListFailed());
        yield put(showErrorSnackbar('Failed to fetch transactions'));
    }
}

export default function* transactionsSaga() {
    yield transactionsWatcher();
}
