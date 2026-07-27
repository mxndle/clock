import { bootstrapApplication } from "@angular/platform-browser";
import { AppComponent } from "./app/app.component";
bootstrapApplication(AppComponent).catch(e => console.error(e));
import {appConfig} from "./app/app.config";
bootstrapApplication(AppComponent, appConfig);
