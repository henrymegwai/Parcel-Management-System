import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { ApiService } from '../../core/services/api.service';
import { ParcelProcessingResult } from '../../core/models/parcel-processing.model';
import { PaginatedResult, GetParcelProcessingResultsRequest } from '../../core/models/pagination.model';

@Component({
  selector: 'app-parcel-results',
  standalone: true,
  imports: [CommonModule, FormsModule],
  template: `
    <div class="container">
      <div class="header">
        <h1>Parcel Processing Results</h1>
        <p>View and manage all parcel processing results with search and filter capabilities</p>
      </div>

      <!-- Search and Filter Section -->
      <div class="filters-section">
        <div class="search-bar">
          <input 
            type="text" 
            [(ngModel)]="searchTerm" 
            placeholder="Search by recipient name, department, or notes..."
            (keyup.enter)="onSearch()"
            class="search-input">
          <button (click)="onSearch()" class="search-btn">Search</button>
        </div>

        <div class="filters">
          <div class="filter-group">
            <label>Status:</label>
            <select [(ngModel)]="selectedStatus" (change)="onFilterChange()">
              <option value="">All Statuses</option>
              <option value="Assigned">Assigned</option>
              <option value="PendingForApproval">Pending For Approval</option>
              <option value="Approved">Approved</option>
              <option value="Rejected">Rejected</option>
              <option value="Failed">Failed</option>
            </select>
          </div>

          <div class="filter-group">
            <label>Department:</label>
            <select [(ngModel)]="selectedDepartment" (change)="onFilterChange()">
              <option value="">All Departments</option>
              <option value="Mail">Mail</option>
              <option value="Regular">Regular</option>
              <option value="Heavy">Heavy</option>
            </select>
          </div>

          <div class="filter-group">
            <label>From Date:</label>
            <input type="date" [(ngModel)]="fromDate" (change)="onFilterChange()">
          </div>

          <div class="filter-group">
            <label>To Date:</label>
            <input type="date" [(ngModel)]="toDate" (change)="onFilterChange()">
          </div>

          <div class="filter-group">
            <label>Sort By:</label>
            <select [(ngModel)]="sortBy" (change)="onSortChange()">
              <option value="ProcessedAt">Processed Date</option>
              <option value="RecipientName">Recipient Name</option>
              <option value="AssignedDepartment">Department</option>
              <option value="Status">Status</option>
              <option value="Weight">Weight</option>
              <option value="Value">Value</option>
            </select>
          </div>

          <div class="filter-group">
            <label>Order:</label>
            <select [(ngModel)]="sortDirection" (change)="onSortChange()">
              <option value="desc">Descending</option>
              <option value="asc">Ascending</option>
            </select>
          </div>

          <button (click)="clearFilters()" class="clear-btn">Clear Filters</button>
        </div>
      </div>

      <!-- Results Section -->
      <div class="results-section">
        <div class="results-header">
          <div class="results-info">
            <span *ngIf="paginatedResults">
              Showing {{ (paginatedResults.pageNumber - 1) * paginatedResults.pageSize + 1 }} to 
              {{ Math.min(paginatedResults.pageNumber * paginatedResults.pageSize, paginatedResults.totalCount) }} 
              of {{ paginatedResults.totalCount }} results
            </span>
          </div>
          <div class="page-size-selector">
            <label>Items per page:</label>
            <select [(ngModel)]="pageSize" (change)="onPageSizeChange()">
              <option value="10">10</option>
              <option value="25">25</option>
              <option value="50">50</option>
              <option value="100">100</option>
            </select>
          </div>
        </div>

        <!-- Error State -->
        <div *ngIf="error" class="error">
          <p>{{ error }}</p>
          <button (click)="loadResults()" class="retry-btn">Retry</button>
        </div>

        <!-- Loading State -->
        <div *ngIf="loading" class="loading">
          <div class="spinner"></div>
          <p>Loading results...</p>
        </div>

        <!-- Results Table -->
        <div *ngIf="!loading && !error && paginatedResults" class="results-table">
          <table>
            <thead>
              <tr>
                <th>Container ID</th>
                <th>Recipient</th>
                <th>Address</th>
                <th>Weight (kg)</th>
                <th>Value (€)</th>
                <th>Department</th>
                <th>Status</th>
                <th>Processed Date</th>
                <th>Notes</th>
              </tr>
            </thead>
            <tbody>
              <tr *ngFor="let result of paginatedResults.items">
                <td>{{ result.containerIdString }}</td>
                <td>{{ result.recipientName }}</td>
                <td>{{ result.address }}</td>
                <td>{{ result.weight }}</td>
                <td>{{ result.value | currency:'EUR':'symbol':'1.2-2' }}</td>
                <td>{{ result.assignedDepartment }}</td>
                <td>
                  <span class="badge" 
                        [class.badge-success]="result.status === 'Assigned' || result.status === 'Approved'"
                        [class.badge-warning]="result.status === 'PendingForApproval'"
                        [class.badge-danger]="result.status === 'Rejected' || result.status === 'Failed'">
                    {{ getStatusDisplayText(result.status) }}
                  </span>
                </td>
                <td>{{ result.processedAt | date:'short' }}</td>
                <td class="notes-cell">
                  <span [title]="result.processingNotes">{{ result.processingNotes | slice:0:50 }}{{ (result.processingNotes?.length || 0) > 50 ? '...' : '' }}</span>
                </td>
              </tr>
            </tbody>
          </table>
        </div>

        <!-- No Results -->
        <div *ngIf="!loading && !error && paginatedResults && paginatedResults.items.length === 0" class="no-results">
          <p>No results found matching your criteria.</p>
          <button (click)="clearFilters()" class="clear-btn">Clear Filters</button>
        </div>

        <!-- Pagination -->
        <div *ngIf="!loading && !error && paginatedResults && paginatedResults.totalPages > 1" class="pagination">
          <button 
            (click)="goToPage(paginatedResults.pageNumber - 1)" 
            [disabled]="!paginatedResults.hasPreviousPage"
            class="page-btn">
            Previous
          </button>
          
          <div class="page-numbers">
            <button 
              *ngFor="let page of getPageNumbers()" 
              (click)="goToPage(page)"
              [class.active]="page === paginatedResults.pageNumber"
              class="page-number">
              {{ page }}
            </button>
          </div>
          
          <button 
            (click)="goToPage(paginatedResults.pageNumber + 1)" 
            [disabled]="!paginatedResults.hasNextPage"
            class="page-btn">
            Next
          </button>
        </div>
      </div>
    </div>
  `,
  styles: [`
    .container {
      max-width: 1400px;
      margin: 0 auto;
      padding: 20px;
    }

    .header {
      margin-bottom: 30px;
    }

    .header h1 {
      color: #2c3e50;
      margin-bottom: 10px;
    }

    .header p {
      color: #7f8c8d;
      font-size: 16px;
    }

    .filters-section {
      background: #f8f9fa;
      padding: 20px;
      border-radius: 8px;
      margin-bottom: 30px;
    }

    .search-bar {
      display: flex;
      gap: 10px;
      margin-bottom: 20px;
    }

    .search-input {
      flex: 1;
      padding: 10px;
      border: 1px solid #ddd;
      border-radius: 4px;
      font-size: 14px;
    }

    .search-btn {
      padding: 10px 20px;
      background: #3498db;
      color: white;
      border: none;
      border-radius: 4px;
      cursor: pointer;
    }

    .search-btn:hover {
      background: #2980b9;
    }

    .filters {
      display: grid;
      grid-template-columns: repeat(auto-fit, minmax(200px, 1fr));
      gap: 15px;
      align-items: end;
    }

    .filter-group {
      display: flex;
      flex-direction: column;
      gap: 5px;
    }

    .filter-group label {
      font-weight: 600;
      color: #2c3e50;
      font-size: 14px;
    }

    .filter-group select,
    .filter-group input {
      padding: 8px;
      border: 1px solid #ddd;
      border-radius: 4px;
      font-size: 14px;
    }

    .clear-btn {
      padding: 8px 16px;
      background: #e74c3c;
      color: white;
      border: none;
      border-radius: 4px;
      cursor: pointer;
      align-self: end;
    }

    .clear-btn:hover {
      background: #c0392b;
    }

    .results-section {
      background: white;
      border-radius: 8px;
      box-shadow: 0 2px 4px rgba(0,0,0,0.1);
    }

    .results-header {
      display: flex;
      justify-content: space-between;
      align-items: center;
      padding: 20px;
      border-bottom: 1px solid #eee;
    }

    .results-info {
      color: #7f8c8d;
      font-size: 14px;
    }

    .page-size-selector {
      display: flex;
      align-items: center;
      gap: 10px;
    }

    .page-size-selector select {
      padding: 5px;
      border: 1px solid #ddd;
      border-radius: 4px;
    }

    .loading {
      text-align: center;
      padding: 40px;
    }

    .spinner {
      border: 4px solid #f3f3f3;
      border-top: 4px solid #3498db;
      border-radius: 50%;
      width: 40px;
      height: 40px;
      animation: spin 1s linear infinite;
      margin: 0 auto 20px;
    }

    @keyframes spin {
      0% { transform: rotate(0deg); }
      100% { transform: rotate(360deg); }
    }

    .error {
      text-align: center;
      padding: 20px;
      margin: 20px;
      background: #f8d7da;
      border: 1px solid #f5c6cb;
      border-radius: 8px;
      color: #721c24;
      font-weight: 600;
    }

    .retry-btn {
      padding: 10px 20px;
      background: #3498db;
      color: white;
      border: none;
      border-radius: 4px;
      cursor: pointer;
      margin-top: 10px;
    }

    .results-table {
      overflow-x: auto;
    }

    .results-table table {
      width: 100%;
      border-collapse: collapse;
    }

    .results-table th,
    .results-table td {
      padding: 12px;
      text-align: left;
      border-bottom: 1px solid #eee;
    }

    .results-table th {
      background: #f8f9fa;
      font-weight: 600;
      color: #2c3e50;
    }

    .results-table tr:hover {
      background: #f8f9fa;
    }

    .badge {
      padding: 4px 8px;
      border-radius: 4px;
      font-size: 12px;
      font-weight: 600;
    }

    .badge-success {
      background: #d4edda;
      color: #155724;
    }

    .badge-warning {
      background: #fff3cd;
      color: #856404;
    }

    .badge-danger {
      background: #f8d7da;
      color: #721c24;
    }

    .notes-cell {
      max-width: 200px;
    }

    .no-results {
      text-align: center;
      padding: 40px;
      color: #7f8c8d;
    }

    .pagination {
      display: flex;
      justify-content: center;
      align-items: center;
      gap: 10px;
      padding: 20px;
      border-top: 1px solid #eee;
    }

    .page-btn {
      padding: 8px 16px;
      background: #3498db;
      color: white;
      border: none;
      border-radius: 4px;
      cursor: pointer;
    }

    .page-btn:hover:not(:disabled) {
      background: #2980b9;
    }

    .page-btn:disabled {
      background: #bdc3c7;
      cursor: not-allowed;
    }

    .page-numbers {
      display: flex;
      gap: 5px;
    }

    .page-number {
      padding: 8px 12px;
      background: white;
      color: #2c3e50;
      border: 1px solid #ddd;
      border-radius: 4px;
      cursor: pointer;
    }

    .page-number:hover {
      background: #f8f9fa;
    }

    .page-number.active {
      background: #3498db;
      color: white;
      border-color: #3498db;
    }

    @media (max-width: 768px) {
      .filters {
        grid-template-columns: 1fr;
      }
      
      .results-header {
        flex-direction: column;
        gap: 15px;
        align-items: stretch;
      }
      
      .pagination {
        flex-wrap: wrap;
      }
    }
  `]
})
export class ParcelResultsComponent implements OnInit {
  paginatedResults: PaginatedResult<ParcelProcessingResult> | null = null;
  loading = false;
  error: string | null = null;

