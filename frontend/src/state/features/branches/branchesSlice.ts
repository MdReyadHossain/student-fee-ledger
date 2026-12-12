import { createSlice, PayloadAction } from '@reduxjs/toolkit';
import { IBranch, ICreateBranchPayload } from './branches.interface';

const ACTIVE_BRANCH_STORAGE_KEY = 'active_branch_id';

function readStoredBranchId(): number | null {
    try {
        const raw = localStorage.getItem(ACTIVE_BRANCH_STORAGE_KEY);
        if (!raw) return null;
        const parsed = Number(raw);
        return Number.isInteger(parsed) && parsed > 0 ? parsed : null;
    } catch {
        return null;
    }
}

function writeStoredBranchId(branchId: number | null) {
    try {
        if (branchId && branchId > 0) {
            localStorage.setItem(ACTIVE_BRANCH_STORAGE_KEY, String(branchId));
        } else {
            localStorage.removeItem(ACTIVE_BRANCH_STORAGE_KEY);
        }
    } catch {
        // Ignore storage quota errors
    }
}

const initialState = {
    activeBranchId: readStoredBranchId() as number | null,
    branchList: {
        data: [] as IBranch[],
        isLoading: false,
        isSuccess: false,
        isError: false,
        isNetworkError: false,
        errorMessage: '',
    },
    createBranch: {
        data: null as IBranch | null,
        isLoading: false,
        isSuccess: false,
        isError: false,
        errorMessage: '',
    },
};

const branchesSlice = createSlice({
    name: 'branches',
    initialState,
    reducers: {
        setActiveBranchId: (state, action: PayloadAction<number | null>) => {
            state.activeBranchId = action.payload;
            writeStoredBranchId(action.payload);
        },

        getBranches: (state) => {
            state.branchList.isLoading = true;
            state.branchList.isError = false;
            state.branchList.isNetworkError = false;
            state.branchList.errorMessage = '';
        },
        getBranchesSuccess: (state, action: PayloadAction<IBranch[]>) => {
            const branches = action.payload ?? [];
            state.branchList.data = branches;
            state.branchList.isLoading = false;
            state.branchList.isSuccess = true;
            state.branchList.isError = false;
            state.branchList.isNetworkError = false;
            state.branchList.errorMessage = '';

            // Auto-resolve active branch from localStorage or select first branch
            const validExisting = branches.some((b) => b.id === state.activeBranchId);
            if (!validExisting) {
                const nextId = branches.length > 0 ? branches[0].id : null;
                state.activeBranchId = nextId;
                writeStoredBranchId(nextId);
            }
        },
        getBranchesFailed: (state, action: PayloadAction<{ message?: string; isNetworkError?: boolean } | undefined>) => {
            state.branchList.isLoading = false;
            state.branchList.isSuccess = false;
            state.branchList.isError = true;
            state.branchList.isNetworkError = Boolean(action.payload?.isNetworkError);
            state.branchList.errorMessage = action.payload?.message ?? 'Failed to fetch branches';
        },
        resetGetBranches: (state) => {
            state.branchList.data = [];
            state.branchList.isLoading = false;
            state.branchList.isSuccess = false;
            state.branchList.isError = false;
            state.branchList.isNetworkError = false;
            state.branchList.errorMessage = '';
        },

        createBranch: (state, _action: PayloadAction<ICreateBranchPayload>) => {
            state.createBranch.isLoading = true;
            state.createBranch.isSuccess = false;
            state.createBranch.isError = false;
            state.createBranch.errorMessage = '';
        },
        createBranchSuccess: (state, action: PayloadAction<IBranch>) => {
            state.createBranch.data = action.payload;
            state.createBranch.isLoading = false;
            state.createBranch.isSuccess = true;
            state.createBranch.isError = false;
            state.createBranch.errorMessage = '';
            if (!state.activeBranchId && action.payload?.id) {
                state.activeBranchId = action.payload.id;
                writeStoredBranchId(action.payload.id);
            }
        },
        createBranchFailed: (state, action: PayloadAction<string | undefined>) => {
            state.createBranch.isLoading = false;
            state.createBranch.isSuccess = false;
            state.createBranch.isError = true;
            state.createBranch.errorMessage = action.payload ?? 'Failed to create branch';
        },
        resetCreateBranch: (state) => {
            state.createBranch.data = null;
            state.createBranch.isLoading = false;
            state.createBranch.isSuccess = false;
            state.createBranch.isError = false;
            state.createBranch.errorMessage = '';
        },
    },
});

export const {
    setActiveBranchId,
    getBranches,
    getBranchesSuccess,
    getBranchesFailed,
    resetGetBranches,
    createBranch,
    createBranchSuccess,
    createBranchFailed,
    resetCreateBranch,
} = branchesSlice.actions;

export default branchesSlice.reducer;
