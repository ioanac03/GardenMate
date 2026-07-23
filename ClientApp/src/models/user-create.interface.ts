import { ProfilePictures } from "../shared/enums/profile-picture.enum";

export interface UserCreateModel {
    email: string;
    passwordHash: string;
    profilePicture?: ProfilePictures; // enum -> number (field in C#)
    username: string;
}
