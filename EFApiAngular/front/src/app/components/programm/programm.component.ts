import { ChangeDetectionStrategy, ChangeDetectorRef, Component, OnInit } from "@angular/core";
import { FormsModule }   from "@angular/forms";
import { RouterLink } from "@angular/router";
import { Programm } from "../../models/programm.dto";
import { ProgrammService } from "../../services/programm.service";
  
@Component({
    selector: "programm-app",
    imports: [FormsModule,RouterLink],
    templateUrl: "programm.component.html",
    changeDetection: ChangeDetectionStrategy.OnPush,
    providers: [ProgrammService],
})
export class ProgrammComponent { 

    text: string = "";
    search: string = "";
    backendMessage = 'Loading message from backend...';
    items2: Programm[] = [];

    constructor(private programmService: ProgrammService, private cdr: ChangeDetectorRef) {}

    ngOnInit() {
        this.refresh();
    }
      
    refresh() {
        this.programmService.getProgramms(this.search).subscribe({
            next: (response) => {
              this.items2 = response;
              console.error(response);
              this.cdr.detectChanges();
            },
            error: (err) => this.backendMessage = 'Could not connect to C# backend.'
          });
    }
    
    add() {
        this.programmService.addProgramm({ name: this.text } as Programm).subscribe({
            next: (response) => {
              if (response) {
                this.refresh();
                this.cdr.detectChanges();
              }
            },
            error: (err) => this.backendMessage = 'Could not connect to C# backend.'
          });
    }

    delete(id: number): void {
        this.programmService.deleteProgramm(id).subscribe({
            next: (response) => {
              if (response) {
                this.refresh();
                this.cdr.detectChanges();
              }
            },
            error: (err) => this.backendMessage = 'Could not connect to C# backend.'
          });
    }
    get(): void {
        this.refresh();
    }
    save(item: Programm){
        this.programmService.updateProgramm(item).subscribe({
            next: (response) => {
              if (response) {
                this.refresh();
                this.cdr.detectChanges();
              }
            },
            error: (err) => this.backendMessage = 'Could not connect to C# backend.'
          });
    }
    
}
