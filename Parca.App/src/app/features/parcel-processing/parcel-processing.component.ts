import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { ApiService } from '../../core/services/api.service';
import { ProcessingRule } from '../../core/models/processing-rule.model';
import { ProcessContainerResponse, ParcelProcessingResult } from '../../core/models/parcel-processing.model';

@Component({
  selector: 'app-parcel-processing',
  standalone: true,
  imports: [CommonModule, FormsModule],
  template: `
    <div class="parcel-processing-container">
      <div class="page-header">
        <h1>Parcel Processing</h1>
      </div>

      <!-- File Upload Section -->
      <div class="card">
        <h3>Process Container from XML File</h3>
        <form (ngSubmit)="processContainer()" #uploadForm="ngForm" enctype="multipart/form-data">
          <div class="form-group">
            <label class="form-label">XML File</label>
            <input type="file" 
                   class="form-control" 
                   accept=".xml" 
                   (change)="onFileSelected($event)" 
                   required>
            <small class="form-text">Select an XML file containing container data</small>
          </div>
          <div class="form-group">
            <label class="form-label">Processing Rule</label>
            <select class="form-control" [(ngModel)]="selectedProcessingRuleId" name="processingRule" required>
              <option [value]="null">Select Processing Rule</option>
              <option *ngFor="let rule of processingRules" [value]="rule.id">{{ rule.name }}</option>
            </select>
          </div>
          <div class="form-actions">
            <button type="submit" 
                    class="btn btn-primary" 
                    [disabled]="!selectedFile || !selectedProcessingRuleId || processing">
              {{ processing ? 'Processing...' : 'Process Container' }}
            </button>
            <button type="button" class="btn btn-secondary" (click)="resetForm()">Reset</button>
          </div>
        </form>
      </div>

      <!-- Processing Results -->
      <div class="card" *ngIf="processingResult">
        <h3>Processing Results</h3>
        <div class="result-summary">
          <div class="summary-item">
            <span class="summary-label">Container ID:</span>
            <span class="summary-value">{{ processingResult.containerId }}</span>
          </div>
          <div class="summary-item">
            <span class="summary-label">Total Parcels:</span>
            <span class="summary-value">{{ processingResult.summary.totalParcels }}</span>
          </div>
          <div class="summary-item">
            <span class="summary-label">Mail Department:</span>
            <span class="summary-value success">{{ processingResult.summary.mailDepartmentCount }}</span>
          </div>
          <div class="summary-item">
            <span class="summary-label">Regular Department:</span>
            <span class="summary-value">{{ processingResult.summary.regularDepartmentCount }}</span>
          </div>
          <div class="summary-item">
            <span class="summary-label">Heavy Department:</span>
            <span class="summary-value">{{ processingResult.summary.heavyDepartmentCount }}</span>
          </div>
          <div class="summary-item">
            <span class="summary-label">Insurance Required:</span>
            <span class="summary-value danger">{{ processingResult.summary.insuranceApprovalRequiredCount }}</span>
          </div>
          <div class="summary-item">
            <span class="summary-label">Total Value:</span>
            <span class="summary-value">{{ '$' + processingResult.summary.totalValue }}</span>
          </div>
          <div class="summary-item">
            <span class="summary-label">Total Weight:</span>
            <span class="summary-value">{{ processingResult.summary.totalWeight }} kg</span>
          </div>
          <div class="summary-item">
            <span class="summary-label">Shipping Date:</span>
            <span class="summary-value">{{ formatDate(processingResult.shippingDate) }}</span>
          </div>
        </div>

        <!-- Parcel Results Table -->
        <div class="results-table" *ngIf="processingResult.processingResults.length > 0">
          <h4>Parcel Details</h4>
          <div class="table-responsive">
            <table class="table">
              <thead>
                <tr>
                  <th>Parcel ID</th>
                  <th>Recipient</th>
                  <th>Address</th>
                  <th>Weight (kg)</th>
                  <th>Value ($)</th>
                  <th>Department</th>
                  <th>Insurance Required</th>
                  <th>Status</th>
                  <th>Notes</th>
                </tr>
              </thead>
              <tbody>
                <tr *ngFor="let result of processingResult.processingResults">
                  <td>{{ result.parcelId }}</td>
                  <td>{{ result.recipientName || 'N/A' }}</td>
                  <td>{{ result.address || 'N/A' }}</td>
                  <td>{{ result.weight }}</td>
                  <td>{{ '$' + result.value }}</td>
                  <td>{{ result.assignedDepartment || 'N/A' }}</td>
                  <td>
                    <span class="badge" [class.badge-warning]="result.requiresInsuranceApproval" [class.badge-secondary]="!result.requiresInsuranceApproval">
                      {{ result.requiresInsuranceApproval ? 'Yes' : 'No' }}
                    </span>
                  </td>
                  <td>
                    <span class="badge" 
                          [class.badge-success]="result.status === 'Assigned' || result.status === 'Approved'"
                          [class.badge-warning]="result.status === 'PendingForApproval'"
                          [class.badge-danger]="result.status === 'Rejected' || result.status === 'Failed'">
                      {{ getStatusDisplayText(result.status) }}
                    </span>
                  </td>
                  <td>{{ result.processingNotes || (result.errorMessage || 'N/A') }}</td>
                </tr>
              </tbody>
            </table>
          </div>
        </div>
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
      <div class="text-center" *ngIf="processing">
        <div class="spinner"></div>
        <p>Processing container, please wait...</p>
      </div>
    </div>
  `,
  styles: [`
    .page-header {
      margin-bottom: 2rem;
    }

    .form-actions {
      display: flex;
      gap: 1rem;
      margin-top: 1rem;
    }

    .form-text {
      color: #666;
      font-size: 0.875rem;
    }

    .result-summary {
      display: grid;
      grid-template-columns: repeat(auto-fit, minmax(200px, 1fr));
      gap: 1rem;
      margin-bottom: 2rem;
      padding: 1rem;
      background-color: #f8f9fa;
      border-radius: 4px;
    }

    .summary-item {
      display: flex;
      flex-direction: column;
    }

    .summary-label {
      font-weight: 600;
      color: #666;
      font-size: 0.9rem;
    }

    .summary-value {
      font-size: 1.1rem;
      font-weight: bold;
      color: #333;
    }

    .summary-value.success {
      color: #28a745;
    }

    .summary-value.danger {
      color: #dc3545;
    }

    .results-table {
      margin-top: 2rem;
    }

    .table-responsive {
      overflow-x: auto;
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

    .badge-warning {
      background-color: #ffc107;
      color: #212529;
    }

    .badge-danger {
      background-color: #dc3545;
      color: white;
    }

    .badge-secondary {
      background-color: #6c757d;
      color: white;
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
export class ParcelProcessingComponent implements OnInit {
  processingRules: ProcessingRule[] = [];
  selectedFile: File | null = null;
  selectedProcessingRuleId: number | null = null;
  processing = false;
  processingResult: ProcessContainerResponse | null = null;
  errorMessage = '';
  successMessage = '';

  constructor(private apiService: ApiService) {}

  ngOnInit() {
    this.loadProcessingRules();
  }

  loadProcessingRules() {
    this.apiService.getProcessingRules().subscribe({
      next: (rules: ProcessingRule[]) => {
        this.processingRules = rules;
        this.errorMessage = ''; // Clear any previous errors
      },
      error: (error: any) => {
        console.error('Error loading processing rules:', error);
        this.errorMessage = error.message || 'Failed to load processing rules';
      }
    });
  }

  onFileSelected(event: any) {
    const file = event.target.files[0];
    if (file && file.type === 'text/xml' || file.name.endsWith('.xml')) {
      this.selectedFile = file;
      this.errorMessage = '';
    } else {
      this.errorMessage = 'Please select a valid XML file';
      this.selectedFile = null;
    }
  }

  processContainer() {
    if (!this.selectedFile || !this.selectedProcessingRuleId) {
      this.errorMessage = 'Please select both a file and a processing rule';
      return;
    }

    this.processing = true;
    this.errorMessage = '';
    this.successMessage = '';
    this.processingResult = null; // Clear previous results

    const formData = new FormData();
    formData.append('xmlFile', this.selectedFile);
    formData.append('processingRuleName', this.selectedProcessingRuleId!.toString());

    this.apiService.processContainer(formData).subscribe({
      next: (result: ProcessContainerResponse) => {
        this.processingResult = result;
        this.processing = false;
        
        const successCount = result.processingResults.filter((r: ParcelProcessingResult) => r.isSuccess).length;
        const failedCount = result.summary.totalParcels - successCount;
        
        if (successCount === result.summary.totalParcels) {
          this.successMessage = `Successfully processed all ${result.summary.totalParcels} parcels`;
          this.errorMessage = '';
        } else if (successCount > 0) {
          this.successMessage = `Processed ${successCount} out of ${result.summary.totalParcels} parcels successfully`;
          this.errorMessage = `${failedCount} parcels failed to process. Check the details below.`;
        } else {
          this.errorMessage = `All ${result.summary.totalParcels} parcels failed to process. Check the details below.`;
          this.successMessage = '';
        }
      },
      error: (error: any) => {
        console.error('Error processing container:', error);
        this.processing = false;
        this.processingResult = null;
        this.successMessage = '';
        this.errorMessage = error.message || 'Failed to process container. Please try again.';
      }
    });
  }

  resetForm() {
    this.selectedFile = null;
    this.selectedProcessingRuleId = null;
    this.processingResult = null;
    this.errorMessage = '';
    this.successMessage = '';
    // Reset file input
    const fileInput = document.querySelector('input[type="file"]') as HTMLInputElement;
    if (fileInput) {
      fileInput.value = '';
    }
  }

  formatDate(dateString: string): string {
    return new Date(dateString).toLocaleString();
  }

  getStatusDisplayText(status: string): string {
    switch (status) {
      case 'Assigned':
        return 'Assigned';
      case 'PendingForApproval':
        return 'Pending For Approval';
      case 'Approved':
        return 'Approved';
      case 'Rejected':
        return 'Rejected';
      case 'Failed':
        return 'Failed';
      default:
        return status;
    }
  }
}

