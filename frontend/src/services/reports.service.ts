import {
    IBranchDueReport,
    IDailyCollectionPayload,
    IDailyCollectionReport,
} from '../state/features/reports/reports.interface';
import httpRequest from './api/httpRequest';

class ReportsService {
    getDailyCollection(payload: IDailyCollectionPayload) {
        return httpRequest.get<IDailyCollectionReport>(`/branches/${payload.branchId}/collections`, {
            date: payload.date,
        });
    }

    getBranchDueReport(branchId: number) {
        return httpRequest.get<IBranchDueReport>(`/branches/${branchId}/due-report`);
    }
}

export default new ReportsService();
