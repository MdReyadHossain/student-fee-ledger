import { all } from 'redux-saga/effects';
import userAuthSaga from './features/userAuth/userAuth.saga';
import fontSaga from './features/fonts/fontSaga';
import usersSaga from './features/users/usersSaga';
import transactionsSaga from './features/transactions/transactionsSaga';

export default function* rootSaga() {
    yield all([
        usersSaga(),
        userAuthSaga(),
        transactionsSaga(),
        fontSaga()
    ]);
}
