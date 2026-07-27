import { HttpClient } from "@angular/common/http";
import { Programm } from "../models/programm.dto";
import { Injectable } from "@angular/core";
    
@Injectable()
export class ProgrammService {

    baseUrl = "http://localhost:5097/api/programm";

    constructor(private http: HttpClient) {}
  
    public getProgramms(search?: string) {
        return this.http.get<Programm[]>(`${this.baseUrl}/GetProgramms/${search ? search : ''}`);
    }

    public deleteProgramm(id: number) {
        return this.http.delete<boolean>(`${this.baseUrl}/DeleteProgramm/${id}`);
    }

    public addProgramm(dto: Programm) {
        return this.http.post<boolean>(`${this.baseUrl}/AddProgramm`, dto);
    }

    public updateProgramm(dto: Programm) {
        return this.http.put<boolean>(`${this.baseUrl}/UpdateProgramm`, dto);
    }
}