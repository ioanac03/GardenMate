import { HttpClient } from "@angular/common/http";
import  { Injectable } from '@angular/core';
import { catchError, map, Observable, of, Subject, tap } from 'rxjs';
import { UserModel } from '../app/models/user.model.interface'; 
@Injectable({
    providedIn : 'root'
})

export class UsersService{
    private readonly apiUrl = 'https://localhost:7294/api/User';

    private readonly usersChanged = new Subject<void>();

    public readonly usersChanged$ = this.usersChanged.asObservable();

    constructor(private readonly http: HttpClient){}

    getUsernameById(id: string): Observable<string> {
        return this.getUserById(id).pipe(
            map((user) => user?.username || 'Anonymous'),
            catchError(() => of('User Unknown'))
        );
    }
    //GET /api/User
    getAllUsers(){
        return this.http.get<UserModel[]>(this.apiUrl);
    }

    //Get /api/User/id
    getUserById(id: string) {
        return this.http.get<UserModel>(`${this.apiUrl}/${id}`);
    }

    //POST /api/User
    createUser(user: UserModel){
        return this.http.put<UserModel>(this.apiUrl, user).pipe(
            tap(() => this.usersChanged.next())
        );
    }

    //PUT /api/User/id
    updateUser(id: number, user: Partial<UserModel>){
        return this.http.put<UserModel>(`${this.apiUrl}/${id}`, user);
    }

    //DELETE /api/User/id
    deleteUser(id: number){
        return this.http.delete<void>(`${this.apiUrl}/${id}`).pipe(
            tap(() => this.usersChanged.next())
        );
    }
}