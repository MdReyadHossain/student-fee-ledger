import { createSlice, PayloadAction } from '@reduxjs/toolkit';
import { WithPagination } from '../../../interface/response.interface';
import {
    IEnrollStudentPayload,
    IStudentDetail,
    IStudentListPayload,
    IStudentSummary,
} from './students.interface';

const initialState = {
    studentList: {
        data: [] as IStudentSummary[],
        page: 1,
        perPage: 10,
        count: 0,
        pages: 0,
        searchKey: '',
        isLoading: false,
        isSuccess: false,
        isError: false,
        errorMessage: '',
    },
    enrollStudent: {
        data: null as IStudentDetail | null,
        isLoading: false,
        isSuccess: false,
        isError: false,
        errorMessage: '',
    },
    studentDetails: {
        data: null as IStudentDetail | null,
        isLoading: false,
        isSuccess: false,
        isError: false,
        errorMessage: '',
    },
};

const studentsSlice = createSlice({
    name: 'students',
    initialState,
    reducers: {
        getStudents: (state, action: PayloadAction<IStudentListPayload>) => {
            state.studentList.isLoading = true;
            state.studentList.isError = false;
            state.studentList.errorMessage = '';
            state.studentList.page = action.payload.page ?? 1;
            state.studentList.perPage = action.payload.perPage ?? 10;
            state.studentList.searchKey = action.payload.searchKey ?? '';
        },
        getStudentsSuccess: (state, action: PayloadAction<WithPagination<IStudentSummary>>) => {
            state.studentList.data = action.payload?.rows ?? [];
            state.studentList.page = action.payload?.page ?? 1;
            state.studentList.perPage = action.payload?.perPage ?? 10;
            state.studentList.count = action.payload?.count ?? 0;
            state.studentList.pages = action.payload?.pages ?? 0;
            state.studentList.isLoading = false;
            state.studentList.isSuccess = true;
            state.studentList.isError = false;
            state.studentList.errorMessage = '';
        },
        getStudentsFailed: (state, action: PayloadAction<string | undefined>) => {
            state.studentList.data = [];
            state.studentList.isLoading = false;
            state.studentList.isSuccess = false;
            state.studentList.isError = true;
            state.studentList.errorMessage = action.payload ?? 'Failed to fetch students';
        },
        resetGetStudents: (state) => {
            state.studentList.data = [];
            state.studentList.count = 0;
            state.studentList.pages = 0;
            state.studentList.isLoading = false;
            state.studentList.isSuccess = false;
            state.studentList.isError = false;
            state.studentList.errorMessage = '';
        },

        enrollStudent: (state, _action: PayloadAction<IEnrollStudentPayload>) => {
            state.enrollStudent.isLoading = true;
            state.enrollStudent.isSuccess = false;
            state.enrollStudent.isError = false;
            state.enrollStudent.errorMessage = '';
        },
        enrollStudentSuccess: (state, action: PayloadAction<IStudentDetail>) => {
            state.enrollStudent.data = action.payload;
            state.enrollStudent.isLoading = false;
            state.enrollStudent.isSuccess = true;
            state.enrollStudent.isError = false;
            state.enrollStudent.errorMessage = '';
        },
        enrollStudentFailed: (state, action: PayloadAction<string | undefined>) => {
            state.enrollStudent.isLoading = false;
            state.enrollStudent.isSuccess = false;
            state.enrollStudent.isError = true;
            state.enrollStudent.errorMessage = action.payload ?? 'Failed to enroll student';
        },
        resetEnrollStudent: (state) => {
            state.enrollStudent.data = null;
            state.enrollStudent.isLoading = false;
            state.enrollStudent.isSuccess = false;
            state.enrollStudent.isError = false;
            state.enrollStudent.errorMessage = '';
        },

        getStudentDetails: (state, _action: PayloadAction<number>) => {
            state.studentDetails.isLoading = true;
            state.studentDetails.isError = false;
            state.studentDetails.errorMessage = '';
        },
        getStudentDetailsSuccess: (state, action: PayloadAction<IStudentDetail>) => {
            state.studentDetails.data = action.payload;
            state.studentDetails.isLoading = false;
            state.studentDetails.isSuccess = true;
            state.studentDetails.isError = false;
            state.studentDetails.errorMessage = '';
        },
        getStudentDetailsFailed: (state, action: PayloadAction<string | undefined>) => {
            state.studentDetails.data = null;
            state.studentDetails.isLoading = false;
            state.studentDetails.isSuccess = false;
            state.studentDetails.isError = true;
            state.studentDetails.errorMessage = action.payload ?? 'Failed to fetch student details';
        },
        resetGetStudentDetails: (state) => {
            state.studentDetails.data = null;
            state.studentDetails.isLoading = false;
            state.studentDetails.isSuccess = false;
            state.studentDetails.isError = false;
            state.studentDetails.errorMessage = '';
        },
    },
});

export const {
    getStudents,
    getStudentsSuccess,
    getStudentsFailed,
    resetGetStudents,
    enrollStudent,
    enrollStudentSuccess,
    enrollStudentFailed,
    resetEnrollStudent,
    getStudentDetails,
    getStudentDetailsSuccess,
    getStudentDetailsFailed,
    resetGetStudentDetails,
} = studentsSlice.actions;

export default studentsSlice.reducer;
