import { createSlice, PayloadAction } from '@reduxjs/toolkit';
import { ICourse, ICreateProgramPayload, IProgram, IUpdateCourseFeePayload } from './programs.interface';

const initialState = {
    programList: {
        data: [] as IProgram[],
        isLoading: false,
        isSuccess: false,
        isError: false,
        errorMessage: '',
    },
    createProgram: {
        data: null as IProgram | null,
        isLoading: false,
        isSuccess: false,
        isError: false,
        errorMessage: '',
    },
    updateCourseFee: {
        data: null as ICourse | null,
        isLoading: false,
        isSuccess: false,
        isError: false,
        errorMessage: '',
    },
};

const programsSlice = createSlice({
    name: 'programs',
    initialState,
    reducers: {
        getPrograms: (state) => {
            state.programList.isLoading = true;
            state.programList.isError = false;
            state.programList.errorMessage = '';
        },
        getProgramsSuccess: (state, action: PayloadAction<IProgram[]>) => {
            state.programList.data = action.payload ?? [];
            state.programList.isLoading = false;
            state.programList.isSuccess = true;
            state.programList.isError = false;
            state.programList.errorMessage = '';
        },
        getProgramsFailed: (state, action: PayloadAction<string | undefined>) => {
            state.programList.isLoading = false;
            state.programList.isSuccess = false;
            state.programList.isError = true;
            state.programList.errorMessage = action.payload ?? 'Failed to fetch programs';
        },
        resetGetPrograms: (state) => {
            state.programList.data = [];
            state.programList.isLoading = false;
            state.programList.isSuccess = false;
            state.programList.isError = false;
            state.programList.errorMessage = '';
        },

        createProgram: (state, _action: PayloadAction<ICreateProgramPayload>) => {
            state.createProgram.isLoading = true;
            state.createProgram.isSuccess = false;
            state.createProgram.isError = false;
            state.createProgram.errorMessage = '';
        },
        createProgramSuccess: (state, action: PayloadAction<IProgram>) => {
            state.createProgram.data = action.payload;
            state.createProgram.isLoading = false;
            state.createProgram.isSuccess = true;
            state.createProgram.isError = false;
            state.createProgram.errorMessage = '';
        },
        createProgramFailed: (state, action: PayloadAction<string | undefined>) => {
            state.createProgram.isLoading = false;
            state.createProgram.isSuccess = false;
            state.createProgram.isError = true;
            state.createProgram.errorMessage = action.payload ?? 'Failed to create program';
        },
        resetCreateProgram: (state) => {
            state.createProgram.data = null;
            state.createProgram.isLoading = false;
            state.createProgram.isSuccess = false;
            state.createProgram.isError = false;
            state.createProgram.errorMessage = '';
        },

        updateCourseFee: (state, _action: PayloadAction<IUpdateCourseFeePayload>) => {
            state.updateCourseFee.isLoading = true;
            state.updateCourseFee.isSuccess = false;
            state.updateCourseFee.isError = false;
            state.updateCourseFee.errorMessage = '';
        },
        updateCourseFeeSuccess: (state, action: PayloadAction<ICourse>) => {
            state.updateCourseFee.data = action.payload;
            state.updateCourseFee.isLoading = false;
            state.updateCourseFee.isSuccess = true;
            state.updateCourseFee.isError = false;
            state.updateCourseFee.errorMessage = '';
        },
        updateCourseFeeFailed: (state, action: PayloadAction<string | undefined>) => {
            state.updateCourseFee.isLoading = false;
            state.updateCourseFee.isSuccess = false;
            state.updateCourseFee.isError = true;
            state.updateCourseFee.errorMessage = action.payload ?? 'Failed to update course fee';
        },
        resetUpdateCourseFee: (state) => {
            state.updateCourseFee.data = null;
            state.updateCourseFee.isLoading = false;
            state.updateCourseFee.isSuccess = false;
            state.updateCourseFee.isError = false;
            state.updateCourseFee.errorMessage = '';
        },
    },
});

export const {
    getPrograms,
    getProgramsSuccess,
    getProgramsFailed,
    resetGetPrograms,
    createProgram,
    createProgramSuccess,
    createProgramFailed,
    resetCreateProgram,
    updateCourseFee,
    updateCourseFeeSuccess,
    updateCourseFeeFailed,
    resetUpdateCourseFee,
} = programsSlice.actions;

export default programsSlice.reducer;
