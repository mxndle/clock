import { ChangeDetectionStrategy, ChangeDetectorRef, Component, OnInit } from "@angular/core";
import { FormsModule }   from "@angular/forms";
import { UserService } from "../../services/user.service";
import { User } from "../../models/user.dto";
import { RouterLink } from "@angular/router";
      
@Component({
    selector: "my-user",
    imports: [FormsModule,RouterLink],
    templateUrl: "user.component.html",
    providers: [UserService],
    changeDetection: ChangeDetectionStrategy.OnPush
})
export class UserComponent implements OnInit { 
    text: string = "";
    search: string = "";
    backendMessage = 'Loading message from backend...';
    items2: User[] = [];

    constructor(private userService: UserService, private cdr: ChangeDetectorRef) {}

    ngOnInit() {
        this.refresh();
    }
      
    refresh() {
        this.userService.getUsers(this.search).subscribe({
            next: (response) => {
              this.items2 = response;
              console.error(response);
              this.cdr.detectChanges();
            },
            error: (err) => this.backendMessage = 'Could not connect to C# backend.'
          });
    }
    
    add() {
        this.userService.addUser({ name: this.text } as User).subscribe({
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
        this.userService.deleteUser(id).subscribe({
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
    save(item: User){
        this.userService.updateUser(item).subscribe({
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