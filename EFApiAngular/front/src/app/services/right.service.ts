import { HttpClient } from "@angular/common/http";
import { Right } from "../models/right.dto";
import { Injectable } from "@angular/core";

@Injectable()
export class RightService {

    baseUrl = "http://localhost:5097/api/right";

    constructor(private http: HttpClient) {}
  
    public getRights(idUser?: number, idProgramm?: number) {
        return this.http.get<Right[]>(`${this.baseUrl}/GetRights/${(idProgramm || idUser) ? (idProgramm || idUser) : ''}`);
    }

}