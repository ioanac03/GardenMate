export interface RefreshHashTokenModel {
    Id: string;
    HashToken: string;
    Expires: string; // DateTime -> ISO string
    Created: string; // DateTime -> ISO string
    IdUser: string;
}
