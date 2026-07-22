import { UserModel } from "./user.model.interface";

export interface CommentModel {
    idUser: string;
    idTip: string;
    id: string;
    description: string;
    date: string; 
    user?: UserModel | null;    
}
