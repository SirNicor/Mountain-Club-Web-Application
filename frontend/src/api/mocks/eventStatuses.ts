// MOCK: удалить после готовности backend
export interface EventStatusLookup {
  id: number
  code: string
  name: string
  displayOrder: number
}
export const EVENT_STATUS_SEED: EventStatusLookup[] = [
  { id: 1, code: 'Draft', name: 'Черновик', displayOrder: 1 },
  { id: 2, code: 'Published', name: 'Опубликовано', displayOrder: 2 },
  { id: 3, code: 'Cancelled', name: 'Отменено', displayOrder: 3 },
  { id: 4, code: 'Completed', name: 'Завершено', displayOrder: 4 }
]