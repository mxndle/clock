import { provideRouter, Routes } from "@angular/router";
import { ApplicationConfig } from "@angular/core";
 
// компоненты, которые сопоставляются с маршрутами

import { UserComponent } from "./components/user/user.component";
import { HomeComponent } from "./components/home/home.component";
import { ProgrammComponent } from "./components/programm/programm.component";
 
// определение маршрутов
const appRoutes: Routes =[
    { path: "", component: HomeComponent},
    { path: "user", component: UserComponent},
    { path: "programm", component: ProgrammComponent}
];
 
export const appConfig: ApplicationConfig = {
  providers: [provideRouter(appRoutes)]
};