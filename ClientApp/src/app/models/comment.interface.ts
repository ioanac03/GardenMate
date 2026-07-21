export interface CommentModel {
    idUser: string;
    idTip: string;
    id: string;
    description: string;
    date: string; // DateOnly -> ISO date string
}
