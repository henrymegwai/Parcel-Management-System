import { Routes } from '@angular/router';
import { HomeComponent } from './features/home/home.component';
import { DepartmentsComponent } from './features/departments/departments.component';
import { ProcessingRulesComponent } from './features/processing-rules/processing-rules.component';
import { ParcelProcessingComponent } from './features/parcel-processing/parcel-processing.component';
import { ParcelApprovalComponent } from './features/parcel-approval/parcel-approval.component';
import { ParcelResultsComponent } from './features/parcel-results/parcel-results.component';

export const routes: Routes = [
  { path: '', redirectTo: '/home', pathMatch: 'full' },
  { path: 'home', component: HomeComponent },
  { path: 'departments', component: DepartmentsComponent },
  { path: 'processing-rules', component: ProcessingRulesComponent },
  { path: 'parcel-processing', component: ParcelProcessingComponent },
  { path: 'parcel-approval', component: ParcelApprovalComponent },
  { path: 'parcel-results', component: ParcelResultsComponent },
  { path: '**', redirectTo: '/home' }
];

