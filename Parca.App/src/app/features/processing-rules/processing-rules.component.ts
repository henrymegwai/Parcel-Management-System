import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { ApiService } from '../../core/services/api.service';
import { ProcessingRule, CreateProcessingRuleRequest, UpdateProcessingRuleRequest } from '../../core/models/processing-rule.model';

@Component({
  selector: 'app-processing-rules',
  standalone: true,
  imports: [CommonModule, FormsModule],
  template: `
    <div class="processing-rules-container">
      <div class="page-header">
        <h1>Processing Rules Management</h1>
        <button class="btn btn-primary" (click)="showCreateForm = !showCreateForm">
          {{ showCreateForm ? 'Cancel' : 'Add New Rule' }}
        </button>
      </div>

      <!-- Create Processing Rule Form -->
      <div class="card" *ngIf="showCreateForm">
        <h3>Create New Processing Rule</h3>
        <form (ngSubmit)="createProcessingRule()" #createForm="ngForm">
          <div class="form-group">
            <label class="form-label">Name</label>
            <input type="text" class="form-control" [(ngModel)]="newRule.name" name="name" required>
          </div>
          <div class="form-group">
            <label class="form-label">Description</label>
            <textarea class="form-control" [(ngModel)]="newRule.description" name="description" rows="3"></textarea>
          </div>
          <div class="form-group">
            <label class="form-label">High Value Threshold</label>
            <input type="number" class="form-control" [(ngModel)]="newRule.highValueThreshold" name="highValueThreshold" required>
          </div>
          <div class="form-group">
            <label class="form-label">
              <input type="checkbox" [(ngModel)]="newRule.isActive" name="isActive">
              Active
            </label>
          </div>
          <div class="form-actions">
            <button type="submit" class="btn btn-primary" [disabled]="!createForm.form.valid || loading">
              {{ loading ? 'Creating...' : 'Create Rule' }}
            </button>
            <button type="button" class="btn btn-secondary" (click)="showCreateForm = false">Cancel</button>
          </div>
        </form>
      </div>

      <!-- Processing Rules Table -->
      <div class="card">
        <h3>Processing Rules</h3>
        <div *ngIf="loading" class="text-center">
          <div class="spinner"></div>
        </div>
        <div *ngIf="!loading && processingRules.length === 0" class="text-center">
          <p>No processing rules found.</p>
        </div>
        <table class="table" *ngIf="!loading && processingRules.length > 0">
          <thead>
            <tr>
              <th>ID</th>
              <th>Name</th>
              <th>Description</th>
              <th>High Value Threshold</th>
              <th>Status</th>
              <th>Created</th>
              <th>Actions</th>
            </tr>
          </thead>
          <tbody>
            <tr *ngFor="let rule of processingRules">
              <td>{{ rule.id }}</td>
              <td>{{ rule.name }}</td>
              <td>{{ rule.description || 'No description' }}</td>
              <td>{{ '$' + rule.highValueThreshold }}</td>
              <td>
                <span class="badge" [class.badge-success]="rule.isActive" [class.badge-danger]="!rule.isActive">
                  {{ rule.isActive ? 'Active' : 'Inactive' }}
                </span>
              </td>
              <td>{{ formatDate(rule.createdAt) }}</td>
              <td>
                <button class="btn btn-sm btn-secondary" (click)="editRule(rule)">Edit</button>
                <button class="btn btn-sm" 
                        [class.btn-success]="!rule.isActive" 
                        [class.btn-warning]="rule.isActive"
                        (click)="toggleRuleStatus(rule)">
                  {{ rule.isActive ? 'Deactivate' : 'Activate' }}
                </button>
                <button class="btn btn-sm btn-danger" (click)="deleteRule(rule.id)">Delete</button>
              </td>
            </tr>
          </tbody>
        </table>
      </div>

      <!-- Edit Processing Rule Modal -->
      <div class="modal" *ngIf="editingRule" (click)="closeEditModal($event)">
        <div class="modal-content" (click)="$event.stopPropagation()">
          <div class="modal-header">
            <h3>Edit Processing Rule</h3>
            <button class="close-btn" (click)="closeEditModal()">&times;</button>
          </div>
          <form (ngSubmit)="updateRule()" #editForm="ngForm">
            <div class="form-group">
              <label class="form-label">Name</label>
              <input type="text" class="form-control" [(ngModel)]="editingRule.name" name="editName" required>
            </div>
            <div class="form-group">
              <label class="form-label">Description</label>
              <textarea class="form-control" [(ngModel)]="editingRule.description" name="editDescription" rows="3"></textarea>
            </div>
            <div class="form-group">
              <label class="form-label">High Value Threshold</label>
              <input type="number" class="form-control" [(ngModel)]="editingRule.highValueThreshold" name="editHighValueThreshold" required>
            </div>
            <div class="form-group">
              <label class="form-label">
                <input type="checkbox" [(ngModel)]="editingRule.isActive" name="editIsActive">
                Active
              </label>
            </div>
            <div class="form-actions">
              <button type="submit" class="btn btn-primary" [disabled]="!editForm.form.valid || loading">
                {{ loading ? 'Updating...' : 'Update Rule' }}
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
export class ProcessingRulesComponent implements OnInit {
  processingRules: ProcessingRule[] = [];
  loading = false;
  showCreateForm = false;
  editingRule: ProcessingRule | null = null;

  newRule: CreateProcessingRuleRequest = {
    name: '',
    description: '',
    highValueThreshold: 0,
    isActive: true
  };

  constructor(private apiService: ApiService) {}

  ngOnInit() {
    this.loadProcessingRules();
  }

  loadProcessingRules() {
    this.loading = true;
    this.apiService.getAllProcessingRules().subscribe({
      next: (rules) => {
        console.log('Raw processing rules response:', rules);
        this.processingRules = rules;
        console.log('Processing rules array:', this.processingRules);
        this.loading = false;
      },
      error: (error) => {
        console.error('Error loading processing rules:', error);
        this.loading = false;
      }
    });
  }

  createProcessingRule() {
    if (!this.newRule.name || !this.newRule.highValueThreshold) {
      return;
    }

    this.loading = true;
    this.apiService.createProcessingRule(this.newRule).subscribe({
      next: () => {
        this.loadProcessingRules();
        this.showCreateForm = false;
        this.newRule = { name: '', description: '', highValueThreshold: 0, isActive: true };
        this.loading = false;
      },
      error: (error) => {
        console.error('Error creating processing rule:', error);
        this.loading = false;
      }
    });
  }

  editRule(rule: ProcessingRule) {
    this.editingRule = { ...rule };
  }

  updateRule() {
    if (!this.editingRule) return;

    this.loading = true;
    const updateRequest: UpdateProcessingRuleRequest = {
      name: this.editingRule.name,
      description: this.editingRule.description,
      highValueThreshold: this.editingRule.highValueThreshold,
      isActive: this.editingRule.isActive
    };

    this.apiService.updateProcessingRule(this.editingRule.id, updateRequest).subscribe({
      next: () => {
        this.loadProcessingRules();
        this.closeEditModal();
        this.loading = false;
      },
      error: (error) => {
        console.error('Error updating processing rule:', error);
        this.loading = false;
      }
    });
  }

  deleteRule(id: number) {
    if (confirm('Are you sure you want to delete this processing rule?')) {
      this.loading = true;
      this.apiService.deleteProcessingRule(id).subscribe({
        next: () => {
          this.loadProcessingRules();
          this.loading = false;
        },
        error: (error) => {
          console.error('Error deleting processing rule:', error);
          this.loading = false;
        }
      });
    }
  }

  toggleRuleStatus(rule: ProcessingRule) {
    this.loading = true;
    const action = rule.isActive 
      ? this.apiService.deactivateProcessingRule(rule.id)
      : this.apiService.activateProcessingRule(rule.id);

    action.subscribe({
      next: () => {
        this.loadProcessingRules();
        this.loading = false;
      },
      error: (error) => {
        console.error('Error toggling rule status:', error);
        this.loading = false;
      }
    });
  }

  formatDate(dateString: string): string {
    return new Date(dateString).toLocaleDateString();
  }

  closeEditModal(event?: Event) {
    if (event && event.target !== event.currentTarget) return;
    this.editingRule = null;
  }
}

