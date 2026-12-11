import { createSlice, PayloadAction } from '@reduxjs/toolkit';
import { WithPagination } from '../../../interface/response.interface';
import { ITransaction, ITransactionListPayload } from './transactions.interface';

const initialState = {
    transactionList: {
        data: [] as ITransaction[],
        page: 1,
        perPage: 10,
        count: 0,
        searchText: '',
        startDate: '',
        endDate: '',
        isSuccess: false,
        isLoading: false,
        isError: false,
    },
};

const transactionsSlice = createSlice({
    name: 'transactions',
    initialState: initialState,
    reducers: {
        getAllTransactionList: (state, action: PayloadAction<ITransactionListPayload>) => {
            state.transactionList.isLoading = true;
            state.transactionList.searchText = action.payload.searchText ?? '';
            state.transactionList.startDate = action.payload.startDate ?? '';
            state.transactionList.endDate = action.payload.endDate ?? '';
        },
        getAllTransactionListSuccess: (state, action: PayloadAction<WithPagination<ITransaction>>) => {
            state.transactionList.data = action.payload?.rows;
            state.transactionList.page = action.payload?.page;
            state.transactionList.perPage = action.payload?.perPage;
            state.transactionList.count = action.payload?.count;
            state.transactionList.isLoading = false;
            state.transactionList.isError = false;
            state.transactionList.isSuccess = true;
        },
        getAllTransactionListFailed: (state) => {
            state.transactionList.data = [];
            state.transactionList.isLoading = false;
            state.transactionList.isError = true;
            state.transactionList.isSuccess = false;
        },
        resetGetAllTransactionList: (state) => {
            state.transactionList.data = [];
            state.transactionList.isLoading = false;
            state.transactionList.isError = false;
            state.transactionList.isSuccess = false;
        },
    },
});

export const {
    getAllTransactionList,
    getAllTransactionListSuccess,
    getAllTransactionListFailed,
    resetGetAllTransactionList,
} = transactionsSlice.actions;

export default transactionsSlice.reducer;
