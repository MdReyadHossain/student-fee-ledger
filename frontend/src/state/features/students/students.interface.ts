export interface IEnrollStudentPayload {
    name: string;
    mobile: string;
    branchId: number;
    programId: number;
    courseIds: number[];
    discountPercent: number;
}

export interface IStudentListPayload {
    page?: number;
    perPage?: number;
    searchKey?: string;
}

export interface IStudentCourseBreakdown {
    courseId: number;
    courseName: string;
    fee: number;
    discount: number;
    payable: number;
}

export interface IPaymentReversalInfo {
    id: number;
    branchId: number;
    branchName: string;
    reason: string;
    reversedAt: string;
}

export interface IStudentPayment {
    id: number;
    receiptNumber: string;
    studentId: number;
    branchId: number;
    branchName: string;
    amount: number;
    receivedAt: string;
    createdAt: string;
    isReversed: boolean;
    reversal: IPaymentReversalInfo | null;
}

export interface IStudentSummary {
    id: number;
    name: string;
    mobile: string;
    branchId: number;
    branchName: string;
    programId: number;
    programName: string;
    discountPercent: number;
    totalFee: number;
    totalDiscount: number;
    totalPayable: number;
    totalPaid: number;
    due: number;
    enrolledAt: string;
}

export interface IStudentDetail extends IStudentSummary {
    courses: IStudentCourseBreakdown[];
    payments: IStudentPayment[];
}
