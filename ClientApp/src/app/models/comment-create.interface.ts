export interface CommentCreateModel {
    IdUser: string;
    IdTip: string;
    Description: string;
    Date: string; // DateOnly -> ISO date string
}
