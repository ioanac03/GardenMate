import { Routes } from '@angular/router';
import { LandingComponent } from './landing/landing';
import { AboutUs } from './about-us/about-us';
import { DashboardComponent } from './dashboard/dashboard';
import { TipsComponent } from './tips/tips';
import { CreateTip } from './create-tip/create-tip';
import { MyAccountComponent } from './my-account/my-account';
import { Register } from './register/register';
import { TipDetailsComponent } from './tip-details/tip-details';

export const routes: Routes = [
  { path: '', component: LandingComponent },
  { path: 'about', component: AboutUs },
  { path: 'dashboard', component: DashboardComponent },
  { path: 'tips', component: TipsComponent },
  { path: 'tips/:id', component: TipDetailsComponent },
  { path: 'create-tip', component:CreateTip},
  { path: 'my-account', component: MyAccountComponent },
  { path: 'register', component: Register },
  { path: '**', redirectTo: '' },
];