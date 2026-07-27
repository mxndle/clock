import { HttpClient } from "@angular/common/http";
import { ChangeDetectionStrategy, ChangeDetectorRef, Component, OnInit } from "@angular/core";
import { FormsModule }   from "@angular/forms";
import { UserService } from "./services/user.service";
import { User } from "./models/user.dto";
import { RouterOutlet } from "@angular/router";
      
@Component({
    selector: "my-app",
    imports: [RouterOutlet],
    templateUrl: "app.component.html"
})
export class AppComponent { 
    
}