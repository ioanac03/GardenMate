import { PlantModel } from './plant.interface';
import { ImageModel } from './image.interface';
import { TipModel } from './tip.interface';

export interface UserModel {
    id: string;
    email: string;
    passwordHash: string;
    profilePicture?: number;
    username: string;
    plants?: PlantModel[] | null;
    images?: ImageModel[] | null;
    tips?: TipModel[] | null;
}
