import { WithPagination } from '../interface/response.interface';
import { ITransaction, ITransactionListPayload } from '../state/features/transactions/transactions.interface';
import httpRequestAuth from './api/httpRequestAuth';

class TransactionsService {
    getAllTransactions(params: ITransactionListPayload) {
        return httpRequestAuth.get<WithPagination<ITransaction>>('transaction/list', params);
    }
}

export default new TransactionsService();
