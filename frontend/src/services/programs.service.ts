import {
    ICourse,
    ICreateProgramPayload,
    IProgram,
    IUpdateCourseFeePayload,
} from '../state/features/programs/programs.interface';
import httpRequest from './api/httpRequest';

class ProgramsService {
    getPrograms() {
        return httpRequest.get<IProgram[]>('/programs');
    }

    createProgram(payload: ICreateProgramPayload) {
        return httpRequest.post<IProgram>('/programs', payload);
    }

    updateCourseFee(payload: IUpdateCourseFeePayload) {
        return httpRequest.patch<ICourse>(`/courses/${payload.courseId}`, { fee: payload.fee });
    }
}

export default new ProgramsService();
