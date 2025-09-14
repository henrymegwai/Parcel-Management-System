import { Injectable } from '@angular/core';
import { HttpClient, HttpParams, HttpErrorResponse } from '@angular/common/http';
import { Observable, map, catchError, throwError } from 'rxjs';
import { environment } from '../../../environments/environment';
import { Department, DepartmentSummary, CreateDepartmentRequest, UpdateDepartmentRequest, ApiResponse } from '../models/department.model';
import { ProcessingRule, CreateProcessingRuleRequest, UpdateProcessingRuleRequest } from '../models/processing-rule.model';
import { ProcessContainerResponse, ParcelProcessingResult } from '../models/parcel-processing.model';
import { PendingApproval, ApproveParcelRequest, ApproveParcelResponse } from '../models/parcel-approval.model';
import { PaginatedResult, GetParcelProcessingResultsRequest } from '../models/pagination.model';

@Injectable({
  providedIn: 'root'
})
export class ApiService {
  private readonly baseUrl = environment.apiUrl;

  constructor(private http: HttpClient) {}

  private handleApiResponse<T>(response: ApiResponse<T>): T {
    if (!response.status) {
      // Handle API-level errors (status: false)
      if (response.error && typeof response.error === 'object') {
        const apiError = response.error;
        
        // Extract validation errors from reasons array
        if (apiError.reasons && Array.isArray(apiError.reasons) && apiError.reasons.length > 0) {
          const reasonMessages = apiError.reasons.map((reason: any) => reason.message).filter(Boolean);
          if (reasonMessages.length > 0) {
            throw new Error(reasonMessages.join('; '));
          }
        }
        
        // If no reasons, try to extract from errors array
        if (apiError.errors && Array.isArray(apiError.errors) && apiError.errors.length > 0) {
          const errorMessages = apiError.errors.map((err: any) => err.message).filter(Boolean);
          if (errorMessages.length > 0) {
            throw new Error(errorMessages.join('; '));
          }
        }
      }
      
      // Fallback error messages
      const errorMessage = response.message || response.error?.message || 'API request failed';
      throw new Error(errorMessage);
    }
    return response.data;
  }

  private handleError(error: HttpErrorResponse): Observable<never> {
    let errorMessage = 'An unexpected error occurred';
    
    if (error.error instanceof ErrorEvent) {
      // Client-side error
      errorMessage = error.error.message;
    } else {
      // Server-side error
      if (error.error && typeof error.error === 'object') {
        // Handle the complex API error structure
        if (error.error.error && typeof error.error.error === 'object') {
          const apiError = error.error.error;
          
          // Extract validation errors from reasons array
          if (apiError.reasons && Array.isArray(apiError.reasons) && apiError.reasons.length > 0) {
            const reasonMessages = apiError.reasons.map((reason: any) => reason.message).filter(Boolean);
            if (reasonMessages.length > 0) {
              errorMessage = reasonMessages.join('; ');
            }
          }
          
          // If no reasons, try to extract from errors array
          if (errorMessage === 'An unexpected error occurred' && apiError.errors && Array.isArray(apiError.errors) && apiError.errors.length > 0) {
            const errorMessages = apiError.errors.map((err: any) => err.message).filter(Boolean);
            if (errorMessages.length > 0) {
              errorMessage = errorMessages.join('; ');
            }
          }
          
          // Fallback to the main error message
          if (errorMessage === 'An unexpected error occurred' && error.error.message) {
            errorMessage = error.error.message;
          }
        } else if (error.error.message) {
          errorMessage = error.error.message;
        } else if (error.error.detail) {
          errorMessage = error.error.detail;
        }
      } else if (error.message) {
        errorMessage = error.message;
      }
    }
    
    return throwError(() => new Error(errorMessage));
  }

  // Department endpoints
  getAllDepartments(): Observable<DepartmentSummary> {
    return this.http.get<ApiResponse<DepartmentSummary>>(`${this.baseUrl}/api/department`)
      .pipe(map(response => response.data));
  }

  getDepartmentById(id: number): Observable<Department> {
    return this.http.get<ApiResponse<Department>>(`${this.baseUrl}/api/department/${id}`)
      .pipe(map(response => response.data));
  }

  getDepartmentByName(name: string): Observable<Department> {
    const params = new HttpParams().set('name', name);
    return this.http.get<ApiResponse<Department>>(`${this.baseUrl}/api/department/${name}`, { params })
      .pipe(map(response => response.data));
  }

  getActiveDepartments(): Observable<Department[]> {
    return this.http.get<ApiResponse<Department[]>>(`${this.baseUrl}/api/department/active`)
      .pipe(map(response => response.data));
  }

  getDepartmentsByProcessingRule(processingRuleId: number): Observable<Department[]> {
    const params = new HttpParams().set('processingRuleId', processingRuleId.toString());
    return this.http.get<ApiResponse<Department[]>>(`${this.baseUrl}/api/department/processingrule/${processingRuleId}`, { params })
      .pipe(map(response => response.data));
  }

  createDepartment(request: CreateDepartmentRequest): Observable<Department> {
    return this.http.post<ApiResponse<Department>>(`${this.baseUrl}/api/department`, request)
      .pipe(map(response => response.data));
  }

  updateDepartment(id: number, request: UpdateDepartmentRequest): Observable<Department> {
    const params = new HttpParams().set('id', id.toString());
    return this.http.put<ApiResponse<Department>>(`${this.baseUrl}/api/department/${id}`, request, { params })
      .pipe(map(response => response.data));
  }

