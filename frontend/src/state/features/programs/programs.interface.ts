export interface ICourse {
    id: number;
    programId: number;
    name: string;
    fee: number;
    createdAt: string;
    updatedAt: string;
}

export interface IProgram {
    id: number;
    name: string;
    createdAt: string;
    courses: ICourse[];
}

export interface ICreateCourseItemPayload {
    name: string;
    fee: number;
}

export interface ICreateProgramPayload {
    name: string;
    courses: ICreateCourseItemPayload[];
}

export interface IUpdateCourseFeePayload {
    courseId: number;
    fee: number;
}
