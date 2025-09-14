import { Component } from '@angular/core';
import { RouterLink, RouterLinkActive } from '@angular/router';
import { CommonModule } from '@angular/common';

@Component({
  selector: 'app-navbar',
  standalone: true,
  imports: [CommonModule, RouterLink, RouterLinkActive],
  template: `
    <nav class="navbar">
      <div class="container">
        <div style="display: flex; justify-content: space-between; align-items: center;">
          <a routerLink="/home" class="navbar-brand">Parca Management System</a>
          <ul class="navbar-nav">
            <!--<li>
              <a routerLink="/home" routerLinkActive="active" [routerLinkActiveOptions]="{exact: true}">
                Home
              </a>
            </li>-->
            <li>
              <a routerLink="/departments" routerLinkActive="active">
                Departments
              </a>
            </li>
            <li>
              <a routerLink="/processing-rules" routerLinkActive="active">
                Processing Rules
              </a>
            </li>
            <li>
              <a routerLink="/parcel-processing" routerLinkActive="active">
                Parcel Processing
              </a>
            </li>
            <li>
              <a routerLink="/parcel-approval" routerLinkActive="active">
                Parcel Approval
              </a>
            </li>
            <li>
              <a routerLink="/parcel-results" routerLinkActive="active">
                Parcel Results
              </a>
            </li>
          </ul>
        </div>
      </div>
    </nav>
  `,
  styles: []
})
export class NavbarComponent {}