  deleteDepartment(id: number): Observable<any> {
    return this.http.delete(`${this.baseUrl}/api/department/${id}`);
  }

  activateDepartment(id: number): Observable<any> {
    return this.http.patch(`${this.baseUrl}/api/department/${id}/activate`, {});
  }

  deactivateDepartment(id: number): Observable<any> {
    return this.http.patch(`${this.baseUrl}/api/department/${id}/deactivate`, {});
  }

  // Processing Rule endpoints
  getAllProcessingRules(): Observable<ProcessingRule[]> {
    return this.http.get<ApiResponse<ProcessingRule[]>>(`${this.baseUrl}/api/processingrule`)
      .pipe(map(response => response.data));
  }

  getProcessingRuleById(id: number): Observable<ProcessingRule> {
    return this.http.get<ApiResponse<ProcessingRule>>(`${this.baseUrl}/api/processingrule/${id}`)
      .pipe(map(response => response.data));
  }

  getProcessingRuleByName(name: string): Observable<ProcessingRule> {
    return this.http.get<ApiResponse<ProcessingRule>>(`${this.baseUrl}/api/processingrule/byname/${name}`)
      .pipe(map(response => response.data));
  }

  getActiveProcessingRules(): Observable<ProcessingRule[]> {
    return this.http.get<ApiResponse<ProcessingRule[]>>(`${this.baseUrl}/api/processingrule/active`)
      .pipe(map(response => response.data));
  }

  createProcessingRule(request: CreateProcessingRuleRequest): Observable<ProcessingRule> {
    return this.http.post<ApiResponse<ProcessingRule>>(`${this.baseUrl}/api/processingrule`, request)
      .pipe(map(response => response.data));
  }

  updateProcessingRule(id: number, request: UpdateProcessingRuleRequest): Observable<ProcessingRule> {
    return this.http.put<ApiResponse<ProcessingRule>>(`${this.baseUrl}/api/processingrule/${id}`, request)
      .pipe(map(response => response.data));
  }

  deleteProcessingRule(id: number): Observable<any> {
    return this.http.delete(`${this.baseUrl}/api/processingrule/${id}`);
  }

  activateProcessingRule(id: number): Observable<any> {
    return this.http.patch(`${this.baseUrl}/api/processingrule/${id}/activate`, {});
  }

  deactivateProcessingRule(id: number): Observable<any> {
    return this.http.patch(`${this.baseUrl}/api/processingrule/${id}/deactivate`, {});
  }

  // Parcel Processing endpoints
  processContainer(formData: FormData): Observable<ProcessContainerResponse> {
    return this.http.post<ApiResponse<ProcessContainerResponse>>(`${this.baseUrl}/api/parcelprocessing/process-container`, formData)
      .pipe(
        map(response => this.handleApiResponse(response)),
        catchError(error => this.handleError(error))
      );
  }

  getProcessingRules(): Observable<ProcessingRule[]> {
    return this.http.get<ApiResponse<ProcessingRule[]>>(`${this.baseUrl}/api/parcelprocessing/processing-rules`)
      .pipe(
        map(response => this.handleApiResponse(response)),
        catchError(error => this.handleError(error))
      );
  }

  getProcessingRule(ruleName: string): Observable<ProcessingRule> {
    return this.http.get<ApiResponse<ProcessingRule>>(`${this.baseUrl}/api/parcelprocessing/processing-rules/${ruleName}`)
      .pipe(map(response => response.data));
  }

  // Parcel Approval endpoints
  getPendingApprovals(): Observable<PendingApproval[]> {
    return this.http.get<ApiResponse<PendingApproval[]>>(`${this.baseUrl}/api/parcelapproval/pending`)
      .pipe(
        map(response => this.handleApiResponse(response)),
        catchError(error => this.handleError(error))
      );
  }

  approveParcel(request: ApproveParcelRequest): Observable<ApproveParcelResponse> {
    return this.http.post<ApiResponse<boolean>>(`${this.baseUrl}/api/parcelapproval/approve`, request)
      .pipe(
        map(response => this.handleApiResponse(response)),
        map(success => ({ success, message: success ? 'Parcel processed successfully' : 'Failed to process parcel' })),
        catchError(error => this.handleError(error))
      );
  }

  // Paginated Parcel Processing Results
  getParcelProcessingResults(request: GetParcelProcessingResultsRequest): Observable<PaginatedResult<ParcelProcessingResult>> {
    let params = new HttpParams()
      .set('pageNumber', request.pageNumber.toString())
      .set('pageSize', request.pageSize.toString());

    if (request.searchTerm) {
      params = params.set('searchTerm', request.searchTerm);
    }
    if (request.status) {
      params = params.set('status', request.status);
    }
    if (request.assignedDepartment) {
      params = params.set('assignedDepartment', request.assignedDepartment);
    }
    if (request.fromDate) {
      params = params.set('fromDate', request.fromDate);
    }
    if (request.toDate) {
      params = params.set('toDate', request.toDate);
    }
    if (request.sortBy) {
      params = params.set('sortBy', request.sortBy);
    }
    if (request.sortDirection) {
      params = params.set('sortDirection', request.sortDirection);
    }

    return this.http.get<ApiResponse<PaginatedResult<ParcelProcessingResult>>>(`${this.baseUrl}/api/parcelprocessing/results`, { params })
      .pipe(
        map(response => this.handleApiResponse(response)),
        catchError(error => this.handleError(error))
      );
  }
}
