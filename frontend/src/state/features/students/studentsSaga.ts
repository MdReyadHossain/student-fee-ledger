import { PayloadAction } from '@reduxjs/toolkit';
import { debounce, put, takeLatest } from 'redux-saga/effects';
import { call } from 'typed-redux-saga';
import studentsService from '@/services/students.service';
import { showErrorSnackbar, showSuccessSnackbar } from '../snackbar/snackbarSlice';
import { IEnrollStudentPayload, IStudentListPayload } from './students.interface';
import {
    enrollStudentFailed,
    enrollStudentSuccess,
    getStudentDetailsFailed,
    getStudentDetailsSuccess,
    getStudentsFailed,
    getStudentsSuccess,
} from './studentsSlice';

function* getStudentsSaga(action: PayloadAction<IStudentListPayload>) {
    try {
        const response = yield* call([studentsService, studentsService.getStudents], action.payload);
        if (response?.status) {
            yield put(getStudentsSuccess(response.data));
        } else {
            yield put(getStudentsFailed(response?.message));
        }
    } catch {
        yield put(getStudentsFailed('Failed to fetch students'));
    }
}

function* enrollStudentSaga(action: PayloadAction<IEnrollStudentPayload>) {
    try {
        const response = yield* call([studentsService, studentsService.enrollStudent], action.payload);
        if (response?.status) {
            yield put(enrollStudentSuccess(response.data));
            yield put(showSuccessSnackbar(`Student "${response.data.name}" enrolled successfully!`));
        } else {
            const msg = response?.message || 'Failed to enroll student';
            yield put(enrollStudentFailed(msg));
            yield put(showErrorSnackbar(msg));
        }
    } catch {
        yield put(enrollStudentFailed('Failed to enroll student'));
        yield put(showErrorSnackbar('Failed to enroll student'));
    }
}

function* getStudentDetailsSaga(action: PayloadAction<number>) {
    try {
        const response = yield* call([studentsService, studentsService.getStudentDetails], action.payload);
        if (response?.status) {
            yield put(getStudentDetailsSuccess(response.data));
        } else {
            const msg = response?.message || 'Failed to load student details';
            yield put(getStudentDetailsFailed(msg));
            yield put(showErrorSnackbar(msg));
        }
    } catch {
        yield put(getStudentDetailsFailed('Failed to load student details'));
    }
}

export default function* studentsSaga() {
    yield debounce(300, 'students/getStudents', getStudentsSaga);
    yield takeLatest('students/enrollStudent', enrollStudentSaga);
    yield takeLatest('students/getStudentDetails', getStudentDetailsSaga);
}
