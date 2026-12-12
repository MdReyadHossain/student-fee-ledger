import { PayloadAction } from '@reduxjs/toolkit';
import { put, takeLatest } from 'redux-saga/effects';
import { call } from 'typed-redux-saga';
import reportsService from '@/services/reports.service';
import { showErrorSnackbar } from '../snackbar/snackbarSlice';
import { IDailyCollectionPayload } from './reports.interface';
import {
    getBranchDueReportFailed,
    getBranchDueReportSuccess,
    getDailyCollectionFailed,
    getDailyCollectionSuccess,
} from './reportsSlice';

function* getDailyCollectionSaga(action: PayloadAction<IDailyCollectionPayload>) {
    try {
        const response = yield* call([reportsService, reportsService.getDailyCollection], action.payload);
        if (response?.status) {
            yield put(getDailyCollectionSuccess(response.data));
        } else {
            const msg = response?.message || 'Failed to load daily collection';
            yield put(getDailyCollectionFailed(msg));
            yield put(showErrorSnackbar(msg));
        }
    } catch {
        yield put(getDailyCollectionFailed('Failed to load daily collection'));
    }
}

function* getBranchDueReportSaga(action: PayloadAction<number>) {
    try {
        const response = yield* call([reportsService, reportsService.getBranchDueReport], action.payload);
        if (response?.status) {
            yield put(getBranchDueReportSuccess(response.data));
        } else {
            const msg = response?.message || 'Failed to load branch due report';
            yield put(getBranchDueReportFailed(msg));
            yield put(showErrorSnackbar(msg));
        }
    } catch {
        yield put(getBranchDueReportFailed('Failed to load branch due report'));
    }
}

export default function* reportsSaga() {
    yield takeLatest('reports/getDailyCollection', getDailyCollectionSaga);
    yield takeLatest('reports/getBranchDueReport', getBranchDueReportSaga);
}
