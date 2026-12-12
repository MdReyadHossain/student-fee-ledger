import { configureStore } from '@reduxjs/toolkit';
import { act, render, screen } from '@testing-library/react';
import { Provider } from 'react-redux';
import { MemoryRouter, Route, Routes } from 'react-router-dom';
import { describe, expect, it, vi } from 'vitest';
import ErrorBoundary from '../components/common/ErrorBoundary';
import LedgerLayout from '../components/layouts/LedgerLayout';
import StudentDetailsPage from '../components/ledger/StudentDetailsPage';
import { getBranchesFailed } from '../state/features/branches/branchesSlice';
import rootReducer from '../state/rootReducer';

function createTestStore(preloadedState?: any) {
    return configureStore({
        reducer: rootReducer,
        preloadedState,
    });
}

describe('Ledger UI components', () => {
    it('LedgerLayout renders active branch badge and network error banner', () => {
        const store = createTestStore({
            branches: {
                activeBranchId: 1,
                branchList: {
                    data: [{ id: 1, code: '001', name: 'Dhaka Main', createdAt: '2026-12-12T00:00:00Z' }],
                    isLoading: false,
                    isSuccess: true,
                    isError: true,
                    isNetworkError: true,
                    errorMessage: 'Network Error',
                },
                createBranch: { data: null, isLoading: false, isSuccess: false, isError: false, errorMessage: '' },
            },
        });

        render(
            <Provider store={store}>
                <MemoryRouter initialEntries={['/students']}>
                    <Routes>
                        <Route path="/" element={<LedgerLayout />}>
                            <Route path="students" element={<div>Students Mock</div>} />
                        </Route>
                    </Routes>
                </MemoryRouter>
            </Provider>
        );

        act(() => {
            store.dispatch(getBranchesFailed({ message: 'Network Error', isNetworkError: true }));
        });

        expect(screen.getByText('Student Fee & Due Ledger')).toBeInTheDocument();
        expect(screen.getByText('Enroll Student')).toBeInTheDocument();
        expect(screen.getByText('Students')).toBeInTheDocument();
        expect(screen.getByText('Daily Collection')).toBeInTheDocument();
        expect(screen.getByText('Due Report')).toBeInTheDocument();
        expect(screen.getByText(/Active Counter: 001 - Dhaka Main/)).toBeInTheDocument();
        expect(screen.getByText(/Cannot connect to the server/)).toBeInTheDocument();
        expect(document.body.textContent ?? '').not.toMatch(/[\u0980-\u09FF]/);
    });

    it('StudentDetailsPage hides payment form with Fully Paid message when due is 0 and disables Reverse on reversed payment', () => {
        const store = createTestStore({
            branches: {
                activeBranchId: 1,
                branchList: {
                    data: [{ id: 1, code: '001', name: 'Dhaka Main', createdAt: '2026-12-12T00:00:00Z' }],
                    isLoading: false,
                    isSuccess: true,
                    isError: false,
                    isNetworkError: false,
                    errorMessage: '',
                },
                createBranch: { data: null, isLoading: false, isSuccess: false, isError: false, errorMessage: '' },
            },
            students: {
                studentList: { data: [], page: 1, perPage: 10, count: 0, pages: 0, searchKey: '', isLoading: false, isSuccess: false, isError: false, errorMessage: '' },
                enrollStudent: { data: null, isLoading: false, isSuccess: false, isError: false, errorMessage: '' },
                studentDetails: {
                    data: {
                        id: 5,
                        name: 'Ayesha',
                        mobile: '01711111111',
                        branchId: 1,
                        branchName: 'Dhaka Main',
                        programId: 1,
                        programName: 'Web Dev',
                        discountPercent: 0,
                        totalFee: 5000,
                        totalDiscount: 0,
                        totalPayable: 5000,
                        totalPaid: 5000,
                        due: 0,
                        enrolledAt: '2026-12-12T00:00:00Z',
                        courses: [{ courseId: 1, courseName: 'React', fee: 5000, discount: 0, payable: 5000 }],
                        payments: [
                            {
                                id: 10,
                                receiptNumber: '0010000001',
                                studentId: 5,
                                branchId: 1,
                                branchName: 'Dhaka Main',
                                amount: 5000,
                                receivedAt: '2026-12-12T01:00:00Z',
                                createdAt: '2026-12-12T01:00:00Z',
                                isReversed: true,
                                reversal: {
                                    id: 1,
                                    branchId: 1,
                                    branchName: 'Dhaka Main',
                                    reason: 'Mistake',
                                    reversedAt: '2026-12-12T02:00:00Z',
                                },
                            },
                        ],
                    },
                    isLoading: false,
                    isSuccess: true,
                    isError: false,
                    errorMessage: '',
                },
            },
        });

        render(
            <Provider store={store}>
                <MemoryRouter initialEntries={['/students/5']}>
                    <Routes>
                        <Route path="/students/:studentId" element={<StudentDetailsPage />} />
                    </Routes>
                </MemoryRouter>
            </Provider>
        );

        expect(screen.getAllByText(/Fully Paid/i).length).toBeGreaterThan(0);
        const reverseBtn = screen.getByRole('button', { name: 'Reverse' });
        expect(reverseBtn).toBeDisabled();
    });

    it('LedgerLayout displays setup prompt banner when zero branches exist', () => {
        const store = createTestStore({
            branches: {
                activeBranchId: null,
                branchList: {
                    data: [],
                    isLoading: false,
                    isSuccess: true,
                    isError: false,
                    isNetworkError: false,
                    errorMessage: '',
                },
                createBranch: { data: null, isLoading: false, isSuccess: false, isError: false, errorMessage: '' },
            },
        });

        render(
            <Provider store={store}>
                <MemoryRouter initialEntries={['/students']}>
                    <Routes>
                        <Route path="/" element={<LedgerLayout />}>
                            <Route path="students" element={<div>Students Mock</div>} />
                        </Route>
                    </Routes>
                </MemoryRouter>
            </Provider>
        );

        expect(screen.getByText('No branches have been created yet. Create a branch in Setup first.')).toBeInTheDocument();
        expect(screen.getByRole('link', { name: 'Go to Setup' })).toHaveAttribute('href', '/setup');
    });

    it('ErrorBoundary catches render errors and displays Reload Application fallback', () => {
        const consoleSpy = vi.spyOn(console, 'error').mockImplementation(() => {});
        const BrokenWidget = () => {
            throw new Error('Simulated UI crash');
        };

        render(
            <ErrorBoundary>
                <BrokenWidget />
            </ErrorBoundary>
        );

        expect(screen.getByText('Something went wrong')).toBeInTheDocument();
        expect(screen.getByText('Simulated UI crash')).toBeInTheDocument();
        expect(screen.getByRole('button', { name: 'Reload Application' })).toBeInTheDocument();
        consoleSpy.mockRestore();
    });
});
