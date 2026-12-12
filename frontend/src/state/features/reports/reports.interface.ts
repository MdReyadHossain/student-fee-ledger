export interface IDailyCollectionPayload {
    branchId: number;
    date?: string;
}

export interface IDailyCollectionPaymentItem {
    paymentId: number;
    receiptNumber: string;
    studentId: number;
    studentName: string;
    studentMobile: string;
    amount: number;
    receivedAt: string;
    isReversed: boolean;
}

export interface IDailyCollectionReversalItem {
    reversalId: number;
    paymentId: number;
    originalReceiptNumber: string;
    studentId: number;
    studentName: string;
    studentMobile: string;
    amount: number;
    reason: string;
    reversedAt: string;
}

export interface IDailyCollectionReport {
    branchId: number;
    branchName: string;
    date: string;
    totalCollected: number;
    totalReversed: number;
    netCollection: number;
    payments: IDailyCollectionPaymentItem[];
    reversals: IDailyCollectionReversalItem[];
}

export interface IProgramDueSummary {
    programId: number;
    programName: string;
    totalStudents: number;
    studentsWithDue: number;
    totalPayable: number;
    totalPaid: number;
    totalDue: number;
}

export interface IBranchDueReport {
    branchId: number;
    branchName: string;
    totalStudents: number;
    studentsWithDue: number;
    grandTotalPayable: number;
    grandTotalPaid: number;
    grandTotalDue: number;
    programs: IProgramDueSummary[];
}