  // Filter properties
  searchTerm = '';
  selectedStatus = '';
  selectedDepartment = '';
  fromDate = '';
  toDate = '';
  sortBy = 'ProcessedAt';
  sortDirection = 'desc';
  pageSize = 10;
  currentPage = 1;

  // Make Math available in template
  Math = Math;

  constructor(private apiService: ApiService) {}

  ngOnInit(): void {
    this.loadResults();
  }

  loadResults(): void {
    this.loading = true;
    this.error = null;

    const request: GetParcelProcessingResultsRequest = {
      pageNumber: this.currentPage,
      pageSize: this.pageSize,
      searchTerm: this.searchTerm || undefined,
      status: this.selectedStatus || undefined,
      assignedDepartment: this.selectedDepartment || undefined,
      fromDate: this.fromDate || undefined,
      toDate: this.toDate || undefined,
      sortBy: this.sortBy,
      sortDirection: this.sortDirection
    };

    this.apiService.getParcelProcessingResults(request).subscribe({
      next: (results) => {
        this.paginatedResults = results;
        this.loading = false;
      },
      error: (error) => {
        this.error = error.message || 'Failed to load results';
        this.loading = false;
      }
    });
  }

  onSearch(): void {
    this.currentPage = 1;
    this.loadResults();
  }

