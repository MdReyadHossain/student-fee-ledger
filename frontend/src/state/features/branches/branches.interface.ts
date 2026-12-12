export interface IBranch {
    id: number;
    code: string;
    name: string;
    createdAt: string;
}

export interface ICreateBranchPayload {
    name: string;
    code?: string;
}
