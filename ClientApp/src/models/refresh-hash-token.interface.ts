export interface RefreshHashTokenModel {
    id: string;
    hashToken: string;
    expires: string; // DateTime -> ISO string
    created: string; // DateTime -> ISO string
    idUser: string;
}
