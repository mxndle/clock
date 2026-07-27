import { HttpClient } from "@angular/common/http";
import { User } from "../models/user.dto";
import { Injectable } from "@angular/core";
    
@Injectable()
export class UserService {

    baseUrl = "http://localhost:5097/api/user";

    constructor(private http: HttpClient) {}
  
    public getUsers(search?: string) {
        return this.http.get<User[]>(`${this.baseUrl}/GetUsers/${search ? search : ''}`);
    }

    public deleteUser(id: number) {
        return this.http.delete<boolean>(`${this.baseUrl}/DeleteUser/${id}`);
    }

    public addUser(dto: User) {
        return this.http.post<boolean>(`${this.baseUrl}/AddUser`, dto);
    }

    public updateUser(dto: User) {
        return this.http.put<boolean>(`${this.baseUrl}/UpdateUser`, dto);
    }
}