import { createSlice, PayloadAction } from '@reduxjs/toolkit';
import {
    IBranchDueReport,
    IDailyCollectionPayload,
    IDailyCollectionReport,
} from './reports.interface';

const initialState = {
    dailyCollection: {
        data: null as IDailyCollectionReport | null,
        isLoading: false,
        isSuccess: false,
        isError: false,
        errorMessage: '',
    },
    branchDueReport: {
        data: null as IBranchDueReport | null,
        isLoading: false,
        isSuccess: false,
        isError: false,
        errorMessage: '',
    },
};

const reportsSlice = createSlice({
    name: 'reports',
    initialState,
    reducers: {
        getDailyCollection: (state, _action: PayloadAction<IDailyCollectionPayload>) => {
            state.dailyCollection.isLoading = true;
            state.dailyCollection.isSuccess = false;
            state.dailyCollection.isError = false;
            state.dailyCollection.errorMessage = '';
        },
        getDailyCollectionSuccess: (state, action: PayloadAction<IDailyCollectionReport>) => {
            state.dailyCollection.data = action.payload;
            state.dailyCollection.isLoading = false;
            state.dailyCollection.isSuccess = true;
            state.dailyCollection.isError = false;
            state.dailyCollection.errorMessage = '';
        },
        getDailyCollectionFailed: (state, action: PayloadAction<string | undefined>) => {
            state.dailyCollection.data = null;
            state.dailyCollection.isLoading = false;
            state.dailyCollection.isSuccess = false;
            state.dailyCollection.isError = true;
            state.dailyCollection.errorMessage = action.payload ?? 'Failed to fetch daily collection report';
        },
        resetGetDailyCollection: (state) => {
            state.dailyCollection.data = null;
            state.dailyCollection.isLoading = false;
            state.dailyCollection.isSuccess = false;
            state.dailyCollection.isError = false;
            state.dailyCollection.errorMessage = '';
        },

        getBranchDueReport: (state, _action: PayloadAction<number>) => {
            state.branchDueReport.isLoading = true;
            state.branchDueReport.isSuccess = false;
            state.branchDueReport.isError = false;
            state.branchDueReport.errorMessage = '';
        },
        getBranchDueReportSuccess: (state, action: PayloadAction<IBranchDueReport>) => {
            state.branchDueReport.data = action.payload;
            state.branchDueReport.isLoading = false;
            state.branchDueReport.isSuccess = true;
            state.branchDueReport.isError = false;
            state.branchDueReport.errorMessage = '';
        },
        getBranchDueReportFailed: (state, action: PayloadAction<string | undefined>) => {
            state.branchDueReport.data = null;
            state.branchDueReport.isLoading = false;
            state.branchDueReport.isSuccess = false;
            state.branchDueReport.isError = true;
            state.branchDueReport.errorMessage = action.payload ?? 'Failed to fetch branch due report';
        },
        resetGetBranchDueReport: (state) => {
            state.branchDueReport.data = null;
            state.branchDueReport.isLoading = false;
            state.branchDueReport.isSuccess = false;
            state.branchDueReport.isError = false;
            state.branchDueReport.errorMessage = '';
        },
    },
});

export const {
    getDailyCollection,
    getDailyCollectionSuccess,
    getDailyCollectionFailed,
    resetGetDailyCollection,
    getBranchDueReport,
    getBranchDueReportSuccess,
    getBranchDueReportFailed,
    resetGetBranchDueReport,
} = reportsSlice.actions;

export default reportsSlice.reducer;
