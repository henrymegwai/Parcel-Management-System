import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { ApiService } from '../../core/services/api.service';
import { Department, DepartmentSummary, CreateDepartmentRequest, UpdateDepartmentRequest } from '../../core/models/department.model';
import { ProcessingRule } from '../../core/models/processing-rule.model';

@Component({
  selector: 'app-departments',
  standalone: true,
  imports: [CommonModule, FormsModule],
  template: `
    <div class="departments-container">
      <div class="page-header">
        <h1>Department Management</h1>
        <button class="btn btn-primary" (click)="showCreateForm = !showCreateForm">
          {{ showCreateForm ? 'Cancel' : 'Add New Department' }}
        </button>
      </div>

      <!-- Create Department Form -->
      <div class="card" *ngIf="showCreateForm">
        <h3>Create New Department</h3>
        <form (ngSubmit)="createDepartment()" #createForm="ngForm">
          <div class="form-group">
            <label class="form-label">Name</label>
            <input type="text" class="form-control" [(ngModel)]="newDepartment.name" name="name" required>
          </div>
          <div class="form-group">
            <label class="form-label">Min Weight</label>
            <input type="number" class="form-control" [(ngModel)]="newDepartment.minWeight" name="minWeight" required>
          </div>
          <div class="form-group">
            <label class="form-label">Max Weight</label>
            <input type="number" class="form-control" [(ngModel)]="newDepartment.maxWeight" name="maxWeight" required>
          </div>
          <div class="form-group">
            <label class="form-label">Processing Rule</label>
            <select class="form-control" [(ngModel)]="newDepartment.processingRuleId" name="processingRuleId">
              <option value="">Select Processing Rule</option>
              <option *ngFor="let rule of processingRules" [value]="rule.id">{{ rule.name }}</option>
            </select>
          </div>
          <div class="form-actions">
            <button type="submit" class="btn btn-primary" [disabled]="!createForm.form.valid || loading">
              {{ loading ? 'Creating...' : 'Create Department' }}
            </button>
            <button type="button" class="btn btn-secondary" (click)="showCreateForm = false">Cancel</button>
          </div>
        </form>
      </div>

      <!-- Department Summary -->
      <div class="card" *ngIf="departmentSummary">
        <h3>Department Summary</h3>
        <div class="summary-stats">
          <div class="stat-item">
            <span class="stat-number">{{ departmentSummary.totalDepartments }}</span>
            <span class="stat-label">Total Departments</span>
          </div>
          <div class="stat-item">
            <span class="stat-number">{{ departmentSummary.activeDepartments }}</span>
            <span class="stat-label">Active</span>
          </div>
          <div class="stat-item">
            <span class="stat-number">{{ departmentSummary.inactiveDepartments }}</span>
            <span class="stat-label">Inactive</span>
          </div>
        </div>
      </div>

      <!-- Departments Table -->
      <div class="card">
        <h3>Departments</h3>
        <div *ngIf="loading" class="text-center">
          <div class="spinner"></div>
        </div>
        <div *ngIf="!loading && departments.length === 0" class="text-center">
          <p>No departments found.</p>
        </div>
        <table class="table" *ngIf="!loading && departments.length > 0">
          <thead>
            <tr>
              <th>ID</th>
              <th>Name</th>
              <th>Weight Range</th>
              <th>Processing Rule</th>
              <th>Status</th>
              <th>Actions</th>
            </tr>
          </thead>
          <tbody>
            <tr *ngFor="let department of departments">
              <td>{{ department.id }}</td>
              <td>{{ department.name }}</td>
              <td>{{ department.minWeight }} - {{ department.maxWeight }} kg</td>
              <td>{{ getProcessingRuleName(department.processingRuleId) }}</td>
              <td>
                <span class="badge" [class.badge-success]="department.isActive" [class.badge-danger]="!department.isActive">
                  {{ department.isActive ? 'Active' : 'Inactive' }}
                </span>
              </td>
              <td>
                <button class="btn btn-sm btn-secondary" (click)="editDepartment(department)">Edit</button>
                <button class="btn btn-sm" 
                        [class.btn-success]="!department.isActive" 
                        [class.btn-warning]="department.isActive"
                        (click)="toggleDepartmentStatus(department)">
                  {{ department.isActive ? 'Deactivate' : 'Activate' }}
                </button>
                <button class="btn btn-sm btn-danger" (click)="deleteDepartment(department.id)">Delete</button>
              </td>
            </tr>
          </tbody>
        </table>
      </div>

      <!-- Edit Department Modal -->
      <div class="modal" *ngIf="editingDepartment" (click)="closeEditModal($event)">
        <div class="modal-content" (click)="$event.stopPropagation()">
          <div class="modal-header">
            <h3>Edit Department</h3>
            <button class="close-btn" (click)="closeEditModal()">&times;</button>
          </div>
          <form (ngSubmit)="updateDepartment()" #editForm="ngForm">
            <div class="form-group">
              <label class="form-label">Name</label>
              <input type="text" class="form-control" [(ngModel)]="editingDepartment.name" name="editName" required>
            </div>
            <div class="form-group">
              <label class="form-label">Min Weight</label>
              <input type="number" class="form-control" [(ngModel)]="editingDepartment.minWeight" name="editMinWeight" required>
            </div>
            <div class="form-group">
              <label class="form-label">Max Weight</label>
              <input type="number" class="form-control" [(ngModel)]="editingDepartment.maxWeight" name="editMaxWeight" required>
            </div>
            <div class="form-group">
              <label class="form-label">Processing Rule</label>
              <select class="form-control" [(ngModel)]="editingDepartment.processingRuleId" name="editProcessingRuleId">
                <option value="">Select Processing Rule</option>
                <option *ngFor="let rule of processingRules" [value]="rule.id">{{ rule.name }}</option>
              </select>
            </div>
            <div class="form-group">
              <label class="form-label">
                <input type="checkbox" [(ngModel)]="editingDepartment.isActive" name="editIsActive">
                Active
              </label>
            </div>
            <div class="form-actions">
              <button type="submit" class="btn btn-primary" [disabled]="!editForm.form.valid || loading">
                {{ loading ? 'Updating...' : 'Update Department' }}
              </button>
              <button type="button" class="btn btn-secondary" (click)="closeEditModal()">Cancel</button>
            </div>
          </form>
        </div>
      </div>
    </div>
  `,
  styles: [`
    .page-header {
      display: flex;
      justify-content: space-between;
      align-items: center;
      margin-bottom: 2rem;
    }

    .summary-stats {
      display: flex;
      gap: 2rem;
      margin-top: 1rem;
    }

    .stat-item {
      text-align: center;
    }

    .stat-number {
      display: block;
      font-size: 2rem;
      font-weight: bold;
      color: #007bff;
    }

    .stat-label {
      font-size: 0.9rem;
      color: #666;
    }

    .form-actions {
      display: flex;
      gap: 1rem;
      margin-top: 1rem;
    }

    .btn-sm {
      padding: 0.25rem 0.5rem;
      font-size: 0.8rem;
      margin-right: 0.25rem;
    }

    .badge {
      padding: 0.25rem 0.5rem;
      border-radius: 4px;
      font-size: 0.8rem;
    }

    .badge-success {
      background-color: #28a745;
      color: white;
    }

    .badge-danger {
      background-color: #dc3545;
      color: white;
    }

    .modal {
      position: fixed;
      top: 0;
      left: 0;
      width: 100%;
      height: 100%;
      background-color: rgba(0, 0, 0, 0.5);
      display: flex;
      justify-content: center;
      align-items: center;
      z-index: 1000;
    }

    .modal-content {
      background: white;
      padding: 2rem;
      border-radius: 8px;
      max-width: 500px;
      width: 90%;
      max-height: 90vh;
      overflow-y: auto;
    }

    .modal-header {
      display: flex;
      justify-content: space-between;
      align-items: center;
      margin-bottom: 1rem;
    }

    .close-btn {
      background: none;
      border: none;
      font-size: 1.5rem;
      cursor: pointer;
    }
  `]
})
export class DepartmentsComponent implements OnInit {
  departments: Department[] = [];
  departmentSummary: DepartmentSummary | null = null;
  processingRules: ProcessingRule[] = [];
  loading = false;
  showCreateForm = false;
  editingDepartment: Department | null = null;

