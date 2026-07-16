import { CommentModel } from './comment.interface';
import { PlantModel } from './plant.interface';

export interface TipWithPlantModel {
    Id: string;
    IdUser: string;
    IdImage?: string | null;
    IdPlant: string;
    Title: string;
    Category: number; // enum -> number
    Date: string; // DateOnly -> ISO date string
    Season: number; // enum -> number
    Instructions: string;
    Tools?: string | null;
    BestTiming?: string | null;
    CommonMistakes?: string | null;
    Plant: PlantModel;
    Comments: CommentModel[];
}
