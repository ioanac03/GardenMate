import { ProfilePictures } from "../shared/enums/profile-picture.enum";

export interface RegisterRequestModel {
    email: string;
    password: string;
    confirmPassword: string;
    username: string;
    profilePicture: ProfilePictures; // enum -> number
}
