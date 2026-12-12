import { PayloadAction } from '@reduxjs/toolkit';
import { put, takeLatest } from 'redux-saga/effects';
import { call } from 'typed-redux-saga';
import programsService from '@/services/programs.service';
import { showErrorSnackbar, showSuccessSnackbar } from '../snackbar/snackbarSlice';
import { ICreateProgramPayload, IUpdateCourseFeePayload } from './programs.interface';
import {
    createProgramFailed,
    createProgramSuccess,
    getPrograms,
    getProgramsFailed,
    getProgramsSuccess,
    updateCourseFeeFailed,
    updateCourseFeeSuccess,
} from './programsSlice';

function* getProgramsSaga() {
    try {
        const response = yield* call([programsService, programsService.getPrograms]);
        if (response?.status) {
            yield put(getProgramsSuccess(response.data));
        } else {
            yield put(getProgramsFailed(response?.message));
        }
    } catch {
        yield put(getProgramsFailed('Failed to fetch programs'));
    }
}

function* createProgramSaga(action: PayloadAction<ICreateProgramPayload>) {
    try {
        const response = yield* call([programsService, programsService.createProgram], action.payload);
        if (response?.status) {
            yield put(createProgramSuccess(response.data));
            yield put(showSuccessSnackbar(`Program "${response.data.name}" created!`));
            yield put(getPrograms());
        } else {
            const msg = response?.message || 'Failed to create program';
            yield put(createProgramFailed(msg));
            yield put(showErrorSnackbar(msg));
        }
    } catch {
        yield put(createProgramFailed('Failed to create program'));
        yield put(showErrorSnackbar('Failed to create program'));
    }
}

function* updateCourseFeeSaga(action: PayloadAction<IUpdateCourseFeePayload>) {
    try {
        const response = yield* call([programsService, programsService.updateCourseFee], action.payload);
        if (response?.status) {
            yield put(updateCourseFeeSuccess(response.data));
            yield put(showSuccessSnackbar(`Course fee updated to ${response.data.fee} BDT!`));
            yield put(getPrograms());
        } else {
            const msg = response?.message || 'Failed to update course fee';
            yield put(updateCourseFeeFailed(msg));
            yield put(showErrorSnackbar(msg));
        }
    } catch {
        yield put(updateCourseFeeFailed('Failed to update course fee'));
        yield put(showErrorSnackbar('Failed to update course fee'));
    }
}

export default function* programsSaga() {
    yield takeLatest('programs/getPrograms', getProgramsSaga);
    yield takeLatest('programs/createProgram', createProgramSaga);
    yield takeLatest('programs/updateCourseFee', updateCourseFeeSaga);
}
