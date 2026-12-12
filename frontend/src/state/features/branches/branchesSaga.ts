import { PayloadAction } from '@reduxjs/toolkit';
import { put, takeLatest } from 'redux-saga/effects';
import { call } from 'typed-redux-saga';
import branchesService from '@/services/branches.service';
import { ExtendedErrorResponse } from '@/services/api/httpRequest';
import { showErrorSnackbar, showSuccessSnackbar } from '../snackbar/snackbarSlice';
import { ICreateBranchPayload } from './branches.interface';
import {
    createBranchFailed,
    createBranchSuccess,
    getBranches,
    getBranchesFailed,
    getBranchesSuccess,
} from './branchesSlice';

function* getBranchesSaga() {
    try {
        const response = yield* call([branchesService, branchesService.getBranches]);
        if (response?.status) {
            yield put(getBranchesSuccess(response.data));
        } else {
            const err = response as ExtendedErrorResponse;
            yield put(getBranchesFailed({ message: err?.message, isNetworkError: err?.isNetworkError }));
            if (!err?.isNetworkError) {
                yield put(showErrorSnackbar(err?.message || 'Failed to load branches'));
            }
        }
    } catch {
        yield put(getBranchesFailed({ message: 'Failed to load branches', isNetworkError: true }));
    }
}

function* createBranchSaga(action: PayloadAction<ICreateBranchPayload>) {
    try {
        const response = yield* call([branchesService, branchesService.createBranch], action.payload);
        if (response?.status) {
            yield put(createBranchSuccess(response.data));
            yield put(showSuccessSnackbar(`Branch "${response.data.name}" (${response.data.code}) created!`));
            yield put(getBranches());
        } else {
            const msg = response?.message || 'Failed to create branch';
            yield put(createBranchFailed(msg));
            yield put(showErrorSnackbar(msg));
        }
    } catch {
        yield put(createBranchFailed('Failed to create branch'));
        yield put(showErrorSnackbar('Failed to create branch'));
    }
}

export default function* branchesSaga() {
    yield takeLatest('branches/getBranches', getBranchesSaga);
    yield takeLatest('branches/createBranch', createBranchSaga);
}
