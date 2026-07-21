import { UserModel } from "./user.model.interface";

export interface CommentCreateModel {
    idUser: string;
    idTip: string;
    description: string;
    date: string; 
    user?: UserModel | null;
}
