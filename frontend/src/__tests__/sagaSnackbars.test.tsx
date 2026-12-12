import { configureStore, Middleware } from '@reduxjs/toolkit';
import { act, render, screen } from '@testing-library/react';
import { ThemeProvider } from 'convertupleads-theme';
import { Provider } from 'react-redux';
import createSagaMiddleware from 'redux-saga';
import { all } from 'redux-saga/effects';
import { afterEach, beforeEach, describe, expect, it, vi } from 'vitest';
import Snackbars from '@/components/common/snackbar/Snackbars';
import branchesService from '@/services/branches.service';
import paymentsService from '@/services/payments.service';
import programsService from '@/services/programs.service';
import reportsService from '@/services/reports.service';
import studentsService from '@/services/students.service';
import branchesSaga from '@/state/features/branches/branchesSaga';
import { createBranch, getBranches } from '@/state/features/branches/branchesSlice';
import paymentsSaga from '@/state/features/payments/paymentsSaga';
import { collectPayment, reversePayment } from '@/state/features/payments/paymentsSlice';
import programsSaga from '@/state/features/programs/programsSaga';
import { createProgram, getPrograms, updateCourseFee } from '@/state/features/programs/programsSlice';
import reportsSaga from '@/state/features/reports/reportsSaga';
import { getBranchDueReport, getDailyCollection } from '@/state/features/reports/reportsSlice';
import { showErrorSnackbar, showSuccessSnackbar } from '@/state/features/snackbar/snackbarSlice';
import studentsSaga from '@/state/features/students/studentsSaga';
import { enrollStudent, getStudentDetails, getStudents } from '@/state/features/students/studentsSlice';
import rootReducer from '@/state/rootReducer';

function createSagaTestStore() {
    const sagaMiddleware = createSagaMiddleware();
    const dispatchedActions: string[] = [];
    const actionTrackerMiddleware: Middleware = () => (next) => (action) => {
        if (typeof action === 'object' && action !== null && 'type' in action) {
            dispatchedActions.push(String((action as { type: string }).type));
        }
        return next(action);
    };

    const store = configureStore({
        reducer: rootReducer,
        middleware: (getDefaultMiddleware) =>
            getDefaultMiddleware({ serializableCheck: false }).concat(actionTrackerMiddleware, sagaMiddleware),
    });

    const task = sagaMiddleware.run(function* testRootSaga() {
        yield all([branchesSaga(), programsSaga(), studentsSaga(), paymentsSaga(), reportsSaga()]);
    });

    return { store, task, dispatchedActions };
}

const flushPromises = () => new Promise((resolve) => setTimeout(resolve, 0));

