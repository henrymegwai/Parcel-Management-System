import { Component } from '@angular/core';
import { RouterLink } from '@angular/router';
import { CommonModule } from '@angular/common';

@Component({
  selector: 'app-home',
  standalone: true,
  imports: [CommonModule, RouterLink],
  template: `
    <div class="home-container">
      <div class="hero-section">
        <h1>Welcome to Parca Management System</h1>
        <p class="lead">Manage departments, processing rules, and parcel processing efficiently</p>
      </div>

      <div class="features-grid">
        <div class="feature-card">
          <div class="card">
            <h3>Department Management</h3>
            <p>Create, update, and manage departments with weight ranges and processing rules.</p>
            <a routerLink="/departments" class="btn btn-primary">Manage Departments</a>
          </div>
        </div>

        <div class="feature-card">
          <div class="card">
            <h3>Processing Rules</h3>
            <p>Configure processing rules with high-value thresholds and activation status.</p>
            <a routerLink="/processing-rules" class="btn btn-primary">Manage Rules</a>
          </div>
        </div>

        <div class="feature-card">
          <div class="card">
            <h3>Parcel Processing</h3>
            <p>Upload XML files and process parcels according to configured rules and departments.</p>
            <a routerLink="/parcel-processing" class="btn btn-primary">Process Parcels</a>
          </div>
        </div>
      </div>
    </div>
  `,
  styles: [`
    .home-container {
      max-width: 1200px;
      margin: 0 auto;
    }

    .hero-section {
      text-align: center;
      margin-bottom: 3rem;
      padding: 2rem 0;
    }

    .hero-section h1 {
      font-size: 2.5rem;
      margin-bottom: 1rem;
      color: #333;
    }

    .lead {
      font-size: 1.2rem;
      color: #666;
      margin-bottom: 0;
    }

    .features-grid {
      display: grid;
      grid-template-columns: repeat(auto-fit, minmax(300px, 1fr));
      gap: 2rem;
      margin-top: 2rem;
    }

    .feature-card .card {
      text-align: center;
      height: 100%;
      display: flex;
      flex-direction: column;
      justify-content: space-between;
    }

    .feature-card h3 {
      color: #007bff;
      margin-bottom: 1rem;
    }

    .feature-card p {
      color: #666;
      margin-bottom: 1.5rem;
      flex-grow: 1;
    }
  `]
})
export class HomeComponent {}

