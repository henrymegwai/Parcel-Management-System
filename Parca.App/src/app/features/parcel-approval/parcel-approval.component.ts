import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { ApiService } from '../../core/services/api.service';
import { PendingApproval, ApproveParcelRequest } from '../../core/models/parcel-approval.model';

@Component({
  selector: 'app-parcel-approval',
  standalone: true,
  imports: [CommonModule, FormsModule],
  template: `
    <div class="parcel-approval-container">
      <div class="page-header">
        <h1>Parcel Approval Management</h1>
        <button class="btn btn-primary" (click)="loadPendingApprovals()" [disabled]="loading">
          {{ loading ? 'Loading...' : 'Refresh' }}
        </button>
      </div>

      <!-- Error Display -->
      <div class="alert alert-danger" *ngIf="errorMessage">
        <div class="alert-content">
          <strong>⚠️ Error:</strong> 
          <div class="error-message">{{ errorMessage }}</div>
        </div>
      </div>

      <!-- Success Message -->
      <div class="alert alert-success" *ngIf="successMessage">
        <div class="alert-content">
          <strong>✅ Success:</strong> {{ successMessage }}
        </div>
      </div>

      <!-- Loading Spinner -->
      <div class="text-center" *ngIf="loading">
        <div class="spinner"></div>
        <p>Loading pending approvals...</p>
      </div>

      <!-- No Pending Approvals -->
      <div class="card" *ngIf="!loading && pendingApprovals.length === 0">
        <div class="text-center">
          <h3>No Pending Approvals</h3>
          <p>All high-value parcels have been processed.</p>
        </div>
      </div>

      <!-- Pending Approvals Table -->
      <div class="card" *ngIf="!loading && pendingApprovals.length > 0">
        <h3>Pending Approvals ({{ pendingApprovals.length }})</h3>
        <div class="table-responsive">
          <table class="table">
            <thead>
              <tr>
                <th>ContainerId</th>
                <th>ParcelId</th>
                <th>Recipient</th>
                <th>Address</th>
                <th>Weight (kg)</th>
                <th>Value ($)</th>
                <th>Department</th>
                <th>Processed At</th>
                <th>Notes</th>
                <th>Actions</th>
              </tr>
            </thead>
            <tbody>
              <tr *ngFor="let approval of pendingApprovals">
               <td *ngShow="false">{{ approval.parcelProcessingResultId }}</td>
                <td>{{ approval.containerIdString }}</td>
                <td>{{ approval.parcelId }}</td>
                <td>{{ approval.recipientName }}</td>
                <td>{{ approval.address }}</td>
                <td>{{ approval.weight }}</td>
                <td class="high-value">{{ '$' + approval.value }}</td>
                <td>{{ approval.assignedDepartment }}</td>
                <td>{{ formatDate(approval.processedAt) }}</td>
                <td>{{ approval.processingNotes }}</td>
                <td>
                  <div class="approval-actions">
                    <button class="btn btn-sm btn-success" 
                            (click)="approveParcel(approval.parcelProcessingResultId, true)"
                            [disabled]="processing">
                      Approve
                    </button>
                    <button class="btn btn-sm btn-danger" 
                            (click)="approveParcel(approval.parcelProcessingResultId, false)"
                            [disabled]="processing">
                      Reject
                    </button>
                  </div>
                </td>
              </tr>
            </tbody>
          </table>
        </div>
      </div>

      <!-- Approval Modal -->
      <div class="modal" *ngIf="showApprovalModal" (click)="closeApprovalModal($event)">
        <div class="modal-content" (click)="$event.stopPropagation()">
          <div class="modal-header">
            <h3>{{ isApproving ? 'Approve' : 'Reject' }} Parcel</h3>
            <button class="close-btn" (click)="closeApprovalModal()">&times;</button>
          </div>
          <form (ngSubmit)="submitApproval()" #approvalForm="ngForm">
            <div class="form-group">
              <label class="form-label">Approval Notes</label>
              <textarea class="form-control" 
                        [(ngModel)]="approvalNotes" 
                        name="approvalNotes" 
                        rows="3"
                        placeholder="Enter approval notes (optional)">
              </textarea>
            </div>
            <div class="form-actions">
              <button type="submit" 
                      class="btn" 
                      [class.btn-success]="isApproving" 
                      [class.btn-danger]="!isApproving"
                      [disabled]="processing">
                {{ processing ? 'Processing...' : (isApproving ? 'Approve' : 'Reject') }}
              </button>
              <button type="button" class="btn btn-secondary" (click)="closeApprovalModal()">Cancel</button>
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

    .table-responsive {
      overflow-x: auto;
    }

    .high-value {
      color: #dc3545;
      font-weight: bold;
    }

    .approval-actions {
      display: flex;
      gap: 0.5rem;
    }

    .btn-sm {
      padding: 0.25rem 0.5rem;
      font-size: 0.8rem;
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

    .form-actions {
      display: flex;
      gap: 1rem;
      margin-top: 1rem;
    }

    .alert {
      padding: 1rem;
      border-radius: 4px;
      margin-bottom: 1rem;
    }

    .alert-danger {
      background-color: #f8d7da;
      color: #721c24;
      border: 1px solid #f5c6cb;
    }

    .alert-success {
      background-color: #d4edda;
      color: #155724;
      border: 1px solid #c3e6cb;
    }

    .alert-content {
      display: flex;
      align-items: flex-start;
      gap: 0.5rem;
    }

    .error-message {
      flex: 1;
      line-height: 1.4;
    }
  `]
})
export class ParcelApprovalComponent implements OnInit {
  pendingApprovals: PendingApproval[] = [];
  loading = false;
  processing = false;
  errorMessage = '';
  successMessage = '';
  
