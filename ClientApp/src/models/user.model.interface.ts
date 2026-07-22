import { PlantModel } from './plant.interface';
import { ImageModel } from './image.interface';
import { TipModel } from './tip.interface';
import { ProfilePictures } from '../shared/enums/profile-picture.enum';
export interface UserModel {
    id: string;
    email: string;
    passwordHash: string;
    profilePicture?: ProfilePictures;
    username: string;
    plants?: PlantModel[] | null;
    images?: ImageModel[] | null;
    tips?: TipModel[] | null;
}
