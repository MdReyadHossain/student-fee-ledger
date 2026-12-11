export interface ITransaction {
    uid: string;
    remarks: string;
    amount: number;
    status: any;
    transactionId: string;
    createdAt: string;
    updatedAt: string;
    member: any;
}

export interface ITransactionListPayload {
    page?: number;
    perPage?: number;
    searchText?: string;
    startDate?: string;
    endDate?: string;
}
