import { Routes } from '@angular/router';
import { LandingComponent } from './landing/landing';
import { AboutUs } from './about-us/about-us';
import { DashboardComponent } from './dashboard/dashboard';
import { TipsComponent } from './tips/tips';

export const routes: Routes = [
  { path: '', component: LandingComponent },
  { path: 'about', component: AboutUs },
  { path: 'dashboard', component: DashboardComponent },
   { path: 'tips', component: TipsComponent },
  { path: '**', redirectTo: '' },
];