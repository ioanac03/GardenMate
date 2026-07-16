export interface PlantModel {
    Id: string;
    IdUser: string;
    Name: string;
    SoilType: number; // enum -> number
    PlantingDate: string; // DateOnly -> ISO date string
    TempMax: number;
    WaterFrequency: number; // enum -> number
    Location: number; // enum -> number
    PlantType: number; // enum -> number
    Difficulty: number; // enum -> number
}
