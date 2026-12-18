// MOCK: удалить после готовности backend
export interface EventStatusLookup {
  id: number
  code: string
  name: string
  displayOrder: number
}
export const EVENT_STATUS_SEED: EventStatusLookup[] = [
  { id: 7, code: 'Announced', name: 'Объявлено', displayOrder: 1 },
  { id: 4, code: 'InProgress', name: 'Проходит', displayOrder: 2 },
  { id: 5, code: 'Completed', name: 'Прошло', displayOrder: 3 },
  { id: 6, code: 'Cancelled', name: 'Отменено', displayOrder: 4 },
  { id: 8, code: 'Postponed', name: 'Отложено', displayOrder: 5 }
]