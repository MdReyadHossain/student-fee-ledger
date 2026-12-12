import { combineReducers } from '@reduxjs/toolkit';
import branchesSlice from './features/branches/branchesSlice';
import fontSlice from './features/fonts/fontSlice';
import localStateSlice from './features/localState/localStateSlice';
import paymentsSlice from './features/payments/paymentsSlice';
import programsSlice from './features/programs/programsSlice';
import reportsSlice from './features/reports/reportsSlice';
import snackbarSlice from './features/snackbar/snackbarSlice';
import studentsSlice from './features/students/studentsSlice';
import transactionsSlice from './features/transactions/transactionsSlice';
import userAuthSlice from './features/userAuth/userAuth.slice';
import usersSlice from './features/users/usersSlice';

const rootReducer = combineReducers({
    snackbar: snackbarSlice,
    users: usersSlice,
    localState: localStateSlice,
    userAuth: userAuthSlice,
    transactions: transactionsSlice,
    font: fontSlice,
    branches: branchesSlice,
    programs: programsSlice,
    students: studentsSlice,
    payments: paymentsSlice,
    reports: reportsSlice,
});

export default rootReducer;
