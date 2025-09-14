import { Department } from './department.model';

export interface ProcessingRule {
  id: number;
  name: string;
  description?: string;
  highValueThreshold: number;
  isActive: boolean;
  createdAt: string;
  updatedAt?: string;
  departments?: Department[];
}

export interface CreateProcessingRuleRequest {
  name: string;
  description?: string;
  highValueThreshold: number;
  isActive: boolean;
}

export interface UpdateProcessingRuleRequest {
  name?: string;
  description?: string;
  highValueThreshold?: number;
  isActive?: boolean;
}

