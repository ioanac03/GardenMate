export interface ImageModel {
    id: string;
    idUser: string;
    idPlant: string;
    fileName: string;
    filePath: string;
    contentType: string;
    uploadedAt: string; // DateTime -> ISO string
}
