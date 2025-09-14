export interface PendingApproval {
  parcelProcessingResultId: number;
  parcelId: number;
  containerId: number;
  containerIdString: string;
  recipientName: string;
  address: string;
  weight: number;
  value: number;
  assignedDepartment: string;
  processingNotes: string;
  processedAt: string;
  status: string;
}

export interface ApproveParcelRequest {
  parcelProcessingResultId: number;
  approvalNotes: string;
  isApproved: boolean;
}

export interface ApproveParcelResponse {
  success: boolean;
  message: string;
}


