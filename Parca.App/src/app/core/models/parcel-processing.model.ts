export interface ParcelProcessingResult {
  id: number;
  parcelId: number;
  containerId: number;
  containerIdString: string;
  recipientName?: string;
  address?: string;
  weight: number;
  value: number;
  assignedDepartment?: string;
  requiresInsuranceApproval: boolean;
  processingNotes?: string;
  processedAt: string;
  status: string;
  approvedAt?: string;
  approvalNotes?: string;
  isSuccess: boolean;
  errorMessage?: string;
}

export interface ProcessingSummary {
  totalParcels: number;
  mailDepartmentCount: number;
  regularDepartmentCount: number;
  heavyDepartmentCount: number;
  insuranceApprovalRequiredCount: number;
  totalValue: number;
  totalWeight: number;
  results: ParcelProcessingResult[];
}

export interface ProcessContainerResponse {
  containerId: string;
  shippingDate: string;
  processingResults: ParcelProcessingResult[];
  summary: ProcessingSummary;
}

export interface ProcessContainerRequest {
  xmlFile: File;
  processingRuleName: number;
}

