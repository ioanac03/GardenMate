export interface UserCreateModel {
    Email: string;
    PasswordHash: string;
    Picture?: number; // enum -> number (field in C#)
    Username: string;
}
