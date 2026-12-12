import { WithPagination } from '../interface/response.interface';
import {
    IEnrollStudentPayload,
    IStudentDetail,
    IStudentListPayload,
    IStudentSummary,
} from '../state/features/students/students.interface';
import httpRequest from './api/httpRequest';

class StudentsService {
    enrollStudent(payload: IEnrollStudentPayload) {
        return httpRequest.post<IStudentDetail>('/students', payload);
    }

    getStudents(params: IStudentListPayload) {
        return httpRequest.get<WithPagination<IStudentSummary>>('/students', params);
    }

    getStudentDetails(studentId: number) {
        return httpRequest.get<IStudentDetail>(`/students/${studentId}`);
    }
}

export default new StudentsService();
