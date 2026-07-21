export interface UserCreateModel {
    email: string;
    passwordHash: string;
    profilePicture?: number; // enum -> number (field in C#)
    username: string;
}
