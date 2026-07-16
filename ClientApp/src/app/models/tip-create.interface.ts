import { CommentModel } from './comment.interface';

export interface TipCreateModel {
    IdUser: string;
    IdImage: string;
    IdPlant: string;
    Title: string;
    Category: number; // enum -> number
    Date: string; // DateOnly -> ISO date string
    Season: number; // enum -> number
    Instructions: string;
    Tools?: string | null;
    BestTiming?: string | null;
    CommonMistakes?: string | null;
    Comments?: CommentModel[] | null;
}
