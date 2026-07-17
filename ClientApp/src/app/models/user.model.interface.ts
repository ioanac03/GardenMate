import { PlantModel } from './plant.interface';
import { ImageModel } from './image.interface';
import { TipModel } from './tip.interface';

export interface UserModel {
    Id: string;
    Email: string;
    PasswordHash: string;
    ProfilePicture?: number;
    Username: string;
    Plants?: PlantModel[] | null;
    Images?: ImageModel[] | null;
    Tips?: TipModel[] | null;
}
