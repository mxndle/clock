
import { RouterLink } from "@angular/router";
import { Right } from "../../models/right.dto";
import { ChangeDetectionStrategy, ChangeDetectorRef, Component, OnInit } from "@angular/core";
import { RightService } from "../../services/right.service";
import { FormsModule }  from "@angular/forms";
import { UserService } from "../../services/user.service";
import { ProgrammService } from "../../services/programm.service";
import { User } from "../../models/user.dto";
import { Programm } from "../../models/programm.dto";
  
@Component({
    selector: "home-app",
    imports: [FormsModule,RouterLink],
    templateUrl: "home.component.html",
    providers: [RightService, UserService, ProgrammService]
    
})
export class HomeComponent implements OnInit {

    text: string = "";
    id: number = 0;
    search: string = "";
    backendMessage = 'Loading message from backend...';
    rights?: Right[] = [];
    users?: User[] = [];
    programms?: Programm[] = [];

    constructor(private rightService: RightService, 
        private userService: UserService, 
        private programmService: ProgrammService, 
        private cdr: ChangeDetectorRef) {}

    async ngOnInit() {
        this.users = await this.userService.getUsers().toPromise();
        this.programms = await this.programmService.getProgramms().toPromise();
        this.rights = await this.rightService.getRights().toPromise();
        this.refresh();
    }
      
    refresh() {
        this.rightService.getRights(this.id).subscribe({
            next: (response) => {
              this.rights = response;
              this.rights.forEach(a => {
                a.nameUser = this.users?.find(b => b.id === a.idUser)?.name;
                a.nameProgramm = this.programms?.find(b => b.id === a.idProgramm)?.name;                
              });
              this.cdr.detectChanges();
            },
            error: (err) => this.backendMessage = 'Could not connect to C# backend.'
          });
    }
    getRights(){
        this.refresh();
    }

 }