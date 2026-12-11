import { combineReducers } from '@reduxjs/toolkit';
import fontSlice from './features/fonts/fontSlice';
import localStateSlice from './features/localState/localStateSlice';
import snackbarSlice from './features/snackbar/snackbarSlice';
import userAuthSlice from './features/userAuth/userAuth.slice';
import usersSlice from './features/users/usersSlice';
import trantransactionsSlice from './features/transactions/transactionsSlice'

const rootReducer = combineReducers({
    snackbar: snackbarSlice,
    users: usersSlice,
    localState: localStateSlice,
    userAuth: userAuthSlice,
    transactions: trantransactionsSlice,
    font: fontSlice,
});

export default rootReducer;