  newDepartment: CreateDepartmentRequest = {
    name: '',
    minWeight: 0,
    maxWeight: 0,
    processingRuleId: undefined
  };

  constructor(private apiService: ApiService) {}

  ngOnInit() {
    this.loadDepartments();
    this.loadProcessingRules();
  }

  loadDepartments() {
    this.loading = true;
    this.apiService.getAllDepartments().subscribe({
      next: (summary: DepartmentSummary) => {
        console.log('Raw API response:', summary);
        this.departmentSummary = summary;
        this.departments = summary.departments;
        console.log('Departments array:', this.departments);
        this.loading = false;
      },
      error: (error: any) => {
        console.error('Error loading departments:', error);
        this.loading = false;
      }
    });
  }

  loadProcessingRules() {
    this.apiService.getActiveProcessingRules().subscribe({
      next: (rules: ProcessingRule[]) => {
        this.processingRules = rules;
      },
      error: (error: any) => {
        console.error('Error loading processing rules:', error);
      }
    });
  }

  createDepartment() {
    if (!this.newDepartment.name || !this.newDepartment.minWeight || !this.newDepartment.maxWeight) {
      return;
    }

    this.loading = true;
    this.apiService.createDepartment(this.newDepartment).subscribe({
      next: (department: Department) => {
        this.loadDepartments();
        this.showCreateForm = false;
        this.newDepartment = { name: '', minWeight: 0, maxWeight: 0, processingRuleId: undefined };
        this.loading = false;
      },
      error: (error: any) => {
        console.error('Error creating department:', error);
        this.loading = false;
      }
    });
  }

