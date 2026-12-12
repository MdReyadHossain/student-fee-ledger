import { beforeEach, describe, expect, it } from 'vitest';
import branchesReducer, {
    getBranches,
    getBranchesFailed,
    getBranchesSuccess,
    resetGetBranches,
    setActiveBranchId,
} from '../state/features/branches/branchesSlice';
import paymentsReducer, {
    collectPayment,
    collectPaymentFailed,
    collectPaymentSuccess,
    resetCollectPayment,
} from '../state/features/payments/paymentsSlice';
import studentsReducer, {
    getStudents,
    getStudentsSuccess,
    resetGetStudents,
} from '../state/features/students/studentsSlice';

describe('ledger Redux slices', () => {
    beforeEach(() => {
        localStorage.clear();
    });

    it('branchesSlice auto-selects first branch and persists selection in localStorage', () => {
        let state = branchesReducer(undefined, getBranches());
        expect(state.branchList.isLoading).toBe(true);

        state = branchesReducer(
            state,
            getBranchesSuccess([
                { id: 1, code: '001', name: 'Dhaka', createdAt: '2026-12-12T00:00:00Z' },
                { id: 2, code: '002', name: 'Sylhet', createdAt: '2026-12-12T00:00:00Z' },
            ])
        );
        expect(state.activeBranchId).toBe(1);
        expect(localStorage.getItem('active_branch_id')).toBe('1');

        state = branchesReducer(state, setActiveBranchId(2));
        expect(state.activeBranchId).toBe(2);
        expect(localStorage.getItem('active_branch_id')).toBe('2');

        state = branchesReducer(state, getBranchesFailed({ message: 'Down', isNetworkError: true }));
        expect(state.branchList.isNetworkError).toBe(true);

        state = branchesReducer(state, resetGetBranches());
        expect(state.branchList.data).toHaveLength(0);
    });

    it('studentsSlice handles paginated list transitions and reset', () => {
        let state = studentsReducer(undefined, getStudents({ page: 2, perPage: 10, searchKey: 'Rahim' }));
        expect(state.studentList.isLoading).toBe(true);
        expect(state.studentList.searchKey).toBe('Rahim');

        state = studentsReducer(
            state,
            getStudentsSuccess({
                rows: [],
                count: 25,
                page: 2,
                perPage: 10,
                pages: 3,
            })
        );
        expect(state.studentList.count).toBe(25);
        expect(state.studentList.pages).toBe(3);
        expect(state.studentList.isSuccess).toBe(true);

        state = studentsReducer(state, resetGetStudents());
        expect(state.studentList.count).toBe(0);
        expect(state.studentList.isSuccess).toBe(false);
    });

    it('paymentsSlice transitions collectPayment -> success/failed -> reset', () => {
        const req = { studentId: 1, branchId: 1, amount: 1000, idempotencyKey: 'abc' };
        let state = paymentsReducer(undefined, collectPayment(req));
        expect(state.collectPayment.isLoading).toBe(true);

        state = paymentsReducer(
            state,
            collectPaymentSuccess({
                id: 10,
                receiptNumber: '0010000001',
                studentId: 1,
                branchId: 1,
                branchName: 'Dhaka',
                amount: 1000,
                receivedAt: '2026-12-12T05:00:00Z',
                createdAt: '2026-12-12T05:00:00Z',
                isReversed: false,
                reversal: null,
            })
        );
        expect(state.collectPayment.isSuccess).toBe(true);
        expect(state.collectPayment.data?.receiptNumber).toBe('0010000001');

        state = paymentsReducer(state, collectPaymentFailed('Overpayment'));
        expect(state.collectPayment.isError).toBe(true);
        expect(state.collectPayment.errorMessage).toBe('Overpayment');

        state = paymentsReducer(state, resetCollectPayment());
        expect(state.collectPayment.data).toBeNull();
        expect(state.collectPayment.isError).toBe(false);
    });
});
