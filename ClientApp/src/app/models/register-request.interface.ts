export interface RegisterRequestModel {
    email: string;
    password: string;
    confirmPassword: string;
    username: string;
    picture: number; // enum -> number
}
