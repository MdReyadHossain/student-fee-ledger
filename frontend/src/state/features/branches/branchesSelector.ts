import { RootState } from '../../store';

export const selectBranchesState = (state: RootState) => state.branches;
export const selectActiveBranchId = (state: RootState) => state.branches.activeBranchId;
export const selectActiveBranch = (state: RootState) =>
    state.branches.branchList.data.find((b) => b.id === state.branches.activeBranchId) ?? null;