describe('Modification vs GET API Snackbar behavior', () => {
    beforeEach(() => {
        vi.restoreAllMocks();
    });

    afterEach(() => {
        vi.useRealTimers();
    });

    it('shows success snackbar on every Create/Update/Reverse modification API success and error snackbar on failure', async () => {
        const { store, task, dispatchedActions } = createSagaTestStore();

        vi.spyOn(branchesService, 'createBranch').mockResolvedValueOnce({
            status: true,
            code: 201,
            message: 'Created',
            data: { id: 1, code: '001', name: 'Dhaka', createdAt: '2026-12-12T00:00:00Z' },
        });
        vi.spyOn(branchesService, 'getBranches').mockResolvedValue({
            status: true,
            code: 200,
            message: 'OK',
            data: [],
        });

        store.dispatch(createBranch({ code: '001', name: 'Dhaka' }));
        await flushPromises();
        expect(dispatchedActions).toContain(showSuccessSnackbar.type);
        expect(store.getState().snackbar.isSuccessSnackbarOpen).toBe(true);
        expect(store.getState().snackbar.successMessage).toContain('Dhaka');

        vi.spyOn(branchesService, 'createBranch').mockResolvedValueOnce({
            status: false,
            code: 409,
            message: 'Branch code exists',
            data: null,
        } as never);
        store.dispatch(createBranch({ code: '001', name: 'Dhaka' }));
        await flushPromises();
        expect(store.getState().snackbar.isErrorSnackbarOpen).toBe(true);
        expect(store.getState().snackbar.errorMessage).toBe('Branch code exists');

        vi.spyOn(programsService, 'createProgram').mockResolvedValueOnce({
            status: true,
            code: 201,
            message: 'Created',
            data: {
                id: 1,
                name: 'HSC Physics',
                createdAt: '2026-12-12T00:00:00Z',
                courses: [
                    {
                        id: 10,
                        programId: 1,
                        name: 'Mechanics',
                        fee: 5000,
                        createdAt: '2026-12-12T00:00:00Z',
                        updatedAt: '2026-12-12T00:00:00Z',
                    },
                ],
            },
        });
        vi.spyOn(programsService, 'getPrograms').mockResolvedValue({
            status: true,
            code: 200,
            message: 'OK',
            data: [],
        });

        store.dispatch(createProgram({ name: 'HSC Physics', courses: [{ name: 'Mechanics', fee: 5000 }] }));
        await flushPromises();
        expect(store.getState().snackbar.isSuccessSnackbarOpen).toBe(true);
        expect(store.getState().snackbar.successMessage).toContain('HSC Physics');

        vi.spyOn(programsService, 'updateCourseFee').mockRejectedValueOnce(new Error('Server error'));
        store.dispatch(updateCourseFee({ courseId: 10, fee: 5500 }));
        await flushPromises();
        expect(store.getState().snackbar.isErrorSnackbarOpen).toBe(true);
        expect(store.getState().snackbar.errorMessage).toBe('Failed to update course fee');

        vi.spyOn(programsService, 'updateCourseFee').mockResolvedValueOnce({
            status: true,
            code: 200,
            message: 'Updated',
            data: {
                id: 10,
                programId: 1,
                name: 'Mechanics',
                fee: 5500,
                createdAt: '2026-12-12T00:00:00Z',
                updatedAt: '2026-12-12T01:00:00Z',
            },
        });
        store.dispatch(updateCourseFee({ courseId: 10, fee: 5500 }));
        await flushPromises();
        expect(store.getState().snackbar.isSuccessSnackbarOpen).toBe(true);
        expect(store.getState().snackbar.successMessage).toContain('5500 BDT');

        vi.spyOn(studentsService, 'enrollStudent').mockResolvedValueOnce({
            status: true,
            code: 201,
            message: 'Enrolled',
            data: {
                id: 1,
                name: 'Rahim',
                mobile: '01711111111',
                branchId: 1,
                branchName: 'Dhaka',
                programId: 1,
                programName: 'HSC Physics',
                discountPercent: 0,
                totalFee: 5500,
                totalDiscount: 0,
                totalPayable: 5500,
                totalPaid: 0,
                due: 5500,
                enrolledAt: '2026-12-12T00:00:00Z',
                courses: [],
                payments: [],
            },
        });
        store.dispatch(
            enrollStudent({
                branchId: 1,
                programId: 1,
                courseIds: [10],
                name: 'Rahim',
                mobile: '01711111111',
                discountPercent: 0,
            })
        );
        await flushPromises();
        expect(store.getState().snackbar.isSuccessSnackbarOpen).toBe(true);
        expect(store.getState().snackbar.successMessage).toContain('Rahim');

        vi.spyOn(studentsService, 'getStudentDetails').mockResolvedValue({
            status: true,
            code: 200,
            message: 'OK',
            data: null,
        } as never);

        vi.spyOn(paymentsService, 'collectPayment').mockResolvedValueOnce({
            status: true,
            code: 201,
            message: 'Paid',
            data: {
                id: 100,
                receiptNumber: '001-20261212-0001',
                studentId: 1,
                branchId: 1,
                branchName: 'Dhaka',
                amount: 1000,
                receivedAt: '2026-12-12T01:00:00Z',
                createdAt: '2026-12-12T01:00:00Z',
                isReversed: false,
                reversal: null,
            },
        });
        store.dispatch(collectPayment({ studentId: 1, branchId: 1, amount: 1000, idempotencyKey: 'key-1' }));
        await flushPromises();
        expect(store.getState().snackbar.isSuccessSnackbarOpen).toBe(true);
        expect(store.getState().snackbar.successMessage).toContain('001-20261212-0001');

        vi.spyOn(paymentsService, 'reversePayment').mockResolvedValueOnce({
            status: false,
            code: 400,
            message: 'Already reversed',
            data: null,
        } as never);
        store.dispatch(reversePayment({ paymentId: 100, studentId: 1, reason: 'Mistake', idempotencyKey: 'rev-1' }));
        await flushPromises();
        expect(store.getState().snackbar.isErrorSnackbarOpen).toBe(true);
        expect(store.getState().snackbar.errorMessage).toBe('Already reversed');

        vi.spyOn(paymentsService, 'reversePayment').mockResolvedValueOnce({
            status: true,
            code: 200,
            message: 'Reversed',
            data: {
                id: 50,
                paymentId: 100,
                receiptNumber: '001-20261212-0001',
                studentId: 1,
                branchId: 1,
                branchName: 'Dhaka',
                amount: 1000,
                reason: 'Mistake',
                reversedAt: '2026-12-12T01:05:00Z',
            },
        });
        store.dispatch(reversePayment({ paymentId: 100, studentId: 1, reason: 'Mistake', idempotencyKey: 'rev-2' }));
        await flushPromises();
        expect(store.getState().snackbar.isSuccessSnackbarOpen).toBe(true);
        expect(store.getState().snackbar.successMessage).toContain('reversed');

        task.cancel();
    });

    it('never dispatches success snackbar on GET API responses', async () => {
        vi.useFakeTimers();
        const { store, task, dispatchedActions } = createSagaTestStore();

        vi.spyOn(branchesService, 'getBranches').mockResolvedValue({ status: true, code: 200, message: 'OK', data: [] });
        vi.spyOn(programsService, 'getPrograms').mockResolvedValue({ status: true, code: 200, message: 'OK', data: [] });
        vi.spyOn(studentsService, 'getStudents').mockResolvedValue({
            status: true,
            code: 200,
            message: 'OK',
            data: { count: 0, rows: [], page: 1, perPage: 10, pages: 0 },
        });
        vi.spyOn(studentsService, 'getStudentDetails').mockResolvedValue({
            status: true,
            code: 200,
            message: 'OK',
            data: {} as never,
        });
        vi.spyOn(reportsService, 'getDailyCollection').mockResolvedValue({
            status: true,
            code: 200,
            message: 'OK',
            data: {
                branchId: 1,
                branchName: 'Dhaka',
                date: '2026-12-12',
                netCollection: 0,
                totalCollected: 0,
                totalReversed: 0,
                payments: [],
                reversals: [],
            },
        });
        vi.spyOn(reportsService, 'getBranchDueReport').mockResolvedValue({
            status: true,
            code: 200,
            message: 'OK',
            data: {
                branchId: 1,
                branchName: 'Dhaka',
                totalStudents: 0,
                studentsWithDue: 0,
                grandTotalPayable: 0,
                grandTotalPaid: 0,
                grandTotalDue: 0,
                programs: [],
            },
        });

        store.dispatch(getBranches());
        store.dispatch(getPrograms());
        store.dispatch(getStudents({ page: 1, perPage: 10, searchKey: '' }));
        store.dispatch(getStudentDetails(1));
        store.dispatch(getDailyCollection({ branchId: 1, date: '2026-12-12' }));
        store.dispatch(getBranchDueReport(1));

        await vi.advanceTimersByTimeAsync(400);

        expect(dispatchedActions).not.toContain(showSuccessSnackbar.type);
        expect(dispatchedActions).not.toContain(showErrorSnackbar.type);
        expect(store.getState().snackbar.isSuccessSnackbarOpen).toBe(false);

        task.cancel();
    });

    it('renders SuccessSnackbar and ErrorSnackbar from Redux state', () => {
        const { store, task } = createSagaTestStore();

        render(
            <ThemeProvider>
                <Provider store={store}>
                    <Snackbars />
                </Provider>
            </ThemeProvider>
        );

        act(() => {
            store.dispatch(showSuccessSnackbar('Saved successfully'));
        });
        expect(screen.getByText('Saved successfully')).toBeInTheDocument();

        act(() => {
            store.dispatch(showErrorSnackbar('Operation failed'));
        });
        expect(screen.getByText('Operation failed')).toBeInTheDocument();

        task.cancel();
    });
});
