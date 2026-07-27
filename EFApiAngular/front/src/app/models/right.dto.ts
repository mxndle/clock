export interface Right {
    id: number;
    canEdit: boolean;
    canDelete: boolean;
    canCreate: boolean;
    canExecute: boolean;
    idUser: number;
    idProgramm: number;
    nameUser?: string;
    nameProgramm?: string;
}