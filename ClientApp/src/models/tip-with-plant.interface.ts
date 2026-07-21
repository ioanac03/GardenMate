import { CommentModel } from './comment.interface';
import { PlantModel } from './plant.interface';
import { UserModel } from './user.model.interface';

export interface TipWithPlantModel {
    id: string;
    idUser: string;
    idImage?: string | null;
    idPlant: string;
    title: string;
    category: number; // enum -> number
    date: string; // DateOnly -> ISO date string
    season: number; // enum -> number
    instructions: string;
    tools?: string | null;
    bestTiming?: string | null;
    commonMistakes?: string | null;
    plant: PlantModel;
    comments: CommentModel[];
    user?: UserModel | null;
}
