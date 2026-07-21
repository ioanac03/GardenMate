export interface CommentCreateModel {
    idUser: string;
    idTip: string;
    description: string;
    date: string; // DateOnly -> ISO date string
}
