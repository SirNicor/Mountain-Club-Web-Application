export enum SortDirection { Asc = 0, Desc = 1 }
export interface PagedRequest { page?: number; pageSize?: number }
export interface PagedResult<T> {
  items: T[]; totalCount: number; page: number; pageSize: number
  totalPages: number; hasPrevious: boolean; hasNext: boolean
}
export interface HealthDto { status: string; timestamp: string }

export interface LoginRequest { loginOrEmail: string; password: string }
export interface RegisterUserRequest {
  login: string; email: string; phone: string; password: string
  firstName: string; lastName: string; gender: string; dateOfBirth?: string
  experienceMonths: number; emergencyContactName: string
  emergencyContactPhone: string; consentToPdProcessing: boolean
}
export interface UserDto {
  id: number; login: string; email: string; phone?: string
  isBlocked: boolean; isEmailConfirmed: boolean; createdAt: string
  lastLoginAt?: string; firstName?: string; lastName?: string
}
export interface TokenResponseDto {
  accessToken: string; accessTokenExpiresAtUtc: string; user: UserDto
}

export interface CreateRegistrationRequest {
  eventId: number; emergencyContactName: string; emergencyContactPhone: string
  medicalNotes?: string; additionalInfo?: string
}
export interface EventRegistrationDto {
  id: number; userId: number; userLogin: string; eventId: number; eventTitle: string
  statusId: number; statusName: string; registrationDate: string; confirmedAt?: string
  paymentAmount: number; paymentStatus: string; attendedAt?: string; markedByUserId?: number
}
export interface EventDto {
  id: number; title: string; description: string; program: string; preparation: string
  cancellationPolicy: string; eventDate: string; endDate: string; registrationDeadline: string
  maxParticipants: number; currentParticipants: number; isPublished: boolean; isCancelled: boolean
  price: number; cancellationReason?: string; eventTypeId: number; difficultyLevelId: number
  locationId: number; instructorId: number; statusId: number; isPast: boolean
  hasAvailableSlots: boolean; isRegistrationOpen: boolean
}
export enum EventSortField { EventDate = 0, Title = 1, Price = 2, DifficultyLevel = 3, CreatedAt = 4 }
export interface EventFilter extends PagedRequest {
  eventTypeId?: number; difficultyLevelId?: number; statusId?: number; locationId?: number
  dateFrom?: string; dateTo?: string; search?: string; tagIds?: string
  sortBy?: EventSortField; direction?: SortDirection
}
export enum RegistrationSortField { RegistrationDate = 0, Status = 1, User = 2 }
export interface RegistrationFilter extends PagedRequest {
  statusId?: number; dateFrom?: string; dateTo?: string
  sortBy?: RegistrationSortField; direction?: SortDirection
}

export interface RoleLookupDto { id: number; code: string; name: string }
export interface EventTypeDto { id: number; code: string; name: string; description: string; iconUrl?: string }
export interface DifficultyLevelDto { id: number; code: string; name: string; description: string; minExperienceMonths: number; colorCode: string }
export interface SportCategoryDto { id: number; code: string; name: string; description: string; displayOrder: number; iconUrl?: string }
export interface LocationDto { id: number; name: string; address: string; latitude: number; longitude: number; description: string; mapUrl?: string }
export interface TagDto { id: number; name: string; slug: string; description: string }
export interface PageContentDto { id: number; pageKey: string; title: string; content: string; metaDescription?: string; isPublished: boolean; lastUpdatedAt: string; lastUpdatedByUserId?: number }
export interface ClubContactDto { id: number; type: string; value: string; description: string; iconUrl?: string; isPublic: boolean; isActive: boolean; displayOrder: number }
export interface ArticleDto { id: number; title: string; slug: string; content: string; sportCategoryId: number; sportCategoryName: string; authorId: number; authorName: string; publishDate: string; isPublished: boolean; isGuestVisible: boolean; viewsCount: number; createdAt: string }
export interface PhotoAlbumDto { id: number; title: string; description: string; eventId?: number; uploadDate: string; isPublished: boolean; isPublic: boolean; photosCount: number; coverPhotoUrl?: string; createdByName?: string }
export interface PhotoDto { id: number; albumId: number; fileUrl: string; thumbnailUrl?: string; fileName: string; fileType: string; fileSize: number; width: number; height: number; sortOrder: number; isCover: boolean; description: string; uploadDate: string; uploadedByUserId: number }
export interface EquipmentDto { id: number; name: string; category: string; description: string; condition: string; imageUrl?: string; rentalPricePerDay: number; totalCount: number; availableCount: number; isActive: boolean }
export interface EventEquipmentDto {
  eventId: number; equipmentId: number; equipmentName: string
  requiredCount: number; issuedCount: number; returnedCount: number; notes?: string
}
export interface NotificationDto {
  id: number; userId: number; title: string; message: string; type: string
  actionUrl?: string; isRead: boolean; readAt?: string; createdAt: string
}

export interface CreateEventRequest {
  title: string; description: string; program: string; preparation: string
  cancellationPolicy: string; eventTypeId: number; difficultyLevelId: number; locationId: number
  eventDate: string; endDate: string; registrationDeadline: string
  maxParticipants: number; price: number; tagIds?: number[]
}
export interface IssueEquipmentRequest { eventId: number; equipmentId: number; count: number }
export interface ReturnEquipmentRequest { eventId: number; equipmentId: number; count: number }