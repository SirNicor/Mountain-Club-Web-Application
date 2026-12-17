// MOCK: удалить после готовности backend
export interface RegistrationStatusLookup {
  id: number
  code: string
  name: string
  displayOrder: number
}
export const REGISTRATION_STATUS_SEED: RegistrationStatusLookup[] = [
  { id: 1, code: 'Pending', name: 'Ожидает', displayOrder: 1 },
  { id: 2, code: 'Confirmed', name: 'Подтверждена', displayOrder: 2 },
  { id: 3, code: 'Cancelled', name: 'Отменена', displayOrder: 3 },
  { id: 4, code: 'Rejected', name: 'Отклонена', displayOrder: 4 },
  { id: 5, code: 'Attended', name: 'Присутствовал', displayOrder: 5 },
  { id: 6, code: 'NoShow', name: 'Неявка', displayOrder: 6 }
]