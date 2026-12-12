import { IBranch, ICreateBranchPayload } from '../state/features/branches/branches.interface';
import httpRequest from './api/httpRequest';

class BranchesService {
    getBranches() {
        return httpRequest.get<IBranch[]>('/branches');
    }

    createBranch(payload: ICreateBranchPayload) {
        return httpRequest.post<IBranch>('/branches', payload);
    }
}

export default new BranchesService();
