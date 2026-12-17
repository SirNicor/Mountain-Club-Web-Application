// MOCK: удалить после готовности backend (публичного endpoint'а инструктора нет)
export interface InstructorLookup {
  id: number
  name: string
  role: string
  note: string
}
export const INSTRUCTOR_SEED: InstructorLookup[] = [
  { id: 1, name: 'Админ Тестовый', role: 'Администратор клуба', note: 'Организация выездов и безопасность на маршрутах.' },
  { id: 2, name: 'Иван Инструкторов', role: 'Инструктор туризма', note: '10 лет маршрутов в Карелии и северных горах.' },
  { id: 3, name: 'Мария Участникова', role: 'Участник клуба', note: 'Помогает на учебных выездах и тренировках.' }
]