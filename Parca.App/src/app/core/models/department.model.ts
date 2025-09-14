export interface Department {
  id: number;
  name: string;
  description?: string;
  minWeight: number;
  maxWeight: number;
  processingRuleId?: number;
  processingRuleName?: string;
  isActive: boolean;
  createdAt: string;
  updatedAt?: string;
}

export interface DepartmentSummary {
  totalDepartments: number;
  activeDepartments: number;
  inactiveDepartments: number;
  departments: Department[];
}

export interface CreateDepartmentRequest {
  name: string;
  minWeight: number;
  maxWeight: number;
  processingRuleId?: number;
}

export interface UpdateDepartmentRequest {
  name?: string;
  description?: string;
  minWeight?: number;
  maxWeight?: number;
  processingRuleId?: number;
  isActive?: boolean;
}

export interface ApiResponse<T> {
  status: boolean;
  data: T;
  message: string;
  error?: any;
}
