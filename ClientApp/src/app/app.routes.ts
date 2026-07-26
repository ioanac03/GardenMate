import { Routes } from '@angular/router';
import { LandingComponent } from './landing/landing';
import { AboutUs } from './about-us/about-us';
import { DashboardComponent } from './dashboard/dashboard';
import { TipsComponent } from './tips/tips';
import { CreateTip } from './create-tip/create-tip';
import { MyAccountComponent } from './my-account/my-account';
import { Register } from './register/register';
import { Community } from './community/community';
import { TipDetailsComponent } from './tip-details/tip-details';
import { authGuard } from './guards/auth.guard';
import { WelcomeComponent } from './welcome-page/welcome-page';
import { ContactComponent } from './contact-us/contact-us';
import { PlantDetailsComponent } from './plant-details/plant-details';
import { AdminDashboardComponent } from './admin-dashboard/admin-dashboard';
import { adminGuard } from './guards/admin.guard';

export const routes: Routes = [
  { path: '', component: LandingComponent },
  { path: 'login', component: LandingComponent },
  { path: 'about', component: AboutUs },
  { path: 'dashboard', component: DashboardComponent,canActivate: [authGuard] },
  { path: 'tips', component: TipsComponent,canActivate: [authGuard] },
  { path: 'tips/:id', component: TipDetailsComponent },
  { path: 'create-tip', component:CreateTip,canActivate: [authGuard] },
  { path: 'my-account', component: MyAccountComponent,canActivate: [authGuard] },
  {path: 'plant/:id', component:PlantDetailsComponent, canActivate: [authGuard]},
  { path: 'register', component: Register },
  {path: 'community', component: Community, canActivate: [authGuard]},
  {path: 'welcome-page', component: WelcomeComponent},
  {path: 'contact-us', component: ContactComponent},
  {path: 'admin-dashboard', component: AdminDashboardComponent, canActivate: [authGuard, adminGuard]},
  { path: '**', redirectTo: '' },
];