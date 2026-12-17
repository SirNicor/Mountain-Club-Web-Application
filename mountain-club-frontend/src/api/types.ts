export enum SortDirection { Asc = 'asc', Desc = 'desc' }

export interface PagedRequest {
  page?: number; pageSize?: number; sortField?: string; sortDirection?: SortDirection;
}

export interface PagedResult<T> {
  items: T[]; totalCount: number; page: number; pageSize: number;
  totalPages: number; hasPrevious: boolean; hasNext: boolean;
}

export interface UserDto {
  id: number; login: string; email: string; phone: string;
  firstName: string; lastName: string; gender: string;
  dateOfBirth?: string; experienceMonths: number;
  emergencyContactName: string; emergencyContactPhone: string; roles: string[];
}

export interface AuthResult {
  accessToken: string; accessTokenExpiresAtUtc: string; refreshToken: string; user: UserDto;
}

export interface LoginRequest { loginOrEmail: string; password: string; }
export interface RefreshRequest { refreshToken: string; }

export interface RegisterUserRequest {
  login: string; email: string; phone: string; password: string;
  firstName: string; lastName: string; gender: string; dateOfBirth?: string;
  experienceMonths: number; emergencyContactName: string; emergencyContactPhone: string;
}

export interface CreateRegistrationRequest {
  eventId: number; emergencyContactName: string; emergencyContactPhone: string;
  medicalNotes?: string; additionalInfo?: string;
}

export interface EventRegistrationDto {
  id: number; eventId: number; userId: number; status: string;
  emergencyContactName: string; emergencyContactPhone: string;
  medicalNotes?: string; additionalInfo?: string; createdAtUtc: string;
}

export interface LookupDto { code: string; name: string; displayOrder: number; }