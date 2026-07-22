export interface PlantModel {
    id: string;
    idUser: string;
    name: string;
    soilType: number; // enum -> number
    plantingDate: string; // DateOnly -> ISO date string
    tempMax: number;
    waterFrequency: number; // enum -> number
    location: number; // enum -> number
    plantType: number; // enum -> number
    difficulty: number; // enum -> number
}
