import { CommentModel } from './comment.interface';

export interface TipCreateModel {
    idUser: string;
    idImage: string;
    idPlant: string;
    title: string;
    category: number; // enum -> number
    date: string; // DateOnly -> ISO date string
    season: number; // enum -> number
    instructions: string;
    tools?: string | null;
    bestTiming?: string | null;
    commonMistakes?: string | null;
    comments?: CommentModel[] | null;
}
