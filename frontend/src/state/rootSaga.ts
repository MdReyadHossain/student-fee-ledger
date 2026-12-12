import { all } from 'redux-saga/effects';
import branchesSaga from './features/branches/branchesSaga';
import fontSaga from './features/fonts/fontSaga';
import paymentsSaga from './features/payments/paymentsSaga';
import programsSaga from './features/programs/programsSaga';
import reportsSaga from './features/reports/reportsSaga';
import studentsSaga from './features/students/studentsSaga';
import transactionsSaga from './features/transactions/transactionsSaga';
import userAuthSaga from './features/userAuth/userAuth.saga';
import usersSaga from './features/users/usersSaga';

export default function* rootSaga() {
    yield all([
        usersSaga(),
        userAuthSaga(),
        transactionsSaga(),
        fontSaga(),
        branchesSaga(),
        programsSaga(),
        studentsSaga(),
        paymentsSaga(),
        reportsSaga(),
    ]);
}