  // Modal state
  showApprovalModal = false;
  selectedParcelId: number | null = null;
  isApproving = true;
  approvalNotes = '';

  constructor(private apiService: ApiService) {}

  ngOnInit() {
    this.loadPendingApprovals();
  }

  loadPendingApprovals() {
    this.loading = true;
    this.errorMessage = '';
    this.successMessage = '';

    this.apiService.getPendingApprovals().subscribe({
      next: (approvals) => {
        this.pendingApprovals = approvals;
        this.loading = false;
      },
      error: (error) => {
        console.error('Error loading pending approvals:', error);
        this.loading = false;
        this.errorMessage = error.message || 'Failed to load pending approvals';
      }
    });
  }

  approveParcel(parcelProcessingResultId: number, isApproved: boolean) {
    this.selectedParcelId = parcelProcessingResultId;
    this.isApproving = isApproved;
    this.approvalNotes = '';
    this.showApprovalModal = true;
  }

  submitApproval() {
    if (!this.selectedParcelId) return;

    this.processing = true;
    this.errorMessage = '';
    this.successMessage = '';

    const request: ApproveParcelRequest = {
      parcelProcessingResultId: this.selectedParcelId,
      approvalNotes: this.approvalNotes,
      isApproved: this.isApproving
    };

    this.apiService.approveParcel(request).subscribe({
      next: (response) => {
        this.processing = false;
        this.showApprovalModal = false;
        
        if (response.success) {
          const action = this.isApproving ? 'approved' : 'rejected';
          this.successMessage = `Parcel ${action} successfully`;
          this.loadPendingApprovals(); // Refresh the list
        } else {
          this.errorMessage = response.message || 'Failed to process approval';
        }
      },
      error: (error) => {
        console.error('Error processing approval:', error);
        this.processing = false;
        this.showApprovalModal = false;
        this.errorMessage = error.message || 'Failed to process approval';
      }
    });
  }

  closeApprovalModal(event?: Event) {
    if (event) {
      event.stopPropagation();
    }
    this.showApprovalModal = false;
    this.selectedParcelId = null;
    this.approvalNotes = '';
  }

  formatDate(dateString: string): string {
    return new Date(dateString).toLocaleString();
  }
}