  editDepartment(department: Department) {
    this.editingDepartment = { ...department };
  }

  updateDepartment() {
    if (!this.editingDepartment) return;

    this.loading = true;
    const updateRequest: UpdateDepartmentRequest = {
      name: this.editingDepartment.name,
      minWeight: this.editingDepartment.minWeight,
      maxWeight: this.editingDepartment.maxWeight,
      processingRuleId: this.editingDepartment.processingRuleId,
      isActive: this.editingDepartment.isActive
    };

    this.apiService.updateDepartment(this.editingDepartment.id, updateRequest).subscribe({
      next: (department: Department) => {
        this.loadDepartments();
        this.closeEditModal();
        this.loading = false;
      },
      error: (error: any) => {
        console.error('Error updating department:', error);
        this.loading = false;
      }
    });
  }

  deleteDepartment(id: number) {
    if (confirm('Are you sure you want to delete this department?')) {
      this.loading = true;
      this.apiService.deleteDepartment(id).subscribe({
        next: (result: any) => {
          this.loadDepartments();
          this.loading = false;
        },
        error: (error: any) => {
          console.error('Error deleting department:', error);
          this.loading = false;
        }
      });
    }
  }

  toggleDepartmentStatus(department: Department) {
    this.loading = true;
    const action = department.isActive 
      ? this.apiService.deactivateDepartment(department.id)
      : this.apiService.activateDepartment(department.id);

    action.subscribe({
      next: (result: any) => {
        this.loadDepartments();
        this.loading = false;
      },
      error: (error: any) => {
        console.error('Error toggling department status:', error);
        this.loading = false;
      }
    });
  }

  getProcessingRuleName(ruleId?: number): string {
    if (!ruleId) return 'None';
    const rule = this.processingRules.find(r => r.id === ruleId);
    return rule ? rule.name : 'Unknown';
  }

  closeEditModal(event?: Event) {
    if (event && event.target !== event.currentTarget) return;
    this.editingDepartment = null;
  }
}