  onFilterChange(): void {
    this.currentPage = 1;
    this.loadResults();
  }

  onSortChange(): void {
    this.currentPage = 1;
    this.loadResults();
  }

  onPageSizeChange(): void {
    this.currentPage = 1;
    this.loadResults();
  }

  goToPage(page: number): void {
    if (this.paginatedResults && page >= 1 && page <= this.paginatedResults.totalPages) {
      this.currentPage = page;
      this.loadResults();
    }
  }

  clearFilters(): void {
    this.searchTerm = '';
    this.selectedStatus = '';
    this.selectedDepartment = '';
    this.fromDate = '';
    this.toDate = '';
    this.sortBy = 'ProcessedAt';
    this.sortDirection = 'desc';
    this.currentPage = 1;
    this.loadResults();
  }

  getStatusDisplayText(status: string): string {
    switch (status) {
      case 'Assigned': return 'Assigned';
      case 'PendingForApproval': return 'Pending For Approval';
      case 'Approved': return 'Approved';
      case 'Rejected': return 'Rejected';
      case 'Failed': return 'Failed';
      default: return status;
    }
  }

  getPageNumbers(): number[] {
    if (!this.paginatedResults) return [];
    
    const current = this.paginatedResults.pageNumber;
    const total = this.paginatedResults.totalPages;
    const pages: number[] = [];
    
    // Show up to 5 page numbers
    const start = Math.max(1, current - 2);
    const end = Math.min(total, start + 4);
    
    for (let i = start; i <= end; i++) {
      pages.push(i);
    }
    
    return pages;
  }
}
